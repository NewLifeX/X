using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace NewLife.SourceGenerator;

/// <summary>源生成器诊断描述。用于向使用方提示"该场景未被静态化、已回退反射路径"</summary>
/// <remarks>
/// 仅发 Info 级提示，不阻断构建：生成器未覆盖的调用点仍按原反射路径运行，语义不变，
/// 但在 NativeAOT 下可能因子未保留而失败。开发期配置 <c>NewLifeAotDiagnostics=true</c> 才提示，
/// 避免默认构建在大量回退调用点上刷屏。
/// </remarks>
internal static class GeneratorDiagnostics
{
    /// <summary>服务工厂未生成（实现类型构造不满足"唯一公开无参构造"）</summary>
    public static readonly DiagnosticDescriptor ServiceFactorySkipped = new(
        id: "NLG0001",
        title: "Service factory not generated",
        messageFormat: "Type '{0}' skipped for ServiceFactoryTable: {1}. Container resolution falls back to reflection, which may fail under NativeAOT.",
        category: "NewLife.Aot",
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true);

    /// <summary>Http 控制器方法未生成静态分发（签名无法安全静态化）</summary>
    public static readonly DiagnosticDescriptor ControllerDispatchSkipped = new(
        id: "NLG0002",
        title: "Controller dispatch not generated",
        messageFormat: "Controller '{0}' has no static dispatch table: {1}. Requests fall back to reflection dispatch, which may fail under NativeAOT.",
        category: "NewLife.Aot",
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true);

    /// <summary>是否启用诊断提示。默认关闭，需显式开启 <c>NewLifeAotDiagnostics=true</c></summary>
    /// <param name="options">分析器配置选项</param>
    public static Boolean IsEnabled(AnalyzerConfigOptionsProvider options)
    {
        if (options.GlobalOptions.TryGetValue("build_property.NewLifeAotDiagnostics", out var value) &&
            Boolean.TryParse(value, out var enabled))
            return enabled;

        return false;
    }
}
