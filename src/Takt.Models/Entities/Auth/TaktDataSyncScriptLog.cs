// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Models.Entities.Auth
// 文件名称：TaktDataSyncScriptLog.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：脚本日志，对应数据表 Takt_Wpf_DataSync_ScriptLog。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

namespace Takt.Models.Entities.Auth;

/// <summary>
/// 脚本日志。
/// </summary>
/// <remarks>
/// 表名：Takt_Wpf_DataSync_ScriptLog。
/// TriggerKind：schedule=定时，manual=手工。
/// OperStatus：0=失败，1=成功。
/// SqlText 保存执行当时的脚本原文快照。
/// </remarks>
[SugarTable("Takt_Wpf_DataSync_ScriptLog", "脚本日志表")]
public class TaktDataSyncScriptLog : TaktAuditEntityBase
{
    /// <summary>
    /// 脚本主键。
    /// </summary>
    [SugarColumn(ColumnName = "ScriptId", ColumnDescription = "脚本主键", ColumnDataType = "bigint", IsNullable = false, DefaultValue = "0")]
    public long ScriptId { get; set; } = 0;

    /// <summary>
    /// 脚本名称。
    /// </summary>
    [SugarColumn(ColumnName = "ScriptName", ColumnDescription = "脚本名称", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string ScriptName { get; set; } = string.Empty;

    /// <summary>
    /// SQL 原文快照。
    /// </summary>
    [SugarColumn(ColumnName = "SqlText", ColumnDescription = "SQL原文快照", ColumnDataType = "nvarchar(max)", Length = -1, IsNullable = false)]
    public string SqlText { get; set; } = string.Empty;

    /// <summary>
    /// 触发方式。
    /// </summary>
    /// <remarks>
    /// schedule=定时，manual=手工。
    /// </remarks>
    [SugarColumn(ColumnName = "TriggerKind", ColumnDescription = "触发方式", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string TriggerKind { get; set; } = string.Empty;

    /// <summary>
    /// 开始时间。
    /// </summary>
    [SugarColumn(ColumnName = "StartedAt", ColumnDescription = "开始时间", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime StartedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 结束时间。
    /// </summary>
    [SugarColumn(ColumnName = "FinishedAt", ColumnDescription = "结束时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? FinishedAt { get; set; }

    /// <summary>
    /// 受影响行数。
    /// </summary>
    /// <remarks>
    /// SELECT 或 WITH 返回结果行数；其余语句返回受影响行数。
    /// </remarks>
    [SugarColumn(ColumnName = "AffectedRows", ColumnDescription = "受影响行数", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int AffectedRows { get; set; } = 0;

    /// <summary>
    /// 耗时毫秒。
    /// </summary>
    [SugarColumn(ColumnName = "ElapsedMs", ColumnDescription = "耗时毫秒", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int ElapsedMs { get; set; } = 0;

    /// <summary>
    /// 操作状态。
    /// </summary>
    /// <remarks>
    /// 0=失败，1=成功。
    /// </remarks>
    [SugarColumn(ColumnName = "OperStatus", ColumnDescription = "操作状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int OperStatus { get; set; } = 0;

    /// <summary>
    /// 处理消息。
    /// </summary>
    [SugarColumn(ColumnName = "Message", ColumnDescription = "处理消息", Length = -1, ColumnDataType = "nvarchar", IsNullable = false)]
    public string Message { get; set; } = string.Empty;
}
