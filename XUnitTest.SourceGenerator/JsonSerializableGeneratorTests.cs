using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using NewLife.SourceGenerator;
using Xunit;

namespace XUnitTest.SourceGenerator;

/// <summary>Json 成员访问生成器测试</summary>
public class JsonSerializableGeneratorTests
{
    #region 测试源码
    private const String Stub = """
namespace NewLife.Reflection
{
    public static class MemberAccessorTable
    {
        public static void Register(Type type, String name, Func<Object, Object?>? getter, Action<Object, Object?>? setter) { }
    }

    public static class Reflect
    {
        public static T? ChangeType<T>(Object? value) => default;
    }
}
""";

    private const String Source = """
[JsonSerializable(typeof(SmokeModel))]
public partial class SmokeContext { }

[JsonSerializable(typeof(DerivedModel))]
public partial class DerivedContext { }

public class SmokeModel
{
    public String Name { get; set; } = "";
    public Int32 Count { get; set; }
    public String? Note { get; set; }
    public Int32? Level { get; set; }
    public String ReadOnly => "x";
    public String InitOnly { get; init; } = "";
    public readonly String Fixed = "";
    public String Field = "";
    public (Int32, String) Pair { get; set; }
    public Int32[]? Items { get; set; }
}

public class BaseModel
{
    public Int32 BaseProp { get; set; }
}

public class DerivedModel : BaseModel
{
    public String DerivedProp { get; set; } = "";
}
""";

    // 派生类遮蔽基类同名成员：方法/静态/非公开/不可生成/过时成员都会遮蔽，生成代码不得回退到基类同名成员
    private const String HiddenSource = """
[JsonSerializable(typeof(HiddenDerived))]
public partial class HiddenContext { }

public class HiddenBase
{
    public Int32 Count { get; set; }
    public String Name { get; set; } = "";
    public String Note { get; set; } = "";
    public String Code { get; set; } = "";
    public String Size { get; set; } = "";
}

public class HiddenDerived : HiddenBase
{
    // 元组类型不可生成，但同样遮蔽基类 Name
    public new (Int32, String) Name { get; set; }

    // 过时成员遮蔽：回退到基类会重新引入 CS0618
    [Obsolete("=>Note")]
    public new String Note { get; set; } = "";

    // 方法遮蔽：实例访问会解析到方法组
    public new void Code() { }

    // 静态成员遮蔽：实例访问报 CS0176
    public static new String Size { get; set; } = "";
}

[JsonSerializable(typeof(IndexerDerived))]
public partial class IndexerContext { }

public class IndexerBase
{
    public String Item { get; set; } = "";
}

public class IndexerDerived : IndexerBase
{
    // 索引器不参与按名查找，基类 Item 属性仍可正常生成
    public String this[Int32 index] => "";
}
""";

    // 成员类型（含泛型参数）过时：生成代码引用会产生 CS0618，应保持反射路径
    private const String ObsoleteTypeSource = """
[JsonSerializable(typeof(ObsoleteTypeModel))]
public partial class ObsoleteTypeContext { }

[Obsolete("旧类型")]
public class OldValue { }

public class ObsoleteTypeModel
{
    public OldValue? Legacy { get; set; }
    public System.Collections.Generic.List<OldValue>? Items { get; set; }
    public Int32 Count { get; set; }
}
""";

    private static readonly String FullSource = "using System;" + Environment.NewLine + "using System.Text.Json.Serialization;" + Environment.NewLine + Stub + Environment.NewLine + Source;
    private static readonly MetadataReference[] ExtraRefs = [];
    #endregion

    #region 测试
    /// <summary>扫描 JsonSerializable 标记，为可静态访问的公开成员生成读写委托</summary>
    [Fact(DisplayName = "扫描标记类型生成成员访问注册")]
    public void GenerateMembers()
    {
        var (_, result) = GeneratorTestHost.RunWithSymbols(new JsonSerializableGenerator(), FullSource, ["NET5_0_OR_GREATER"], ExtraRefs);
        var sources = GeneratorTestHost.GetGeneratedSources(result);

        var text = Assert.Single(sources).Value;
        Assert.Contains("MemberAccessorTable.Register", text);

        // 常规成员
        Assert.Contains("\"Name\"", text);
        Assert.Contains("\"Count\"", text);
        Assert.Contains("\"Note\"", text);
        Assert.Contains("\"Level\"", text);
        Assert.Contains("\"Items\"", text);
        Assert.Contains("\"Field\"", text);

        // 只读属性/只读字段/init-only：有 getter、无 setter
        Assert.Contains("\"ReadOnly\"", text);
        Assert.Contains("\"Fixed\"", text);
        Assert.Contains("\"InitOnly\"", text);
        Assert.DoesNotContain(".ReadOnly = ", text);
        Assert.DoesNotContain(".Fixed = ", text);
        Assert.DoesNotContain(".InitOnly = ", text);

        // setter 经 ChangeType 统一转换（同类型快路径、null 安全）
        Assert.Contains("ChangeType<global::System.Int32>", text);
        Assert.Contains("ChangeType<global::System.Int32?>", text);

        // 元组成员跳过（避免额外类型引用）
        Assert.DoesNotContain("Pair", text);

        // 继承链成员一并生成
        Assert.Contains("\"BaseProp\"", text);
        Assert.Contains("\"DerivedProp\"", text);
    }

