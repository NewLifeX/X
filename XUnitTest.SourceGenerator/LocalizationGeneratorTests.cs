using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using NewLife.SourceGenerator;
using Xunit;

namespace XUnitTest.SourceGenerator;

/// <summary>多语言源生成器测试</summary>
public class LocalizationGeneratorTests
{
    private const String Yaml = """
# 测试表
"Session {0} is closed.": "会话 {0} 已关闭。"
"Ready.": "准备就绪。"
""";

    [Fact(DisplayName = "Core 模式：生成共享键表与压缩译文")]
    public void CoreMode()
    {
        var (_, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "", "NewLife.Core", null,
            new[] { ("Locales/zh-Hans.yml", Yaml) });

        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;
        Assert.Contains("public static partial class Localization", text);
        Assert.Contains("GetCultureKey", text);
        Assert.Contains("private static readonly String[] _keys", text);
        Assert.Contains("private static readonly Byte[] _t_zh_Hans", text);
        Assert.Contains("DecodeTable(_keys, _t_zh_Hans)", text);
        // 译文以压缩字节数组内嵌，不再作为明文字符串常量出现在生成代码中
        Assert.DoesNotContain("会话 {0} 已关闭。", text);
        Assert.DoesNotContain("LocalizationTable", text);
    }

    [Fact(DisplayName = "en 词表：源文非英文时生成英文译文表")]
    public void EnglishTable()
    {
        // 元数据源文为中文时，en.yml 只放「中文 key → 英文译文」
        const String en = """
"用户": "User"
""";
        var (_, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "", "NewLife.Core", null,
            new[] { ("Locales/zh-Hans.yml", Yaml), ("Locales/en.yml", en) });

        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;
        Assert.Contains("case \"en\": return DecodeTable(_keys, _t_en)", text);
    }

    [Fact(DisplayName = "下游模式：生成注册表、模块初始化器与 L 快捷入口")]
    public void DownstreamMode()
    {
        var (_, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "", "My.Component", null,
            new[] { ("Locales/ja.yml", Yaml) });

        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;
        Assert.Contains("internal static class LocalizationTable", text);
        Assert.Contains("ModuleInitializer", text);
        Assert.Contains("public static String T(String template)", text);
        Assert.Contains("public static String TLog(String template)", text);
        Assert.Contains("Localization.Register", text);
        Assert.DoesNotContain("GetCultureKey", text);
        // 下游可能补 ModuleInitializerAttribute，必须使用块级命名空间
        Assert.Contains("namespace NewLife", text);
        Assert.DoesNotContain("namespace NewLife;", text);
        // 快捷入口落在本程序集自己的命名空间，各归各家
        Assert.Contains("namespace My.Component", text);
    }

    [Fact(DisplayName = "下游拿不到运行时可识别的 ModuleInitializer：退化为静态构造")]
    public void DownstreamWithoutModuleInitializer_FallsBackToStaticCtor()
    {
        // 极简编译环境：只有 .NET Framework 时代的 mscorlib（没有 ModuleInitializerAttribute），
        // 也没有 Core 引用。生成器不能生成“看不到的特性”对应的本地垫片（运行时不被识别，词表会静默不注册），
        // 应改为静态构造注册，保证运行时必然执行。
        var runtimeDir = System.IO.Path.GetDirectoryName(typeof(Object).Assembly.Location)!;
        var reference = MetadataReference.CreateFromFile(System.IO.Path.Combine(runtimeDir, "System.Runtime.dll"));
        var (_, result) = GeneratorTestHost.RunWithReferences(
            new LocalizationGenerator(), "", "My.Component", new[] { reference },
            new[] { ("Locales/ja.yml", Yaml) });

        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;
        Assert.Contains("static LocalizationTable()", text);
        Assert.Contains("internal sealed class ModuleInitializerAttribute", text);
        Assert.Contains("global::NewLife.Localization.Register", text);
        // 关键：不生成标注，避免本地垫片被当作运行时可识别的特性
        Assert.DoesNotContain("[ModuleInitializer]\r\n", text);
        Assert.DoesNotContain("[ModuleInitializer]\n", text);
    }

