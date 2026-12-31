// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Models.Common
// 文件名称：TaktScriptExecuteResult.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：脚本执行结果，含受影响行数与分批日志。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Common;

/// <summary>
/// 脚本执行结果。
/// </summary>
/// <remarks>
/// AffectedRows 为各批行数合计。
/// SELECT 或 WITH 计结果行数，其余语句计受影响行数。
/// LogText 按 GO 分批记录步骤说明、行数和 PRINT 原文。
/// </remarks>
public sealed class TaktScriptExecuteResult
{
    /// <summary>
    /// 受影响行数合计。
    /// </summary>
    public int AffectedRows { get; set; } = 0;

    /// <summary>
    /// 分批脚本日志。
    /// </summary>
    public string LogText { get; set; } = string.Empty;
}