    /// <summary>生成产物与用户代码一起编译无错误（含模块初始化器与访问委托）</summary>
    [Fact(DisplayName = "生成产物参与编译无错误")]
    public void GeneratedSourceCompiles()
    {
        var (compilation, _) = GeneratorTestHost.RunWithSymbols(new JsonSerializableGenerator(), FullSource, ["NET5_0_OR_GREATER"], ExtraRefs);
        var errors = compilation.GetDiagnostics().Where(e => e.Severity == DiagnosticSeverity.Error).ToList();

        Assert.True(errors.Count == 0, String.Join(Environment.NewLine, errors.Select(e => e.ToString())));
    }

    /// <summary>派生类遮蔽基类同名成员时，不得回退生成引用被遮蔽成员的代码</summary>
    [Fact(DisplayName = "派生类遮蔽的基类同名成员不生成")]
    public void SkipHiddenBaseMembers()
    {
        var source = "using System;" + Environment.NewLine + "using System.Text.Json.Serialization;" + Environment.NewLine + Stub + Environment.NewLine + HiddenSource;
        var (compilation, result) = GeneratorTestHost.RunWithSymbols(new JsonSerializableGenerator(), source, ["NET5_0_OR_GREATER"], ExtraRefs);
        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;

        // 未被遮蔽的基类成员照常生成；索引器不遮蔽基类同名属性
        Assert.Contains("\"Count\"", text);
        Assert.Contains("\"Item\"", text);

        // 被方法/静态/元组/过时成员遮蔽的基类同名成员不生成
        Assert.DoesNotContain("\"Name\"", text);
        Assert.DoesNotContain("\"Note\"", text);
        Assert.DoesNotContain("\"Code\"", text);
        Assert.DoesNotContain("\"Size\"", text);

        var errors = compilation.GetDiagnostics().Where(e => e.Severity == DiagnosticSeverity.Error).ToList();
        Assert.True(errors.Count == 0, String.Join(Environment.NewLine, errors.Select(e => e.ToString())));
        Assert.DoesNotContain(compilation.GetDiagnostics(), e => e.Id is "CS0618" or "CS0176" or "CS0122");
    }

    /// <summary>成员类型过时（含泛型参数）时不生成，避免生成代码引入 CS0618</summary>
    [Fact(DisplayName = "过时成员类型不生成")]
    public void SkipObsoleteMemberType()
    {
        var source = "using System;" + Environment.NewLine + "using System.Text.Json.Serialization;" + Environment.NewLine + Stub + Environment.NewLine + ObsoleteTypeSource;
        var (compilation, result) = GeneratorTestHost.RunWithSymbols(new JsonSerializableGenerator(), source, ["NET5_0_OR_GREATER"], ExtraRefs);
        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;

        Assert.DoesNotContain("\"Legacy\"", text);
        Assert.DoesNotContain("\"Items\"", text);
        Assert.Contains("\"Count\"", text);

        // 生成文件不得新增过时告警（用户源码自身的 CS0618 与本生成器无关）
        var generatedWarnings = compilation.GetDiagnostics()
            .Where(e => e.Id == "CS0618" && e.Location.SourceTree?.FilePath.Contains("JsonMemberRegistrar") == true)
            .ToList();
        Assert.Empty(generatedWarnings);
    }

    /// <summary>低版本目标（无 NET5_0_OR_GREATER 符号）不生成</summary>
    [Fact(DisplayName = "低版本目标不生成")]
    public void SkipBelowNet5()
    {
        var (_, result) = GeneratorTestHost.RunWithSymbols(new JsonSerializableGenerator(), FullSource, [], ExtraRefs);
        var sources = GeneratorTestHost.GetGeneratedSources(result);

        Assert.Empty(sources);
    }

    /// <summary>为注册类型的直接成员类型生成"一层嵌套"的 DynamicDependency 保留声明</summary>
    [Fact(DisplayName = "嵌套成员类型生成保留声明")]
    public void GeneratesNestedDependency()
    {
        var source = """
using System;
using System.Text.Json.Serialization;

[JsonSerializable(typeof(Outer))]
public partial class NestedContext { }

public class Outer
{
    public String Id { get; set; } = "";
    public Inner? Child { get; set; }
    public Inner[]? Items { get; set; }
}

public class Inner
{
    public Int32 Value { get; set; }
}
""" + Environment.NewLine + Stub;

        var (compilation, result) = GeneratorTestHost.RunWithSymbols(new JsonSerializableGenerator(), source, ["NET5_0_OR_GREATER"], ExtraRefs);
        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;

        // 嵌套类型 Inner 应出现保留声明，且只出现一次（去重）
        Assert.Contains("DynamicDependency", text);
        Assert.Contains("typeof(global::Inner)", text);
        Assert.Equal(1, CountOccurrences(text, "typeof(global::Inner)"));

        // 保根锚点必须从模块初始化器可达，否则裁剪器视为不可达而丢弃
        Assert.Contains("KeepNestedTypesEntry", text);
        Assert.Contains("=> KeepNestedTypes();", text);
        Assert.Equal(2, CountOccurrences(text, "[global::System.Runtime.CompilerServices.ModuleInitializer]"));

        // 生成文件本身可编译
        var errors = compilation.GetDiagnostics().Where(e => e.Severity == DiagnosticSeverity.Error).ToList();
        Assert.True(errors.Count == 0, String.Join(Environment.NewLine, errors.Select(e => e.ToString())));
    }

    private static Int32 CountOccurrences(String text, String value)
    {
        var count = 0;
        var index = 0;
        while ((index = text.IndexOf(value, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += value.Length;
        }

        return count;
    }
    #endregion
}