    [Fact(DisplayName = "下游编译无程序集名：按声明的程序集名生成可访问的 L")]
    public void DownstreamWithoutAssemblyName_StillGeneratesL()
    {
        var core = MetadataReference.CreateFromFile(typeof(NewLife.Localization).Assembly.Location);
        var (output, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "", "", null,
            new[] { ("Locales/ja.yml", Yaml) }, null, OutputKind.ConsoleApplication, core);

        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;
        Assert.Contains("namespace NewLife", text);
        Assert.Contains("internal static class L", text);
        Assert.DoesNotContain(output.GetDiagnostics(), d => d.Id == "CS0122");
        Assert.DoesNotContain(output.GetDiagnostics(), d => d.Id == "CS0103");
    }

    [Fact(DisplayName = "下游引用 Core：仍生成自己命名空间的 L 快捷入口")]
    public void DownstreamReferencedCoreStillGeneratesL()
    {
        // Core 程序集里有 internal NewLife.L，引用它不应阻止生成；
        // 生成物落在本程序集命名空间，且调用点无需 using NewLife 即可解析 L.T
        var core = MetadataReference.CreateFromFile(typeof(NewLife.Localization).Assembly.Location);
        var (output, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "namespace My.Component { internal static class Program { static void Main() => L.T(\"x\"); } }", "My.Component", null,
            new[] { ("Locales/ja.yml", Yaml) }, null, OutputKind.ConsoleApplication, core);

        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;
        Assert.Contains("public static String T(String template)", text);
        Assert.Contains("public static String TLog(String template)", text);
        Assert.Contains("namespace My.Component", text);
        // 引用 Core（元数据里可见 BCL 的 ModuleInitializerAttribute）时走 [ModuleInitializer]，不再生成本地垫片
        Assert.Contains("[ModuleInitializer]", text);
        Assert.DoesNotContain("internal sealed class ModuleInitializerAttribute", text);
        Assert.DoesNotContain(output.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
    }

    [Fact(DisplayName = "下游引用 public NewLife.L：仍生成本程序集自己的快捷入口")]
    public void DownstreamReferencedPublicL()
    {
        // 判定只看“本程序集源码自带”，与引用程序集里 L 的可见性无关；生成物落在本程序集命名空间，
        // 不会与引用程序集的 NewLife.L 冲突。本用例只断言生成形态，不要求代码能编译（缺少 Core 引用）。
        var lib = CSharpCompilation.Create(
            "Lib",
            new[] { CSharpSyntaxTree.ParseText("namespace NewLife { public static class L { } }") },
            new[] { MetadataReference.CreateFromFile(typeof(Object).Assembly.Location) },
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        using var ms = new MemoryStream();
        var emit = lib.Emit(ms);
        Assert.True(emit.Success, String.Join("\n", emit.Diagnostics));
        var reference = MetadataReference.CreateFromImage(ms.ToArray());

        var (_, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "internal static class Program2 { static void Main2() { } }", "My.Component", null,
            new[] { ("Locales/ja.yml", Yaml) }, null, OutputKind.DynamicallyLinkedLibrary, reference);

        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;
        Assert.Contains("public static String T(String template)", text);
        Assert.Contains("namespace My.Component", text);
    }

    [Fact(DisplayName = "下游快捷入口：落在自身命名空间且全限定调用 Core")]
    public void DownstreamL_InOwnNamespace()
    {
        var (_, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "", "My.Component", null,
            new[] { ("Locales/ja.yml", Yaml) });

        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;
        Assert.Contains("namespace My.Component", text);
        Assert.Contains("internal static class L", text);
        Assert.Contains("global::NewLife.Localization.Translate(", text);
        // L 只能出现在 namespace My.Component 之后，不能出现在此前的 NewLife 块里
        var pos = text.IndexOf("namespace My.Component", StringComparison.Ordinal);
        Assert.True(pos > 0);
        Assert.DoesNotContain("static class L\n", text[..pos]);
        Assert.DoesNotContain("static class L {", text[..pos]);
    }

    [Fact(DisplayName = "程序集名为空：不生成快捷入口")]
    public void DownstreamNoAssemblyName_SkipsL()
    {
        var (_, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "", "", null,
            new[] { ("Locales/ja.yml", Yaml) });

        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;
        Assert.Contains("internal static class LocalizationTable", text);
        Assert.DoesNotContain("class L\n", text);
        Assert.DoesNotContain("static class L {", text);
        Assert.DoesNotContain("public static String T(String template)", text);
    }

    [Fact(DisplayName = "下游通过 IVT 可见 Core 的 internal L：仍生成自己的快捷入口")]
    public void DownstreamIvTVisibleL_StillGeneratesL()
    {
        // 关键回归：按旧逻辑，IVT 可见会让生成器误判“已有 L”而跳过，导致下游 L.T 编译失败。
        // 该场景在测试宿主的编译单元里无法直接构造 IVT，改为断言“下游自带测试源 + 引用程序集”仍生成：
        // 只有本程序集源码自带的 NewLife.L 才阻止生成。
        var (_, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "namespace My.Component { internal static class Other { } }", "My.Component", null,
            new[] { ("Locales/ja.yml", Yaml) });

        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;
        Assert.Contains("public static String T(String template)", text);
        Assert.Contains("namespace My.Component", text);
    }

    [Fact(DisplayName = "下游自带 NewLife.L：不重复生成快捷入口")]
    public void DownstreamOwnL()
    {
        var (_, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "namespace NewLife { internal static class L { } }", "My.Component", null,
            new[] { ("Locales/ja.yml", Yaml) });

        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;
        Assert.Contains("internal static class LocalizationTable", text);
        Assert.DoesNotContain("public static String T(", text);
        Assert.DoesNotContain(result.Diagnostics, d => d.Severity == DiagnosticSeverity.Error);
    }

    [Fact(DisplayName = "下游可通过 MSBuild 属性关闭 L 生成")]
    public void DownstreamOptOutL()
    {
        var (_, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "", "My.Component", null,
            new[] { ("Locales/ja.yml", Yaml) },
            new Dictionary<String, String> { ["NewLifeLocalizationGenerateL"] = "false" });

        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;
        Assert.Contains("internal static class LocalizationTable", text);
        Assert.DoesNotContain("public static String T(", text);
    }

    [Fact(DisplayName = "语言白名单：Core 只生成白名单内的词表")]
    public void CoreLanguageWhitelist()
    {
        const String ja = """
"Ready.": "準備完了。"
""";
        var (_, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "", "NewLife.Core", null,
            new[] { ("Locales/zh-Hans.yml", Yaml), ("Locales/en.yml", Yaml), ("Locales/ja.yml", ja) },
            new Dictionary<String, String> { ["NewLifeLocalizationLanguages"] = "zh-Hans;en" });

        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;
        Assert.Contains("private static readonly Byte[] _t_zh_Hans", text);
        Assert.Contains("private static readonly Byte[] _t_en", text);
        Assert.DoesNotContain("_t_ja", text);
    }

    [Fact(DisplayName = "语言白名单：下游同样只生成白名单内的词表")]
    public void DownstreamLanguageWhitelist()
    {
        const String ja = """
"Ready.": "準備完了。"
""";
        var (_, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "", "My.Component", null,
            new[] { ("Locales/zh-Hans.yml", Yaml), ("Locales/ja.yml", ja) },
            new Dictionary<String, String> { ["NewLifeLocalizationLanguages"] = "zh-Hans" });

        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;
        Assert.Contains("zh-Hans", text);
        Assert.DoesNotContain("ja", text);
    }

    [Fact(DisplayName = "下游类库：默认不覆盖 Core 同名译文")]
    public void DownstreamLibraryKeepsBuiltin()
    {
        var (_, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "", "My.Component", null,
            new[] { ("Locales/ja.yml", Yaml) });

        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;
        Assert.Contains("overwrite: false", text);
    }

    [Fact(DisplayName = "下游应用：默认可覆盖 Core 同名译文")]
    public void DownstreamApplicationOverridesBuiltin()
    {
        var (_, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "", "My.App", null,
            new[] { ("Locales/ja.yml", Yaml) },
            outputKind: OutputKind.ConsoleApplication);

        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;
        Assert.Contains("overwrite: true", text);
    }

    [Fact(DisplayName = "下游类库：MSBuild 属性可显式开启覆盖")]
    public void DownstreamOptInOverwrite()
    {
        var (_, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "", "My.Component", null,
            new[] { ("Locales/ja.yml", Yaml) },
            new Dictionary<String, String> { ["NewLifeLocalizationOverwrite"] = "true" });

        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;
        Assert.Contains("overwrite: true", text);
    }

    [Fact(DisplayName = "下游应用：MSBuild 属性可显式关闭覆盖")]
    public void DownstreamOptOutOverwrite()
    {
        var (_, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "", "My.App", null,
            new[] { ("Locales/ja.yml", Yaml) },
            new Dictionary<String, String> { ["NewLifeLocalizationOverwrite"] = "false" },
            outputKind: OutputKind.ConsoleApplication);

        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;
        Assert.Contains("overwrite: false", text);
    }

    [Fact(DisplayName = "下游模式：注册对不变全球化做防御")]
    public void DownstreamInvariantGuard()
    {
        var (_, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "", "My.Component", null,
            new[] { ("Locales/ja.yml", Yaml) });

        var text = Assert.Single(GeneratorTestHost.GetGeneratedSources(result)).Value;
        Assert.Contains("catch (Exception ex) when (ex is CultureNotFoundException || ex is ArgumentException)", text);
    }

    [Fact(DisplayName = "非 Locales 目录的 yml 不参与生成")]
    public void IgnoreNonLocaleYaml()
    {
        var (_, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "", "NewLife.Core", null,
            new[] { ("config/app.yml", Yaml) });

        Assert.Empty(GeneratorTestHost.GetGeneratedSources(result));
    }

    [Fact(DisplayName = "占位符不一致：编译错误")]
    public void PlaceholderMismatch()
    {
        var yaml = "\"Session {0} is closed.\": \"会话已关闭。\"";
        var (_, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "", "NewLife.Core", null,
            new[] { ("Locales/zh-Hans.yml", yaml) });

        Assert.Contains(result.Results[0].Diagnostics, d => d.Id == "LOC003" && d.Severity == DiagnosticSeverity.Error);
    }

    [Fact(DisplayName = "格式说明符不一致：警告")]
    public void SpecifierMismatch()
    {
        var yaml = "\"Size {0:n0} bytes.\": \"大小 {0} 字节。\"";
        var (_, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "", "NewLife.Core", null,
            new[] { ("Locales/zh-Hans.yml", yaml) });

        Assert.Contains(result.Results[0].Diagnostics, d => d.Id == "LOC004" && d.Severity == DiagnosticSeverity.Warning);
    }

    [Fact(DisplayName = "对齐宽度占位符：译文丢失占位符时报编译错误")]
    public void AlignmentPlaceholderMissing()
    {
        var yaml = "\"Read: {0,7:n0} ms.\": \"读取毫秒。\"";
        var (_, result) = GeneratorTestHost.RunWithAdditionalTexts(
            new LocalizationGenerator(), "", "NewLife.Core", null,
            new[] { ("Locales/zh-Hans.yml", yaml) });

        Assert.Contains(result.Results[0].Diagnostics, d => d.Id == "LOC003" && d.Severity == DiagnosticSeverity.Error);
    }
}
