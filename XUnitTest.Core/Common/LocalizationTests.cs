using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using NewLife;
using NewLife.Log;
using Xunit;
// 用别名消除竞争：本测试程序集经 IVT 能看到 NewLife.L，源生成器又生成了本程序集自己的 L
using L = NewLife.L;

namespace XUnitTest.Common;

/// <summary>测试集合定义：本类用例会临时改写 <see cref="Localization.Culture"/> 等进程级状态，
/// 与其它用例串行执行，避免并行用例读到被临时改写的语言</summary>
[Collection("GlobalState")]
public class LocalizationTests
{
    private const String Key = "Reset is not supported in streaming mode.";
    private const String NewKey = "Count cannot be negative.";
    private const String Zh = "流式模式不支持复位";
    private static readonly CultureInfo _zh = CultureInfo.GetCultureInfo("zh-Hans");

    #region 基础翻译
    [Fact(DisplayName = "简体中文：按英文原文查到译文")]
    public void Translate_zh_Hans() => Assert.Equal(Zh, Localization.Translate(_zh, Key));

    [Theory(DisplayName = "简体变体：zh / zh-CN / zh-SG 回退到 zh-Hans")]
    [InlineData("zh")]
    [InlineData("zh-CN")]
    [InlineData("zh-SG")]
    public void Translate_zh_variants(String name) => Assert.Equal(Zh, Localization.Translate(CultureInfo.GetCultureInfo(name), Key));

    [Theory(DisplayName = "英文与无表语言：回退英文原文")]
    [InlineData("en-US")]
    [InlineData("en-GB")]
    [InlineData("sw-KE")]
    public void Translate_fallback(String name) => Assert.Equal(Key, Localization.Translate(CultureInfo.GetCultureInfo(name), Key));

    [Fact(DisplayName = "未知键：回退英文原文")]
    public void Translate_unknown_key() => Assert.Equal("Not a translated message.", Localization.Translate(_zh, "Not a translated message."));

    [Fact(DisplayName = "配置元数据：英文源文按语言翻译")]
    public void Translate_config_metadata()
    {
        Assert.Equal("系统设置", Localization.Translate(_zh, "System settings"));
        Assert.Equal("日志等级。只输出大于等于该级别的日志，全部/调试/信息/警告/错误/致命，默认信息", Localization.Translate(_zh, "Log level. Only logs at or above this level are output: All/Debug/Info/Warn/Error/Fatal. Default Info."));
        Assert.Equal("默认语言。可选值与界面语言相同。留空跟随系统；填写受支持的语言后，当请求没有受支持的语言时使用它，并作为日志与配置注释的语言。与界面语言不同，它不锁定界面。", Localization.Translate(_zh, "Default language. Values same as UI language. Empty follows the system; a supported language is used when the request has no supported language and as the log/config-comment language. Unlike UI language, it does not lock the UI."));
        Assert.Equal("Paramètres système", Localization.Translate(CultureInfo.GetCultureInfo("fr"), "System settings"));
    }

    [Fact(DisplayName = "程序集元数据：英文源文在词表中有中文译文")]
    public void Translate_assembly_metadata()
    {
        var asm = typeof(Localization).Assembly;
        var title = asm.GetCustomAttribute<AssemblyTitleAttribute>()?.Title;
        var description = asm.GetCustomAttribute<AssemblyDescriptionAttribute>()?.Description;
        Assert.False(title.IsNullOrEmpty());
        Assert.False(description.IsNullOrEmpty());

        // 元数据保持英文源文，下游反射读取后在展示层按语言翻译
        Assert.NotEqual(title, Localization.Translate(_zh, title!));
        Assert.NotEqual(description, Localization.Translate(_zh, description!));
    }

    [Fact(DisplayName = "属性元数据：所有语言都有译文")]
    public void Translate_metadata()
    {
        Assert.Equal("系统名称", Localization.Translate(_zh, "OS name"));
        Assert.Equal("系統名稱", Localization.Translate(CultureInfo.GetCultureInfo("zh-TW"), "OS name"));
        Assert.Equal("Betriebssystemname", Localization.Translate(CultureInfo.GetCultureInfo("de"), "OS name"));
        Assert.Equal("Nom du système", Localization.Translate(CultureInfo.GetCultureInfo("fr"), "OS name"));
    }

