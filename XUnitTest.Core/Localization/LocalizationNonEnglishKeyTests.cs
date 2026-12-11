using System;
using System.Collections.Generic;
using System.Globalization;
using NewLife;
using Xunit;

namespace XUnitTest;

/// <summary>多语言体系对“非英文源文”的支持。实体显示名、菜单名等元数据常以中文作源文，同样可登记英文或其他语言译文</summary>
/// <remarks>用例会改写全局词表与 <see cref="Localization.Culture"/>，与其它用例串行执行</remarks>
[Collection("GlobalState")]
public class LocalizationNonEnglishKeyTests
{
    [Fact(DisplayName = "多语言 - 中文源文可注册英文译文并在英文界面生效")]
    public void ChineseKeyToEnglish()
    {
        var zh = CultureInfo.GetCultureInfo("zh-CN");
        var en = CultureInfo.GetCultureInfo("en-US");
        var saved = Localization.Culture;
        try
        {
            Localization.Register(zh, new Dictionary<String, String> { ["界面测试菜单"] = "界面测试菜单" });
            Localization.Register(en, new Dictionary<String, String> { ["界面测试菜单"] = "UI test menu" });

            Localization.Culture = en;
            Assert.Equal("UI test menu", Localization.Translate("界面测试菜单"));

            Localization.Culture = zh;
            Assert.Equal("界面测试菜单", Localization.Translate("界面测试菜单"));
        }
        finally
        {
            Localization.Culture = saved;
            Localization.Unregister(en);
            Localization.Unregister(zh);
        }
    }

    [Fact(DisplayName = "多语言 - 中文源文未注册译文时直接显示源文")]
    public void UnregisteredKeyKeepsSource()
    {
        var en = CultureInfo.GetCultureInfo("en-US");
        var saved = Localization.Culture;
        try
        {
            Localization.Culture = en;
            Assert.Equal("未翻译的中文菜单", Localization.Translate("未翻译的中文菜单"));
        }
        finally
        {
            Localization.Culture = saved;
        }
    }
}
