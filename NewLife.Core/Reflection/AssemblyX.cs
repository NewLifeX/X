using System.Collections.Concurrent;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using NewLife.Collections;
using NewLife.Configuration;
using NewLife.Log;

namespace NewLife.Reflection;

// 本类为程序集反射工具（动态加载/扫描/类型发现），属运行时加载边界：AOT 与单文件发布下
// Location 为空、LoadFrom/GetTypes 等能力按需裁剪；相关 AOT 语义在每个方法上显式声明

/// <summary>程序集辅助类。使用Create创建，保证每个程序集只有一个辅助类</summary>
public class AssemblyX
{
    #region 属性
    /// <summary>程序集</summary>
    public Assembly Asm { get; }

    private String? _Name;
    /// <summary>名称</summary>
    public String Name => _Name ??= "" + Asm.GetName().Name;

    private String? _Version;
    /// <summary>程序集版本</summary>
    public String Version => _Version ??= "" + Asm.GetName().Version;

    private String? _Title;
    /// <summary>程序集标题</summary>
    public String Title => _Title ??= "" + Asm.GetCustomAttributeValue<AssemblyTitleAttribute, String>();

    private String? _FileVersion;
    /// <summary>文件版本</summary>
    public String FileVersion
    {
        get
        {
            if (_FileVersion == null)
            {
                var ver = Asm.GetCustomAttributeValue<AssemblyInformationalVersionAttribute, String>();
                if (!ver.IsNullOrEmpty())
                {
                    var p = ver.IndexOf('+');
                    if (p > 0) ver = ver[..p];
                }
                _FileVersion = ver;
            }

            _FileVersion ??= Asm.GetCustomAttributeValue<AssemblyFileVersionAttribute, String>();

            _FileVersion ??= "";

            return _FileVersion;
        }
    }

    private DateTime? _Compile;
    /// <summary>编译时间</summary>
    public DateTime Compile
    {
        get
        {
            if (_Compile == null)
            {
                var time = GetCompileTime(Version);
                if (time == time.Date && FileVersion.Contains("-beta")) time = GetCompileTime(FileVersion);

                _Compile = time;
            }
            return _Compile.Value;
        }
    }

    private String? _Company;
    /// <summary>公司名称</summary>
    public String Company => _Company ??= "" + Asm.GetCustomAttributeValue<AssemblyCompanyAttribute, String>();

    private String? _Description;
    /// <summary>说明</summary>
    public String Description => _Description ??= "" + Asm.GetCustomAttributeValue<AssemblyDescriptionAttribute, String>();

    /// <summary>获取包含清单的已加载文件的路径或 UNC 位置。</summary>
    [UnconditionalSuppressMessage("AOT", "IL3000", Justification = AotReason.RuntimeTypeBoundary)]
    public String? Location
    {
        get
        {
            try
            {
                return Asm == null || Asm.IsDynamic ? null : Asm.Location;
            }
            catch { return null; }
        }
    }
    #endregion

    #region 构造
    private AssemblyX(Assembly asm) => Asm = asm;

    private static readonly ConcurrentDictionary<Assembly, AssemblyX> cache = new();
    /// <summary>创建程序集辅助对象</summary>
    /// <param name="asm"></param>
    /// <returns></returns>
    public static AssemblyX? Create(Assembly? asm)
    {
        if (asm == null) return null;

        return cache.GetOrAdd(asm, key => new AssemblyX(key));
    }

    static AssemblyX()
    {
        //AppDomain.CurrentDomain.ReflectionOnlyAssemblyResolve += OnReflectionOnlyAssemblyResolve;
        AppDomain.CurrentDomain.AssemblyResolve += OnAssemblyResolve;
    }

    [ThreadStatic]
    private static Int32 _resolving;