    [Fact(DisplayName = "语言名称：显式指定目标语言时按词表显示")]
    public void Translate_language_names()
    {
        var de = Localization.GetLanguages().FirstOrDefault(e => e.Name == "de-DE");
        Assert.NotNull(de);

        var prev = CultureInfo.CurrentUICulture;
        try
        {
            // 当前界面语言与目标语言不同，走词表而不是区域数据
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
            Assert.Equal("德语", de!.GetName(_zh));
            Assert.Equal("德语 (Deutsch)", de.GetDisplayName(_zh));
        }
        finally
        {
            CultureInfo.CurrentUICulture = prev;
        }
    }

    [Fact(DisplayName = "空值：原样返回")]
    public void Translate_null_or_empty()
    {
        Assert.Null(Localization.Translate((String)null!));
        Assert.Equal("", Localization.Translate(""));
    }

    [Fact(DisplayName = "含制表符的模板：键与译文正常查表")]
    public void Translate_tab_template()
    {
        var key = "Saved {0:n0} items\telapsed {1:n0} ms\tspeed {2:n0} tps\trounds {3:n0}\tspeed {4:n0} tps\tsucceeded {5:n0}";
        var text = Localization.Translate(_zh, key, 1, 2, 3, 4, 5, 6);

        Assert.Contains("保存", text);
        Assert.Contains("\t", text);
    }

    [Theory(DisplayName = "整句词条：状态句整体本地化，不残留英文状态词")]
    [InlineData("The configuration file {1} of {0} failed to load; overwriting with the default configuration.", "加载失败")]
    [InlineData("The configuration file {1} of {0} is missing; overwriting with the default configuration.", "不存在")]
    public void Translate_status_sentence(String key, String expected)
    {
        var text = Localization.Translate(_zh, key, "AppConfig", "app.config");

        Assert.Contains(expected, text);
        Assert.DoesNotContain("failed to load", text);
        Assert.DoesNotContain("missing", text);
    }

    [Theory(DisplayName = "整句词条：动态能力守卫消息整体本地化")]
    [InlineData("NativeAOT/trimmed environments do not support the script engine. Use static registration or an alternative implementation.", "脚本引擎")]
    [InlineData("NativeAOT/trimmed environments do not support plugin dynamic loading. Use static registration or an alternative implementation.", "插件动态加载")]
    public void Translate_dynamic_code_sentence(String key, String expected)
    {
        var text = Localization.Translate(_zh, key);

        Assert.Contains(expected, text);
        Assert.DoesNotContain("script engine", text);
        Assert.DoesNotContain("plugin dynamic loading", text);
    }
    #endregion

    #region 格式化
    [Fact(DisplayName = "格式化：保留占位符参数")]
    public void Translate_format()
    {
        Assert.Equal("消息体未读满：期望 10 字节，实读 3 字节", Localization.Translate(_zh, "Message body is incomplete; expected {0} bytes, read {1} bytes.", 10, 3));
    }

    [Fact(DisplayName = "格式化：保留数字格式说明符并跟随目标文化")]
    public void Translate_format_specifier()
    {
        var key = "Download completed. Size: {0:n0} bytes, elapsed: {1:n0} ms";
        Assert.Equal("下载完成！大小1,234字节，耗时56ms", Localization.Translate(_zh, key, 1234, 56));

        var de = CultureInfo.GetCultureInfo("de-DE");
        try
        {
            Localization.Register(de, new Dictionary<String, String>
            {
                [key] = "下载完成，大小 {0:n0} 字节，耗时 {1:n0} 毫秒",
            }, true);

            // 期望值由目标区域自身的格式化规则产生，避免不变量全球化（无 ICU 数据）下分组符号差异
            var expected = String.Format(de, "下载完成，大小 {0:n0} 字节，耗时 {1:n0} 毫秒", 1234, 56);
            Assert.Equal(expected, Localization.Translate(de, key, 1234, 56));
        }
        finally
        {
            Localization.Unregister(de);
        }
    }

