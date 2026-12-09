using System;
using System.Collections.Generic;
using System.Reflection;

namespace NewLife.Reflection;

/// <summary>成员访问表。源生成器为标记类型预生成成员读写委托，序列化与配置绑定等场景优先使用，避免反射与表达式编译，NativeAOT 友好</summary>
/// <remarks>
/// 由 NewLife.Core 源生成器在编译期扫描标记（如 <c>[JsonSerializable(typeof(T))]</c>、继承 <c>Config&lt;T&gt;</c> 的配置类）后生成注册代码。
/// 表按"运行时类型 + 成员名"索引，命中时零反射；未命中（派生类实例、未标记类型等）自动回退原有反射路径，行为不变。
/// </remarks>
public static class MemberAccessorTable
{
    #region 属性
    private static readonly Object _lock = new();
    private static volatile Dictionary<(Type, String), Accessor> _map = [];
    #endregion

    #region 方法
    /// <summary>注册成员访问器</summary>
    /// <param name="type">成员所属类型（生成器标记的类型）</param>
    /// <param name="name">成员名</param>
    /// <param name="getter">取值委托，null 表示不可读</param>
    /// <param name="setter">赋值委托，null 表示不可写</param>
    public static void Register(Type type, String name, Func<Object, Object?>? getter, Action<Object, Object?>? setter)
    {
        if (type == null) throw new ArgumentNullException(nameof(type));
        if (name.IsNullOrEmpty()) throw new ArgumentNullException(nameof(name));

        // 写时复制发布（lock 保证唯一写入，volatile 保证所有读者可见）
        lock (_lock)
        {
            var key = (type, name);
            if (!_map.ContainsKey(key))
                _map = new Dictionary<(Type, String), Accessor>(_map) { [key] = new Accessor(name, getter, setter) };
        }
    }

    /// <summary>尝试获取成员取值委托</summary>
    /// <param name="type">成员所属类型</param>
    /// <param name="name">成员名</param>
    /// <returns>取值委托，未注册或不可读时返回 null</returns>
    public static Func<Object, Object?>? TryGetGetter(Type type, String name)
        => _map.TryGetValue((type, name), out var accessor) ? accessor.Getter : null;

    /// <summary>尝试获取成员赋值委托</summary>
    /// <param name="type">成员所属类型</param>
    /// <param name="name">成员名</param>
    /// <returns>赋值委托，未注册或不可写时返回 null</returns>
    public static Action<Object, Object?>? TryGetSetter(Type type, String name)
        => _map.TryGetValue((type, name), out var accessor) ? accessor.Setter : null;

    /// <summary>清空某类型已登记的成员访问器</summary>
    /// <param name="type">成员所属类型</param>
    /// <remarks>主要用于测试隔离，让同一类型可以按需重走反射路径</remarks>
    public static void Clear(Type type)
    {
        if (type == null || _map.Count == 0) return;

        lock (_lock)
        {
            var map = new Dictionary<(Type, String), Accessor>(_map);
            foreach (var key in _map.Keys)
            {
                if (key.Item1 == type) map.Remove(key);
            }
            if (map.Count != _map.Count) _map = map;
        }
    }

    /// <summary>判断某类型是否登记过成员访问器</summary>
    /// <param name="type">成员所属类型</param>
    /// <returns>至少登记过一个成员时返回 true</returns>
    public static Boolean HasAccessors(Type type)
    {
        if (type == null || _map.Count == 0) return false;

        foreach (var key in _map.Keys)
        {
            if (key.Item1 == type) return true;
        }

        return false;
    }
    #endregion

    /// <summary>成员访问器</summary>
    public sealed class Accessor
    {
        /// <summary>成员名</summary>
        public String Name { get; }

        /// <summary>取值委托，不可读时为 null</summary>
        public Func<Object, Object?>? Getter { get; }

        /// <summary>赋值委托，只读成员为 null</summary>
        public Action<Object, Object?>? Setter { get; }

        /// <summary>实例化</summary>
        /// <param name="name">成员名</param>
        /// <param name="getter">取值委托</param>
        /// <param name="setter">赋值委托</param>
        public Accessor(String name, Func<Object, Object?>? getter, Action<Object, Object?>? setter)
        {
            Name = name;
            Getter = getter;
            Setter = setter;
        }
    }

    #region 辅助
    /// <summary>读取成员值。命中生成表时零反射，否则回退反射路径</summary>
    /// <param name="obj">目标对象</param>
    /// <param name="type">目标对象类型</param>
    /// <param name="member">成员</param>
    /// <returns>成员值。取值委托抛 <c>MissingMemberException</c>（成员已被裁剪）时回退反射</returns>
    /// <remarks>
    /// AOT 裁剪后属性元数据可能不可用，普通反射读写会失败；此时源生成登记的委托是唯一能取到成员值的路径。
    /// 登记缺失或委托失效时回退反射，保证裁剪前行为不变。
    /// </remarks>
    internal static Object? GetValue(Object obj, Type type, MemberInfo member)
    {
        if (TryGetGetter(type, member.Name) is not { } getter) return obj.GetValue(member);

        try
        {
            return getter(obj);
        }
        catch (MissingMemberException)
        {
            return obj.GetValue(member);
        }
    }

    /// <summary>判断成员是否按序列化约定被忽略</summary>
    /// <param name="member">成员</param>
    /// <returns>带有 <c>IgnoreDataMember</c>、<c>XmlIgnore</c> 或 <c>JsonIgnore</c> 时返回 true</returns>
    internal static Boolean IsIgnored(MemberInfo member)
    {
        if (member.GetCustomAttribute<System.Runtime.Serialization.IgnoreDataMemberAttribute>() != null) return true;
        if (member.GetCustomAttribute<System.Xml.Serialization.XmlIgnoreAttribute>() != null) return true;
#if NETCOREAPP || NET5_0_OR_GREATER
        if (member.GetCustomAttribute<System.Text.Json.Serialization.JsonIgnoreAttribute>() != null) return true;
#endif

        return false;
    }

    /// <summary>写入成员值。命中生成表时零反射，否则回退反射路径</summary>
    /// <param name="obj">目标对象</param>
    /// <param name="type">目标对象类型</param>
    /// <param name="member">成员</param>
    /// <param name="value">成员值</param>
    internal static void SetValue(Object obj, Type type, MemberInfo member, Object? value)
    {
        if (TryGetSetter(type, member.Name) is { } setter)
            setter(obj, value);
        else
            obj.SetValue(member, value);
    }

    // 注册与查找按 (类型, 成员名) 索引；HasAccessors 只用于判断类型是否被源生成器覆盖
    #endregion
}