    [UnconditionalSuppressMessage("AOT", "IL3000", Justification = AotReason.RuntimeTypeBoundary)]
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = AotReason.RuntimeTypeBoundary)]
    private static Assembly? OnAssemblyResolve(Object? sender, ResolveEventArgs args)
    {
        if (_resolving > 0) return null;

        var name = args.Name;
        if (name.IsNullOrEmpty() || IsSatelliteResourceAssembly(name)) return null;

        _resolving++;
        try
        {
            // 尝试在请求者所在目录加载
            var file = args.RequestingAssembly?.Location;
            if (!file.IsNullOrEmpty())
            {
                var assemblyName = name;
                var p = assemblyName.IndexOf(',');
                if (p > 0) assemblyName = assemblyName[..p];

                file = Path.GetDirectoryName(file).CombinePath(assemblyName + ".dll");
                if (File.Exists(file)) return Assembly.LoadFrom(file);
            }

            // 辅助解析程序集。程序集加载过程中，被依赖程序集未能解析时，是否协助解析，默认false
            // 只读已初始化的配置：未初始化则放弃本次辅助解析，绝不在此触发配置初始化。
            // 解析回调可能在任意线程持有类初始化锁时被触发，而配置初始化会创建定时器并取用调度器监视器，
            // 与“持有类初始化锁又需要调度器监视器”的线程形成互等死锁（实测：Runtime 类初始化 ⇄ 定时调度器监视器）
            var setting = Config<Setting>.TryGetCurrent();
            if (setting != null && setting.AssemblyResolve) return OnResolve(name);
        }
        catch (Exception ex)
        {
            Trace.WriteLine(ex);
            return null;
        }
        finally
        {
            _resolving--;
        }

        return null;
    }

    private static Boolean IsSatelliteResourceAssembly(String name)
    {
        var p = name.IndexOf(',');
        if (p > 0) name = name[..p];

        return name.EndsWith(".resources", StringComparison.OrdinalIgnoreCase);
    }
    #endregion

    #region 扩展属性
    //private IEnumerable<Type> _Types;
    /// <summary>类型集合，当前程序集的所有类型，包括私有和内嵌，非内嵌请直接调用Asm.GetTypes()</summary>
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = AotReason.RuntimeTypeBoundary)]
    [UnconditionalSuppressMessage("Trimming", "IL2075", Justification = AotReason.RuntimeTypeBoundary)]
    public IEnumerable<Type> Types
    {
        get
        {
            Type?[]? ts;
            try
            {
                ts = Asm.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                if (ex.LoaderExceptions != null && XTrace.Log.Level == LogLevel.Debug)
                {
                    XTrace.WriteLine("Failed to load types from [{0}]{1} with {2} error(s).", this, Location, ex.LoaderExceptions.Length);
                    foreach (var le in ex.LoaderExceptions)
                    {
                        if (le != null) XTrace.WriteException(le);
                    }
                }
                ts = ex.Types;
            }
            if (ts == null || ts.Length <= 0) yield break;

            // 先遍历一次ts，避免取内嵌类型带来不必要的性能损耗
            foreach (var item in ts)
            {
                if (item != null) yield return item;
            }

            var queue = new Queue<Type>();
            foreach (var item in ts)
            {
                if (item != null) queue.Enqueue(item);
            }
            while (queue.Count > 0)
            {
                var item = queue.Dequeue();
                if (item == null) continue;

                var ts2 = item.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance);
                if (ts2 != null && ts2.Length > 0)
                {
                    // 从下一个元素开始插入，让内嵌类紧挨着主类
                    //Int32 k = i + 1;
                    foreach (var elm in ts2)
                    {
                        //if (!list.Contains(item)) list.Insert(k++, item);
                        // Insert将会导致大量的数组复制
                        queue.Enqueue(elm);

                        yield return elm;
                    }
                }
            }
        }
    }

    /// <summary>是否系统程序集</summary>
    public Boolean IsSystemAssembly => CheckSystem(Asm);

    private static Boolean CheckSystem(Assembly asm)
    {
        if (asm == null) return false;

        var name = asm.FullName;
        if (name.IsNullOrEmpty()) return false;

        if (name.EndsWith("PublicKeyToken=b77a5c561934e089")) return true;
        if (name.EndsWith("PublicKeyToken=b03f5f7f11d50a3a")) return true;
        if (name.EndsWith("PublicKeyToken=89845dcd8080cc91")) return true;
        if (name.EndsWith("PublicKeyToken=31bf3856ad364e35")) return true;

        return false;
    }
    #endregion

    #region 静态属性
    /// <summary>入口程序集</summary>
    public static AssemblyX? Entry { get; set; } = Create(Assembly.GetEntryAssembly());

    /// <summary>
    /// 加载过滤器，如果返回 false 表示跳过加载。
    /// </summary>
    public static Func<String, Boolean>? ResolveFilter { get; set; }
    #endregion

    #region 方法
    private readonly ConcurrentDictionary<String, Type?> typeCache2 = new();
    /// <summary>从程序集中查找指定名称的类型</summary>
    /// <param name="typeName"></param>
    /// <returns></returns>
    public Type? GetType(String typeName)
    {
        if (String.IsNullOrEmpty(typeName)) throw new ArgumentNullException(nameof(typeName));

        return typeCache2.GetOrAdd(typeName, GetTypeInternal);
    }

    /// <summary>在程序集中查找类型</summary>
    /// <param name="typeName"></param>
    /// <returns></returns>
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "按名称从程序集动态获取类型；AOT 下未被保留的类型返回空（见分析稿 §5）")]
    private Type? GetTypeInternal(String typeName)
    {
        var type = Asm.GetType(typeName);
        if (type != null) return type;

        // 如果没有包含圆点，说明其不是FullName
        if (!typeName.Contains('.'))
        {
            //try
            //{
            //    var types = Asm.GetTypes();
            //    if (types != null && types.Length > 0)
            //    {
            //        foreach (var item in types)
            //        {
            //            if (item.Name == typeName) return item;
            //        }
            //    }
            //}
            //catch (ReflectionTypeLoadException ex)
            //{
            //    if (XTrace.Debug)
            //    {
            //        //XTrace.WriteException(ex);
            //        XTrace.WriteLine("加载[{0}]{1}的类型时发生个{2}错误！", this, Location, ex.LoaderExceptions.Length);

            //        foreach (var item in ex.LoaderExceptions)
            //        {
            //            XTrace.WriteException(item);
            //        }
            //    }

            //    return null;
            //}
            //catch (Exception ex)
            //{
            //    if (XTrace.Debug) XTrace.WriteException(ex);

            //    return null;
            //}

            // 遍历所有类型，包括内嵌类型
            foreach (var item in Types)
            {
                if (item.Name == typeName) return item;
            }
        }

        return null;
    }
    #endregion

    #region 插件
    private readonly ConcurrentDictionary<Type, List<Type>> _plugins = new();
    /// <summary>查找插件，带缓存</summary>
    /// <param name="baseType">类型</param>
    /// <returns></returns>
    [EditorBrowsable(EditorBrowsableState.Advanced)]
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = AotReason.RuntimeTypeBoundary)]
    public IList<Type> FindPlugins(Type baseType)
    {
        // 如果type是null，则返回所有类型
        if (_plugins.TryGetValue(baseType, out var list)) return list;

        Type?[]? types = null;
        list = [];
        try
        {
            types = Asm.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            // 即使抛出加载异常，也有一部分类型可以用
            types = ex.Types;
            XTrace.WriteException(ex);
        }
        catch (Exception ex)
        {
            XTrace.WriteException(ex);
        }

        if (types != null)
        {
            foreach (var item in types)
            {
                if (item != null && !item.IsInterface && !item.IsAbstract && !item.IsGenericType && item != baseType && item.As(baseType)) list.Add(item);
            }
        }

        _plugins.TryAdd(baseType, list);

        return list;
    }

    /// <summary>查找所有非系统程序集中的所有插件</summary>
    /// <remarks>继承类所在的程序集会引用baseType所在的程序集，利用这一点可以做一定程度的性能优化。</remarks>
    /// <param name="baseType"></param>
    /// <param name="isLoadAssembly">是否从未加载程序集中获取类型。使用仅反射的方法检查目标类型，如果存在，则进行常规加载</param>
    /// <param name="excludeGlobalTypes">指示是否应检查来自所有引用程序集的类型。如果为 false，则检查来自所有引用程序集的类型。 否则，只检查来自非全局程序集缓存 (GAC) 引用的程序集的类型。</param>
    /// <returns></returns>
    [UnconditionalSuppressMessage("AOT", "IL3000", Justification = AotReason.RuntimeTypeBoundary)]
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = AotReason.RuntimeTypeBoundary)]
    public static IEnumerable<Type> FindAllPlugins(Type baseType, Boolean isLoadAssembly = false, Boolean excludeGlobalTypes = true)
    {
        var baseAssemblyName = baseType.Assembly.GetName().Name;

        // 如果基类所在程序集没有强命名，则搜索时跳过所有强命名程序集
        // 因为继承类程序集的强命名要求基类程序集必须强命名
        var signs = baseType.Assembly.GetName().GetPublicKey();
        var hasNotSign = signs == null || signs.Length <= 0;

        var list = new List<Type>();
        foreach (var item in GetAssemblies())
        {
            signs = item.Asm.GetName().GetPublicKey();
            if (hasNotSign && signs != null && signs.Length > 0) continue;

            //// 如果excludeGlobalTypes为true，则指检查来自非GAC引用的程序集
            //if (excludeGlobalTypes && item.Asm.GlobalAssemblyCache) continue;

            // 不搜索系统程序集，不搜索未引用基类所在程序集的程序集，优化性能
            if (item.IsSystemAssembly || !IsReferencedFrom(item.Asm, baseAssemblyName)) continue;

            var ts = item.FindPlugins(baseType);
            foreach (var elm in ts)
            {
                if (!list.Contains(elm))
                {
                    list.Add(elm);
                    yield return elm;
                }
            }
        }
        if (!isLoadAssembly) yield break;
        // NativeAOT 不能加载新的托管程序集，且没有“仅反射”程序集概念，外部插件目录扫描整体跳过
        if (!IsDynamicCodeSupported)
        {
            WarnOnce("FindAllPlugins", "NativeAOT/trimmed: external assembly scanning is skipped; returned plugins are limited to statically referenced assemblies.");
            yield break;
        }

        foreach (var item in ReflectionOnlyGetAssemblies())
        {
            //// 如果excludeGlobalTypes为true，则指检查来自非GAC引用的程序集
            //if (excludeGlobalTypes && item.Asm.GlobalAssemblyCache) continue;

            // 不搜索系统程序集，不搜索未引用基类所在程序集的程序集，优化性能
            if (item.IsSystemAssembly || !IsReferencedFrom(item.Asm, baseAssemblyName)) continue;

            var ts = item.FindPlugins(baseType);
            if (ts != null && ts.Count > 0)
            {
                // 真实加载
                if (XTrace.Debug)
                {
                    // 如果是本目录的程序集，去掉目录前缀
                    var file = item.Asm.Location;
                    var root = AppDomain.CurrentDomain.BaseDirectory;
                    if (!root.IsNullOrEmpty() && file.StartsWithIgnoreCase(root)) file = file.Substring(root.Length).TrimPrefix("\\");
                    XTrace.WriteLine("AssemblyX.FindAllPlugins(\"{0}\") => {1}", baseType.FullName, file);
                }
                var asm2 = Assembly.LoadFrom(item.Asm.Location);
                ts = Create(asm2)?.FindPlugins(baseType);
                if (ts != null)
                {
                    foreach (var elm in ts)
                    {
                        if (!list.Contains(elm))
                        {
                            list.Add(elm);
                            yield return elm;
                        }
                    }
                }
            }
        }
    }

    /// <summary>当前运行时是否支持动态代码。.NET Framework 与非 AOT 运行时为真，NativeAOT 为假</summary>
    /// <remarks>低版本目标框架没有 <c>RuntimeFeature</c>，统一走本属性判断，避免条件编译散落各处</remarks>
    private static Boolean IsDynamicCodeSupported
    {
        get
        {
#if NET5_0_OR_GREATER
            return RuntimeFeature.IsDynamicCodeSupported;
#else
            return true;
#endif
        }
    }

    private static readonly ConcurrentDictionary<String, Byte> _warned = new(StringComparer.Ordinal);

    /// <summary>已记录的 AOT 降级提示次数。用于诊断与测试，确认降级路径被触发且只提示一次</summary>
    public static Int32 DegradationWarningCount => _warned.Count;

    // AOT 降级只在首次触发时提示一次，避免高频调用刷屏；同时让调用方区分"能力不支持"与"确实没有"
    private static void WarnOnce(String api, String message)
    {
        if (!_warned.TryAdd(api, 0)) return;

        XTrace.WriteLine("[{0}] {1}", api, message);
    }

    /// <summary>取调用方程序集。NativeAOT 不支持该能力，返回空</summary>
    /// <returns>调用方程序集；AOT 或受限平台返回空</returns>
    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "GetCallingAssembly 仅动态代码可用；AOT 下按空值降级")]
    private static Assembly? GetCallingAssemblySafe()
    {
        if (!IsDynamicCodeSupported) return null;

        try
        {
            return Assembly.GetCallingAssembly();
        }
        catch (PlatformNotSupportedException)
        {
            return null;
        }
    }

    /// <summary><paramref name="asm"/> 是否引用了 <paramref name="baseAsmName"/></summary>
    /// <param name="asm">程序集</param>
    /// <param name="baseAsmName">被引用程序集全名</param>
    /// <returns></returns>
    /// <remarks>NativeAOT 下运行时没有程序集引用关系（<see cref="Assembly.GetReferencedAssemblies"/> 直接抛 PlatformNotSupportedException），
    /// 此时无法据此筛选，按“可能引用”放行，由后续类型检查决定</remarks>
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = AotReason.RuntimeTypeBoundary)]
    [UnconditionalSuppressMessage("Trimming", "IL2057", Justification = AotReason.RuntimeTypeBoundary)]
    private static Boolean IsReferencedFrom(Assembly asm, String? baseAsmName)
    {
        if (baseAsmName.IsNullOrEmpty()) return false;
        if (asm.GetName().Name.EqualIgnoreCase(baseAsmName)) return true;

        if (!IsDynamicCodeSupported) return true;

        try
        {
            foreach (var item in asm.GetReferencedAssemblies())
            {
                if (item.Name.EqualIgnoreCase(baseAsmName)) return true;
            }
        }
        catch (PlatformNotSupportedException)
        {
            // 部分裁剪运行时同样不提供引用关系，按“可能引用”放行
            return true;
        }

        return false;
    }

    /// <summary>根据名称获取类型</summary>
    /// <param name="typeName">类型名</param>
    /// <param name="isLoadAssembly">是否从未加载程序集中获取类型。使用仅反射的方法检查目标类型，如果存在，则进行常规加载</param>
    /// <returns></returns>
    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = AotReason.RuntimeTypeBoundary)]
    [UnconditionalSuppressMessage("AOT", "IL3000", Justification = AotReason.RuntimeTypeBoundary)]
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = AotReason.RuntimeTypeBoundary)]
    [UnconditionalSuppressMessage("Trimming", "IL2057", Justification = "按类型名（含程序集限定名）动态解析类型；AOT 下未保留的类型返回空（见分析稿 §5）")]
    public static Type? GetType(String typeName, Boolean isLoadAssembly)
    {
        var type = Type.GetType(typeName);
        if (type != null) return type;

        // 数组
        if (typeName.EndsWith("[]"))
        {
            var elemType = GetType(typeName[0..^2], isLoadAssembly);
            if (elemType == null) return null;

            return elemType.MakeArrayType();
        }

        // 加速基础类型识别，忽略大小写
        if (!typeName.Contains('.') && Enum.TryParse<TypeCode>(typeName, true, out var code))
        {
            type = TypeCodeHelper.GetType(code);
            if (type != null) return type;
        }

        // 尝试本程序集。NativeAOT 不支持 GetCallingAssembly，按空值降级
        var asms = new[] {
            Create(Assembly.GetExecutingAssembly()),
            Create(GetCallingAssemblySafe()),
            Create(Assembly.GetEntryAssembly()) };
        var loads = new List<AssemblyX>();

        foreach (var asm in asms)
        {
            if (asm == null || loads.Contains(asm)) continue;
            loads.Add(asm);

            type = asm.GetType(typeName);
            if (type != null) return type;
        }

        // 尝试所有程序集
        foreach (var asm in GetAssemblies())
        {
            if (loads.Contains(asm)) continue;
            loads.Add(asm);

            type = asm.GetType(typeName);
            if (type != null) return type;
        }

        // 尝试加载只读程序集
        if (!isLoadAssembly) return null;
        // NativeAOT 没有只读程序集与动态加载能力，整体跳过
        if (!IsDynamicCodeSupported) return null;

        foreach (var asm in ReflectionOnlyGetAssemblies())
        {
            type = asm.GetType(typeName);
            if (type != null)
            {
                // 真实加载
                var file = asm.Asm.Location;
                try
                {
                    type = null;
                    var asm2 = Assembly.LoadFrom(file);
                    var type2 = Create(asm2)?.GetType(typeName);
                    if (type2 == null) continue;

                    type = type2;
                }
                catch (Exception ex)
                {
                    if (XTrace.Debug) XTrace.WriteException(ex);
                }

                return type;
            }
        }

        return null;
    }
    #endregion

    #region 静态加载
    /// <summary>获取指定程序域所有程序集</summary>
    /// <param name="domain"></param>
    /// <returns></returns>
    public static IEnumerable<AssemblyX> GetAssemblies(AppDomain? domain = null)
    {
        domain ??= AppDomain.CurrentDomain;

        var asms = domain.GetAssemblies();
        if (asms == null || asms.Length <= 0) yield break;

        //return asms.Select(item => Create(item));
        foreach (var item in asms)
        {
            var rs = Create(item);
            if (rs != null) yield return rs;
        }
    }

    private static ICollection<String>? _AssemblyPaths;
    /// <summary>程序集目录集合</summary>
    public static ICollection<String> AssemblyPaths
    {
        [return: NotNull]
        get
        {
            if (_AssemblyPaths == null)
            {
                var set = new HashSet<String>(StringComparer.OrdinalIgnoreCase);

                var basedir = AppDomain.CurrentDomain.BaseDirectory;
                if (!basedir.IsNullOrEmpty()) set.Add(basedir);

                basedir = ".".GetBasePath();
                if (!basedir.IsNullOrEmpty()) set.Add(basedir);

                basedir = ".".GetFullPath();
                if (!basedir.IsNullOrEmpty()) set.Add(basedir);

                basedir = Environment.CurrentDirectory;
                if (!basedir.IsNullOrEmpty()) set.Add(basedir);

                var cfg = Setting.Current;
                if (!cfg.PluginPath.IsNullOrEmpty())
                {
                    var plugin = cfg.PluginPath.GetBasePath();
                    if (!set.Contains(plugin)) set.Add(plugin);

                    plugin = cfg.PluginPath.GetFullPath();
                    if (!set.Contains(plugin)) set.Add(plugin);
                }

                _AssemblyPaths = set;
            }
            return _AssemblyPaths;
        }
        set => _AssemblyPaths = value;
    }

    /// <summary>获取当前程序域所有只反射程序集的辅助类。NETCore不支持只反射加载，该方法动态加载DLL后返回</summary>
    /// <returns></returns>
    public static IEnumerable<AssemblyX> ReflectionOnlyGetAssemblies()
    {
        var loadeds = GetAssemblies().ToList();

        // 先返回已加载的只加载程序集
        var loadeds2 = AppDomain.CurrentDomain.ReflectionOnlyGetAssemblies().Select(e => Create(e)).ToList();
        foreach (var item in loadeds2)
        {
            if (item == null) continue;

            if (loadeds.Any(e => e.Location.EqualIgnoreCase(item.Location))) continue;
            // 尽管目录不一样，但这两个可能是相同的程序集
            // 这里导致加载了不同目录的同一个程序集，然后导致对象容器频繁报错
            //if (loadeds.Any(e => e.Asm.FullName.EqualIgnoreCase(item.Asm.FullName))) continue;
            // 相同程序集不同版本，全名不想等
            if (loadeds.Any(e => e.Asm.GetName().Name.EqualIgnoreCase(item.Asm.GetName().Name))) continue;

            yield return item;
        }

        foreach (var item in AssemblyPaths)
        {
            foreach (var asm in ReflectionOnlyLoad(item)) yield return asm;
        }
    }

    private static readonly ConcurrentHashSet<String> _BakImages = new();
    /// <summary>只反射加载指定路径的所有程序集。NETCore不支持只反射加载，该方法动态加载DLL后返回</summary>
    /// <param name="path"></param>
    /// <returns></returns>
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = AotReason.RuntimeTypeBoundary)]
    public static IEnumerable<AssemblyX> ReflectionOnlyLoad(String path)
    {
        if (!Directory.Exists(path)) yield break;

        // 先返回已加载的只加载程序集
        //var loadeds2 = AppDomain.CurrentDomain.ReflectionOnlyGetAssemblies().Select(e => Create(e)).ToList();
        var loadeds2 = new List<AssemblyX>();
        foreach (var item in AppDomain.CurrentDomain.ReflectionOnlyGetAssemblies())
        {
            var ax = Create(item);
            if (ax != null) loadeds2.Add(ax);
        }

        // 再去遍历目录
        var ss = Directory.GetFiles(path, "*.*", SearchOption.TopDirectoryOnly);
        if (ss == null || ss.Length <= 0) yield break;

        var loadeds = GetAssemblies().ToList();

        var ver = new Version(Assembly.GetExecutingAssembly().ImageRuntimeVersion.TrimStart('v'));

        foreach (var item in ss)
        {
            // 仅尝试加载dll
            if (!item.EndsWithIgnoreCase(".dll")) continue;
            if (_BakImages.Contains(item)) continue;

            if (loadeds.Any(e => e.Location.EqualIgnoreCase(item)) ||
                loadeds2.Any(e => e.Location.EqualIgnoreCase(item))) continue;

            Assembly? asm = null;
            try
            {
                asm = Assembly.LoadFrom(item);
            }
            catch
            {
                _BakImages.TryAdd(item);
            }
            if (asm == null) continue;

            // 不搜索系统程序集，优化性能
            if (CheckSystem(asm)) continue;

            // 尽管目录不一样，但这两个可能是相同的程序集
            // 这里导致加载了不同目录的同一个程序集，然后导致对象容器频繁报错
            //if (loadeds.Any(e => e.Asm.FullName.EqualIgnoreCase(asm.FullName)) ||
            //    loadeds2.Any(e => e.Asm.FullName.EqualIgnoreCase(asm.FullName))) continue;
            // 相同程序集不同版本，全名不想等
            if (loadeds.Any(e => e.Asm.GetName().Name.EqualIgnoreCase(asm.GetName().Name)) ||
                loadeds2.Any(e => e.Asm.GetName().Name.EqualIgnoreCase(asm.GetName().Name))) continue;

            var asmx = Create(asm);
            if (asmx != null) yield return asmx;
        }
    }

    /// <summary>获取当前应用程序的所有程序集，不包括系统程序集，仅限本目录</summary>
    /// <returns></returns>
    [UnconditionalSuppressMessage("AOT", "IL3000", Justification = AotReason.RuntimeTypeBoundary)]
    public static List<AssemblyX> GetMyAssemblies()
    {
        var list = new List<AssemblyX>();
        var hs = new HashSet<String>(StringComparer.OrdinalIgnoreCase);
        var cur = AppDomain.CurrentDomain.BaseDirectory;
        foreach (var asmx in GetAssemblies())
        {
            // 加载程序集列表很容易抛出异常，全部屏蔽
            try
            {
                //if (asmx.FileVersion.IsNullOrEmpty()) continue;

                var file = "";
#if NETFRAMEWORK
                file = asmx.Asm.CodeBase;
#endif
                if (file.IsNullOrEmpty()) file = asmx.Asm.Location;
                if (file.IsNullOrEmpty()) continue;

                if (file.StartsWith("file:///"))
                {
                    file = file.TrimPrefix("file:///");
                    if (Path.DirectorySeparatorChar == '\\')
                        file = file.Replace('/', '\\');
                    else
                        file = file.Replace('\\', '/').EnsureStart("/");
                }
                if (file.IsNullOrEmpty()) continue;
                if (!file.StartsWithIgnoreCase(cur)) continue;

                if (!hs.Contains(file))
                {
                    hs.Add(file);
                    list.Add(asmx);
                }
            }
            catch { }
        }
        return list;
    }

    /// <summary>在对程序集的解析失败时发生</summary>
    /// <param name="name"></param>
    /// <returns></returns>
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = AotReason.RuntimeTypeBoundary)]
    private static Assembly? OnResolve(String name)
    {
        foreach (var item in AppDomain.CurrentDomain.GetAssemblies())
        {
            if (item.FullName == name) return item;
        }

        // 支持加载不同版本
        var p = name.IndexOf(',');
        if (p > 0)
        {
            name = name[..p];
            foreach (var item in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (item.GetName().Name == name) return item;
            }

            // 查找文件并加载
            foreach (var item in AssemblyPaths)
            {
                var file = item.CombinePath(name + ".dll");
                if (File.Exists(file))
                {
                    try
                    {
                        var asm = Assembly.LoadFrom(file);
                        //var asm = Assembly.Load(File.ReadAllBytes(file));
                        if (asm != null && asm.GetName().Name == name) return asm;
                    }
                    catch (Exception ex)
                    {
                        XTrace.WriteException(ex);
                    }
                }
            }
        }

        return null;
    }
    #endregion

    #region 重载
    /// <summary>已重载。</summary>
    /// <returns></returns>
    public override String ToString()
    {
        if (!String.IsNullOrEmpty(Title))
            return Title;
        else
            return Name;
    }

    ///// <summary>判断两个程序集是否相同，避免引用加载和执行上下文加载的相同程序集显示不同</summary>
    ///// <param name="asm1"></param>
    ///// <param name="asm2"></param>
    ///// <returns></returns>
    //public static Boolean Equal(Assembly asm1, Assembly asm2)
    //{
    //    if (asm1 == asm2) return true;

    //    return asm1.FullName == asm2.FullName;
    //}
    #endregion

    #region 辅助
    /// <summary>根据版本号计算得到编译时间</summary>
    /// <param name="version"></param>
    /// <returns></returns>
    public static DateTime GetCompileTime(String version)
    {
        var ss = version?.Split(['.']);
        if (ss == null || ss.Length < 4) return DateTime.MinValue;

        var d = ss[2].ToInt();
        var s = ss[3].ToInt();
        var y = DateTime.Today.Year;

        // 指定年月日的版本格式 1.0.yyyy.mmdd-betaHHMM
        if (d <= y && d >= y - 10)
        {
            var dt = new DateTime(d, 1, 1);
            if (s > 0)
            {
                if (s >= 200) dt = dt.AddMonths(s / 100 - 1);
                s %= 100;
                if (s > 1) dt = dt.AddDays(s - 1);
            }
            else
            {
                var str = ss[3];
                var p = str.IndexOf('-');
                if (p > 0)
                {
                    s = str[..p].ToInt();
                    if (s > 0)
                    {
                        if (s >= 200) dt = dt.AddMonths(s / 100 - 1);
                        s %= 100;
                        if (s > 1) dt = dt.AddDays(s - 1);
                    }

                    if (str.Length >= 4 + 1 + 4)
                    {
                        s = str[^4..].ToInt();
                        if (s > 0) dt = dt.AddHours(s / 100).AddMinutes(s % 100).ToLocalTime();
                    }
                }
            }

            return dt;
        }
        else
        {
            var dt = new DateTime(2000, 1, 1);
            dt = dt.AddDays(d).AddSeconds(s * 2);

            return dt;
        }
    }
    #endregion
}