    [Fact(DisplayName = "译文占位符不合法：回退英文，不抛新异常")]
    public void Translate_bad_translation_falls_back()
    {
        var key = "Message body is incomplete; expected {0} bytes, read {1} bytes.";
        try
        {
            Localization.Register(_zh, new Dictionary<String, String>
            {
                [key] = "坏译文 {0} {1} {2}",
            }, true);

            Assert.Equal("Message body is incomplete; expected 5 bytes, read 3 bytes.", Localization.Translate(_zh, key, 5, 3));
        }
        finally
        {
            Localization.Unregister(_zh);
        }
    }
    #endregion

    #region 注册与覆盖
    [Fact(DisplayName = "注册覆盖表：默认不覆盖内置译文")]
    public void Register_does_not_override_by_default()
    {
        try
        {
            Localization.Register(_zh, new Dictionary<String, String> { [Key] = "覆盖译文" });

            Assert.Equal(Zh, Localization.Translate(_zh, Key));
        }
        finally
        {
            Localization.Unregister(_zh);
        }
    }

    [Fact(DisplayName = "全部内置语言：解压后都能查到译文")]
    public void AllBuiltinLanguages()
    {
        var cultures = new[]
        {
            "zh-Hans", "zh-Hant", "ja", "ko", "vi", "th", "id", "ms", "hi", "bn",
            "ar", "he", "fa", "de", "fr", "es", "pt", "it", "nl", "pl",
            "cs", "sv", "da", "nb", "fi", "el", "ro", "hu", "ru", "uk", "tr",
        };
        var saved = Localization.Culture;
        var missing = new List<String>();
        try
        {
            foreach (var name in cultures)
            {
                Localization.Culture = CultureInfo.GetCultureInfo(name);
                if (Localization.Translate(Key) == Key || Localization.Translate(NewKey) == NewKey) missing.Add(name);
            }
        }
        finally
        {
            Localization.Culture = saved;
        }

        Assert.Empty(missing);
    }

    [Fact(DisplayName = "注册覆盖表：显式 overwrite 可改内置译文")]
    public void Register_overwrite()
    {
        try
        {
            Localization.Register(_zh, new Dictionary<String, String> { [Key] = "覆盖译文" }, true);

            Assert.Equal("覆盖译文", Localization.Translate(_zh, Key));
        }
        finally
        {
            Localization.Unregister(_zh);
        }
    }

    [Fact(DisplayName = "多次注册：默认先注册者优先，overwrite 后注册者优先")]
    public void Register_multiple_times()
    {
        var key = "Localization test {0}.";
        var culture = CultureInfo.GetCultureInfo("sw-KE");
        try
        {
            Localization.Register(culture, new Dictionary<String, String> { [key] = "第一次" });
            Localization.Register(culture, new Dictionary<String, String> { [key] = "第二次" });
            Assert.Equal("第一次", Localization.Translate(culture, key));

            Localization.Register(culture, new Dictionary<String, String> { [key] = "第三次" }, true);
            Assert.Equal("第三次", Localization.Translate(culture, key));
        }
        finally
        {
            Localization.Unregister(culture);
        }
    }

    [Fact(DisplayName = "多次注册不同键：累加合并而非清空已有内容")]
    public void Register_accumulates()
    {
        var culture = CultureInfo.GetCultureInfo("sw-KE");
        var first = "Localization accumulate first {0}.";
        var second = "Localization accumulate second {0}.";
        try
        {
            Localization.Register(culture, new Dictionary<String, String> { [first] = "第一 {0}" });
            Localization.Register(culture, new Dictionary<String, String> { [second] = "第二 {0}" });

            Assert.Equal("第一 1", Localization.Translate(culture, first, 1));
            Assert.Equal("第二 2", Localization.Translate(culture, second, 2));

            // 覆盖注册同样只影响表中出现的键，未出现的键保持不变
            Localization.Register(culture, new Dictionary<String, String> { [first] = "覆盖 {0}" }, true);
            Assert.Equal("覆盖 1", Localization.Translate(culture, first, 1));
            Assert.Equal("第二 2", Localization.Translate(culture, second, 2));
        }
        finally
        {
            Localization.Unregister(culture);
        }
    }

