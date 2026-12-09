using System;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace NewLife.SourceGenerator;

/// <summary>成员访问行构建器。为类型及其基类的公开实例属性/字段生成 MemberAccessorTable 注册行，供 Json 序列化与配置绑定生成器共用</summary>
internal static class MemberLineBuilder
{
    #region 常量
    // 全限定名 + 关键字转义；去掉 UseSpecialTypes，保证使用 Int32/String 等正式类型名（与库编码规范一致）
    public static readonly SymbolDisplayFormat Format = SymbolDisplayFormat.FullyQualifiedFormat
        .WithMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.EscapeKeywordIdentifiers);
    #endregion

    #region 方法
    /// <summary>为类型及其基类的公开实例成员追加注册行。派生类同名成员优先并遮蔽基类（先遇到先占位，不论其能否生成）</summary>
    /// <param name="lines">注册行集合</param>
    /// <param name="type">目标类型</param>
    /// <param name="compilation">编译上下文</param>
    public static void AddMembers(ICollection<String?> lines, INamedTypeSymbol type, Compilation compilation)
    {
        if (type.IsUnboundGenericType) return;
        if (HasTypeParameters(type)) return;
        if (!compilation.IsSymbolAccessibleWithin(type, compilation.Assembly)) return;
        // 过时类型整体不生成，避免生成代码引用过时类型产生 CS0618
        if (ConfigModelGenerator.IsObsolete(type)) return;

        var typeName = type.ToDisplayString(Format);
        var names = new HashSet<String>(StringComparer.Ordinal);

        for (var current = type; current != null; current = current.BaseType)
        {
            if (current.SpecialType != SpecialType.None) break;

            foreach (var member in current.GetMembers())
            {
                // 索引器只能经 this[] 访问，不参与普通成员查找，不遮蔽基类同名属性
                if (member is IPropertySymbol { IsIndexer: true }) continue;

                // 先占位：任意同名成员（含方法、嵌套类型、事件及静态/非公开/不可生成/过时成员）都会遮蔽基类同名成员，
                // 被遮蔽后基类成员不能再经派生类型访问，直接放弃，避免生成代码编译失败或回退引入过时告警
                if (!names.Add(member.Name)) continue;

                if (member.IsStatic || member.IsImplicitlyDeclared) continue;
                if (member.DeclaredAccessibility != Accessibility.Public) continue;
                // 跳过过时成员，避免生成代码引用过时成员产生 CS0618
                if (ConfigModelGenerator.IsObsolete(member)) continue;

                String? memberType;
                String? getter = null;
                String? setter = null;

                if (member is IPropertySymbol property)
                {
                    if (property.IsIndexer) continue;
                    if (!IsGeneratable(property.Type, compilation)) continue;

                    memberType = property.Type.ToDisplayString(Format);
                    if (property.GetMethod?.DeclaredAccessibility == Accessibility.Public)
                        getter = $"o => (({typeName})o).{Escape(property.Name)}";

                    // init-only/required 赋值在外部不可用，保持原路径
                    if (property.SetMethod?.DeclaredAccessibility == Accessibility.Public && !property.SetMethod.IsInitOnly)
                        setter = BuildSetter(typeName, property.Name, memberType);
                }
                else if (member is IFieldSymbol field)
                {
                    if (field.IsConst) continue;
                    if (!IsGeneratable(field.Type, compilation)) continue;

                    memberType = field.Type.ToDisplayString(Format);
                    getter = $"o => (({typeName})o).{Escape(field.Name)}";

                    if (!field.IsReadOnly)
                        setter = BuildSetter(typeName, field.Name, memberType);
                }
                else
                {
                    continue;
                }

                if (getter == null && setter == null) continue;

                var getterText = getter ?? "null";
                var setterText = setter ?? "null";
                lines.Add($"global::NewLife.Reflection.MemberAccessorTable.Register(typeof({typeName}), \"{member.Name}\", {getterText}, {setterText});");
            }
        }
    }

    // 赋值委托：值统一经 ChangeType<T> 转换（同类型快路径、null 安全），与 Reflect.SetValue 的原语义一致
    private static String BuildSetter(String typeName, String memberName, String memberType)
        => $"(o, v) => (({typeName})o).{Escape(memberName)} = global::NewLife.Reflection.Reflect.ChangeType<{memberType}>(v)!";

    // 成员类型可生成：非类型参数、非元组、非指针、非 ref struct、非过时类型（否则无法装箱进委托或需要额外类型引用）
    internal static Boolean IsGeneratable(ITypeSymbol type, Compilation compilation)
    {
        if (HasTypeParameters(type)) return false;
        if (type.TypeKind == TypeKind.Pointer || type.TypeKind == TypeKind.FunctionPointer) return false;
        if (type.IsRefLikeType) return false;
        if (type is INamedTypeSymbol named && named.IsTupleType) return false;
        if (ConfigModelGenerator.IsObsoleteType(type)) return false;

        return compilation.IsSymbolAccessibleWithin(type, compilation.Assembly);
    }

    // 关键字成员名需要 @ 转义后访问
    internal static String Escape(String name)
        => Microsoft.CodeAnalysis.CSharp.SyntaxFacts.GetKeywordKind(name) != SyntaxKind.None ? "@" + name : name;

    /// <summary>收集注册类型的直接成员类型（嵌套一层）。类型自身成员由调用方泛型入口保留，嵌套成员类型不会被自动传导</summary>
    /// <remarks>
    /// 裁剪器只沿 <c>DynamicallyAccessedMembers</c> 的显式泛型实参保留成员，不会递归到属性类型。
    /// 调用方应为这些类型生成 <c>DynamicDependency</c>，避免嵌套 POCO 在 AOT 下被裁剪成"属性全默认值"的静默空对象。
    /// 仅展开一层：更深层交给下游自行声明或改走 <c>ISpanSerializable</c>。
    /// </remarks>
    /// <param name="type">已注册类型</param>
    /// <returns>需保留的嵌套成员类型全名</returns>
    public static IList<String> CollectNestedTypes(INamedTypeSymbol type)
    {
        var list = new List<String>();
        if (type.IsUnboundGenericType) return list;
        if (HasTypeParameters(type)) return list;

        var seen = new HashSet<String>(StringComparer.Ordinal);
        var typeName = type.ToDisplayString(Format);

        for (var current = type; current != null && current.SpecialType == SpecialType.None; current = current.BaseType)
        {
            foreach (var member in current.GetMembers())
            {
                ITypeSymbol? memberType = member switch
                {
                    IPropertySymbol { IsIndexer: false, IsStatic: false } p => p.Type,
                    IFieldSymbol { IsStatic: false, IsConst: false } f => f.Type,
                    _ => null,
                };
                if (memberType == null) continue;
                if (member.DeclaredAccessibility != Accessibility.Public) continue;

                var target = Unwrap(memberType);
                if (target == null) continue;
                if (target.ContainingNamespace?.ToDisplayString() == "System") continue;
                if (target.DeclaredAccessibility == Accessibility.NotApplicable) continue;
                // 过时类型不生成保留声明，避免 typeof 引用产生 CS0618
                if (ConfigModelGenerator.IsObsoleteType(target)) continue;

                var targetName = target.ToDisplayString(Format);
                if (targetName == typeName) continue;
                if (!seen.Add(targetName)) continue;

                list.Add(targetName);
            }
        }

        return list;
    }

    // 拆解可空/数组/单实参泛型等包装，取底层具名类型（仅一层，不进入多实参泛型）
    private static INamedTypeSymbol? Unwrap(ITypeSymbol type)
    {
        for (var i = 0; i < 8; i++)
        {
            switch (type)
            {
                case IArrayTypeSymbol array:
                    type = array.ElementType;
                    continue;
                case INamedTypeSymbol named when named.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T:
                    type = named.TypeArguments[0];
                    continue;
                case INamedTypeSymbol { IsGenericType: true } generic when generic.TypeArguments.Length == 1:
                    type = generic.TypeArguments[0];
                    continue;
                case INamedTypeSymbol result:
                    return result;
                default:
                    return null;
            }
        }

        return null;
    }

    // 含未绑定类型参数（开放泛型的类型/成员无法在生成代码中表达）
    internal static Boolean HasTypeParameters(ITypeSymbol type)
    {
        switch (type)
        {
            case ITypeParameterSymbol:
                return true;
            case IArrayTypeSymbol array:
                return HasTypeParameters(array.ElementType);
            case IPointerTypeSymbol pointer:
                return HasTypeParameters(pointer.PointedAtType);
            case INamedTypeSymbol named:
                if (named.ContainingType != null && HasTypeParameters(named.ContainingType)) return true;

                foreach (var argument in named.TypeArguments)
                {
                    if (HasTypeParameters(argument)) return true;
                }
                return false;
            default:
                return false;
        }
    }
    #endregion
}