    [Fact(DisplayName = "注册新语言：无需编译即可新增译文")]
    public void Register_new_language()
    {
        var culture = CultureInfo.GetCultureInfo("sw-KE");
        try
        {
            Localization.Register(culture, new Dictionary<String, String> { [Key] = "Maudhui ya jaribio" });

            Assert.Equal("Maudhui ya jaribio", Localization.Translate(culture, Key));
            Assert.Equal(Key, Localization.Translate(CultureInfo.GetCultureInfo("sq-AL"), Key));
        }
        finally
        {
            Localization.Unregister(culture);
        }
    }

    [Fact(DisplayName = "繁体变体：zh-TW / zh-HK 命中 zh-Hant 注册表")]
    public void Register_zh_Hant_mapping()
    {
        try
        {
            Localization.Register(CultureInfo.GetCultureInfo("zh-Hant"), new Dictionary<String, String> { [Key] = "繁體譯文" }, true);

            Assert.Equal("繁體譯文", Localization.Translate(CultureInfo.GetCultureInfo("zh-TW"), Key));
            Assert.Equal("繁體譯文", Localization.Translate(CultureInfo.GetCultureInfo("zh-HK"), Key));
        }
        finally
        {
            Localization.Unregister(CultureInfo.GetCultureInfo("zh-Hant"));
        }
    }

    [Fact(DisplayName = "注册参数校验：null 语言抛 ArgumentNullException，空表忽略")]
    public void Register_arguments()
    {
        Assert.Throws<ArgumentNullException>(() => Localization.Register(null!, new Dictionary<String, String>()));
        Assert.False(Localization.Unregister(null!));

        Localization.Register(_zh, new Dictionary<String, String>());
        Assert.Equal(Zh, Localization.Translate(_zh, Key));
    }

    [Fact(DisplayName = "注销未知语言：返回 false")]
    public void Unregister_unknown()
    {
        // 下游程序集（如 NewLife.Remoting）会在模块初始化时把自带词表注册为覆盖表，
        // 连内置语言（如 ja-JP）也可能存在覆盖表，因此用没有词表的语言代表未知语言
        var culture = CultureInfo.GetCultureInfo("sw-KE");
        Localization.Unregister(culture);

        Assert.False(Localization.Unregister(culture));
    }
    #endregion

    #region 请求语言
    [Theory(DisplayName = "支持语言：内置语言与父级匹配命中，未知语言不命中")]
    [InlineData("en-US", true)]
    [InlineData("en-GB", true)]
    [InlineData("zh-CN", true)]
    [InlineData("zh-HK", true)]
    [InlineData("zh-TW", true)]
    [InlineData("fr-FR", true)]
    [InlineData("fr-CA", true)]
    [InlineData("de-AT", true)]
    [InlineData("pt-BR", true)]
    [InlineData("sw-KE", false)]
    public void IsSupported_cultures(String name, Boolean expected) => Assert.Equal(expected, Localization.IsSupported(CultureInfo.GetCultureInfo(name)));

    [Fact(DisplayName = "支持语言：空值与 Invariant 文化不视为支持")]
    public void IsSupported_null_or_invariant()
    {
        Assert.False(Localization.IsSupported(null!));
        Assert.False(Localization.IsSupported(CultureInfo.InvariantCulture));
    }

    [Fact(DisplayName = "支持语言：运行时注册的新语言也视为支持")]
    public void IsSupported_registered()
    {
        var culture = CultureInfo.GetCultureInfo("sw-KE");
        var key = "Localization support test {0}.";
        try
        {
            Assert.False(Localization.IsSupported(culture));

            Localization.Register(culture, new Dictionary<String, String> { [key] = "Jaribio {0}." });

            Assert.True(Localization.IsSupported(culture));
            Assert.Equal("Jaribio 1.", Localization.Translate(culture, key, 1));
        }
        finally
        {
            Localization.Unregister(culture);
        }
    }

    [Fact(DisplayName = "语言选项：运行时注册的新语言会补进下拉框")]
    public void GetLanguageOptions_registered()
    {
        var culture = CultureInfo.GetCultureInfo("sw-KE");
        var key = "Localization available list test {0}.";
        try
        {
            Assert.DoesNotContain("sw-KE", Localization.GetLanguageOptions().Keys);

            Localization.Register(culture, new Dictionary<String, String> { [key] = "Orodha {0}." });

            Assert.Contains("sw-KE", Localization.GetLanguageOptions().Keys);
        }
        finally
        {
            Localization.Unregister(culture);
        }
    }

    [Fact(DisplayName = "请求语言：按 q 权重选择最高权重的受支持语言")]
    public void RequestCulture_parse_supported_quality()
    {
        Assert.Equal("zh-CN", RequestCultureScope.ParseAcceptLanguage("fr-FR;q=0.5, zh-CN;q=0.9, en;q=0.8")!.Name);
        Assert.Equal("fr-FR", RequestCultureScope.ParseAcceptLanguage("sw-KE;q=1.0, fr-FR;q=0.5")!.Name);
        Assert.Equal("fr-FR", RequestCultureScope.ParseAcceptLanguage("fr-FR;q=0.9, zh-CN;q=0.9")!.Name);
        Assert.Null(RequestCultureScope.ParseAcceptLanguage("sw-KE;q=1.0, af-ZA;q=0.5"));
        Assert.Null(RequestCultureScope.ParseAcceptLanguage("fr-FR;q=0"));
        Assert.Equal("zh-CN", RequestCultureScope.ParseAcceptLanguage("fr-FR;q=0, zh-CN;q=0.5")!.Name);
        Assert.Null(RequestCultureScope.ParseAcceptLanguage("*"));
        Assert.Null(RequestCultureScope.ParseAcceptLanguage(""));
        Assert.Null(RequestCultureScope.ParseAcceptLanguage("invalid-!!"));
    }

    [Fact(DisplayName = "请求语言：切换 UI 文化并在释放后还原")]
    public void RequestCulture_scope_switch_and_restore()
    {
        var saved = Localization.Culture;
        var savedUI = CultureInfo.CurrentUICulture;
        try
        {
            Localization.Culture = null;
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");

            using (RequestCultureScope.Create("sw-KE;q=1.0, fr-FR;q=0.5"))
            {
                Assert.Equal("fr-FR", CultureInfo.CurrentUICulture.Name);
                Assert.Equal("La réinitialisation n'est pas prise en charge en mode flux.", Localization.Translate(Key));
            }

            Assert.Equal("en-US", CultureInfo.CurrentUICulture.Name);
        }
        finally
        {
            Localization.Culture = saved;
            CultureInfo.CurrentUICulture = savedUI;
        }
    }

    [Fact(DisplayName = "请求语言：全局固定 Culture 时忽略请求语言")]
    public void RequestCulture_scope_ignores_fixed_culture()
    {
        var saved = Localization.Culture;
        var savedUI = CultureInfo.CurrentUICulture;
        try
        {
            Localization.Culture = CultureInfo.GetCultureInfo("en-US");
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");

            using (RequestCultureScope.Create("zh-CN"))
            {
                Assert.Equal("en-US", CultureInfo.CurrentUICulture.Name);
                Assert.Equal(Key, Localization.Translate(Key));
            }
        }
        finally
        {
            Localization.Culture = saved;
            CultureInfo.CurrentUICulture = savedUI;
        }
    }
    #endregion

    #region 异常与并发
    [Fact(DisplayName = "XException：默认英文环境下输出英文原文")]
    public void XException_english()
    {
        Assert.Equal(Key, new XException(Key).Message);
        Assert.Equal("Message body is incomplete; expected 5 bytes, read 3 bytes.", new XException("Message body is incomplete; expected {0} bytes, read {1} bytes.", 5, 3).Message);
    }

    [Fact(DisplayName = "并发读取：翻译结果稳定")]
    public void Translate_concurrent()
    {
        var errors = 0;
        Parallel.For(0, 2000, _ =>
        {
            if (Localization.Translate(_zh, Key) != Zh) Interlocked.Increment(ref errors);
        });

        Assert.Equal(0, errors);
    }

    [Fact(DisplayName = "XException：强制 Culture 后输出对应语言")]
    public void XException_uses_culture()
    {
        var saved = Localization.Culture;
        try
        {
            Localization.Culture = _zh;
            Assert.Equal(Zh, new XException(Key).Message);
        }
        finally
        {
            Localization.Culture = saved;
        }
    }

    [Fact(DisplayName = "Logger.Format：日志按 LogCulture 渲染")]
    public void Logger_format_uses_log_culture()
    {
        var saved = Localization.LogCulture;
        try
        {
            Localization.LogCulture = _zh;
            var log = new ProbeLogger();
            Assert.Equal(Zh, log.Probe(Key));
            Assert.Equal("消息体未读满：期望 5 字节，实读 3 字节", log.Probe("Message body is incomplete; expected {0} bytes, read {1} bytes.", 5, 3));
        }
        finally
        {
            Localization.LogCulture = saved;
        }
    }

    [Fact(DisplayName = "Logger.FormatMessage：Logger 路径保留异常特殊处理")]
    public void Logger_format_message_uses_logger_format()
    {
        var saved = Localization.LogCulture;
        try
        {
            Localization.LogCulture = _zh;
            var log = new ProbeLogger();
            Assert.Equal("消息体未读满：期望 5 字节，实读 3 字节", Logger.FormatMessage(log, "Message body is incomplete; expected {0} bytes, read {1} bytes.", [5, 3]));

            var ex = new InvalidOperationException("boom");
            Assert.Equal(ex.GetMessage(), Logger.FormatMessage(log, "{0}", [ex]));
        }
        finally
        {
            Localization.LogCulture = saved;
        }
    }

    [Fact(DisplayName = "Logger.FormatMessage：非 Logger 日志器回退 TranslateForLog")]
    public void Logger_format_message_falls_back()
    {
        var saved = Localization.LogCulture;
        try
        {
            Localization.LogCulture = _zh;
            var log = new PlainLog();
            Assert.Equal("消息体未读满：期望 5 字节，实读 3 字节", Logger.FormatMessage(log, "Message body is incomplete; expected {0} bytes, read {1} bytes.", [5, 3]));
        }
        finally
        {
            Localization.LogCulture = saved;
        }
    }

    [Fact(DisplayName = "L.TLog：按日志语言翻译，与 L.T 的界面语言相互独立")]
    public void L_TLog_uses_log_culture()
    {
        var savedCulture = Localization.Culture;
        var savedLogCulture = Localization.LogCulture;
        try
        {
            Localization.Culture = _zh;
            Localization.LogCulture = CultureInfo.GetCultureInfo("en-US");
            Assert.Equal(Zh, L.T(Key));
            Assert.Equal(Key, L.TLog(Key));

            Localization.Culture = CultureInfo.GetCultureInfo("en-US");
            Localization.LogCulture = _zh;
            Assert.Equal(Key, L.T(Key));
            Assert.Equal(Zh, L.TLog(Key));
            Assert.Equal("消息体未读满：期望 5 字节，实读 3 字节", L.TLog("Message body is incomplete; expected {0} bytes, read {1} bytes.", 5, 3));
        }
        finally
        {
            Localization.Culture = savedCulture;
            Localization.LogCulture = savedLogCulture;
        }
    }

    [Fact(DisplayName = "L.TLog：未设置日志语言时回退默认语言而非请求语言")]
    public void L_TLog_falls_back_to_default_culture()
    {
        var savedCulture = Localization.Culture;
        var savedLogCulture = Localization.LogCulture;
        var savedDefault = Localization.DefaultCulture;
        var savedThread = CultureInfo.DefaultThreadCurrentUICulture;
        var savedCurrent = CultureInfo.CurrentUICulture;
        try
        {
            Localization.Culture = null;
            Localization.LogCulture = null;
            Localization.SetDefaultLanguage("zh-CN");

            // 模拟请求线程已切到英文，日志仍应使用站点默认语言
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");

            Assert.Equal(Zh, L.TLog(Key));
        }
        finally
        {
            Localization.Culture = savedCulture;
            Localization.LogCulture = savedLogCulture;
            Localization.SetDefaultLanguage(savedDefault?.Name);
            CultureInfo.DefaultThreadCurrentUICulture = savedThread;
            CultureInfo.CurrentUICulture = savedCurrent;
        }
    }

    [Fact(DisplayName = "设置：默认语言作为界面与日志兜底，不锁定界面")]
    public void Setting_default_language()
    {
        var set = new Setting();
        var savedCulture = Localization.Culture;
        var savedLogCulture = Localization.LogCulture;
        var savedForced = Localization.ForcedLanguage;
        var savedDefault = Localization.DefaultCulture;
        var savedThread = CultureInfo.DefaultThreadCurrentUICulture;
        try
        {
            // 界面锁定中文，日志跟随锁定语言；默认语言仅作为兜底存在
            set.Language = "zh-CN";
            set.DefaultLanguage = "en-US";
            set.ApplyLanguage();

            Assert.Equal("zh-CN", Localization.Culture?.Name);
            Assert.Equal("zh-CN", Localization.LogCulture?.Name);
            Assert.Equal("en-US", Localization.DefaultCulture?.Name);
            Assert.Equal(Zh, L.T(Key));
            Assert.Equal(Zh, L.TLog(Key));

            // 界面不锁定，默认语言同时作为界面与日志兜底
            set.Language = "";
            set.DefaultLanguage = "zh-CN";
            set.ApplyLanguage();

            Assert.Null(Localization.Culture);
            Assert.Equal("zh-CN", Localization.DefaultCulture?.Name);
            Assert.Equal("zh-CN", Localization.LogCulture?.Name);
            Assert.Equal(Zh, L.TLog(Key));

            // 默认语言清空后，日志回到启动时的系统语言
            set.DefaultLanguage = "";
            set.ApplyLanguage();

            Assert.Null(Localization.DefaultCulture);
            Assert.Null(Localization.LogCulture);
        }
        finally
        {
            // ForcedLanguage 只有 SetLanguage 能改，先按原值设回去，再覆盖宿主的自定义语言
            Localization.SetLanguage(savedForced);
            Localization.Culture = savedCulture;
            Localization.LogCulture = savedLogCulture;
            Localization.SetDefaultLanguage(savedDefault?.Name);
            CultureInfo.DefaultThreadCurrentUICulture = savedThread;
        }
    }

    [Fact(DisplayName = "设置：环境变量优先于配置文件，非法值回退配置")]
    public void Setting_environment_overrides_config()
    {
        var set = new Setting();
        var savedCulture = Localization.Culture;
        var savedLogCulture = Localization.LogCulture;
        var savedForced = Localization.ForcedLanguage;
        var savedDefault = Localization.DefaultCulture;
        var savedThread = CultureInfo.DefaultThreadCurrentUICulture;
        var oldLanguage = Environment.GetEnvironmentVariable("Language");
        var oldDefault = Environment.GetEnvironmentVariable("DefaultLanguage");
        try
        {
            set.Language = "en-US";
            set.DefaultLanguage = "en-US";

            Environment.SetEnvironmentVariable("Language", "zh-CN");
            Environment.SetEnvironmentVariable("DefaultLanguage", "zh-CN");
            set.ApplyLanguage();

            Assert.Equal("zh-CN", Localization.ForcedLanguage);
            Assert.Equal("zh-CN", Localization.DefaultCulture?.Name);
            Assert.Equal("zh-CN", Localization.LogCulture?.Name);

            // 环境变量非法时回退配置文件
            Environment.SetEnvironmentVariable("Language", "sw-KE");
            Environment.SetEnvironmentVariable("DefaultLanguage", "sw-KE");
            set.ApplyLanguage();

            Assert.Equal("en-US", Localization.ForcedLanguage);
            Assert.Equal("en-US", Localization.DefaultCulture?.Name);
        }
        finally
        {
            Environment.SetEnvironmentVariable("Language", oldLanguage);
            Environment.SetEnvironmentVariable("DefaultLanguage", oldDefault);
            Localization.SetLanguage(savedForced);
            Localization.Culture = savedCulture;
            Localization.LogCulture = savedLogCulture;
            Localization.SetDefaultLanguage(savedDefault?.Name);
            CultureInfo.DefaultThreadCurrentUICulture = savedThread;
        }
    }

    #endregion

    private sealed class ProbeLogger : Logger
    {
        public String Probe(String format, params Object?[] args) => Format(format, args);

        protected override void OnWrite(LogLevel level, String format, params Object?[] args) { }
    }

    private sealed class PlainLog : ILog
    {
        public Boolean Enable { get; set; } = true;

        public LogLevel Level { get; set; } = LogLevel.Info;

        public void Write(LogLevel level, String format, params Object?[] args) { }

        public void Debug(String format, params Object?[] args) { }

        public void Info(String format, params Object?[] args) { }

        public void Warn(String format, params Object?[] args) { }

        public void Error(String format, params Object?[] args) { }

        public void Fatal(String format, params Object?[] args) { }
    }
}

