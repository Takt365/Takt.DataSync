// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Models.Entities.Auth
// 文件名称：TaktDataSyncScript.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：SQL 脚本，对应数据表 Takt_Wpf_DataSync_Script。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

namespace Takt.Models.Entities.Auth;

/// <summary>
/// SQL 脚本。
/// </summary>
/// <remarks>
/// 表名：Takt_Wpf_DataSync_Script。
/// ScriptType：file=单个 SQL 文件，text=SQL 语句。
/// FileName：单个 SQL 文件名，对应运行目录 scripts。
/// SqlText：SQL 语句原文。单个 SQL 文件不把文件内容写入本列。
/// 读取时：file 取文件原文，text 取 SqlText。写入时：file 把原文写回文件。
/// IsEnabled：1=启用，0=停用。
/// InitDb 开启时与权限表、多语言表、脚本日志表一起 CodeFirst。
/// </remarks>
[SugarTable("Takt_Wpf_DataSync_Script", "SQL脚本")]
public class TaktDataSyncScript : TaktAuditEntityBase
{
    /// <summary>
    /// 脚本名称。
    /// </summary>
    [SugarColumn(ColumnName = "ScriptName", ColumnDescription = "脚本名称", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string ScriptName { get; set; } = string.Empty;

    /// <summary>
    /// 脚本类型。
    /// </summary>
    /// <remarks>
    /// file=单个 SQL 文件，text=SQL 语句。
    /// </remarks>
    [SugarColumn(ColumnName = "ScriptType", ColumnDescription = "脚本类型", Length = 20, ColumnDataType = "nvarchar", IsNullable = false, DefaultValue = "text")]
    public string ScriptType { get; set; } = "text";

    /// <summary>
    /// 单个 SQL 文件名。
    /// </summary>
    /// <remarks>
    /// 对应运行目录 scripts 中的文件。SQL 语句行为空。
    /// </remarks>
    [SugarColumn(ColumnName = "FileName", ColumnDescription = "SQL文件名", Length = 260, ColumnDataType = "nvarchar", IsNullable = false, DefaultValue = "")]
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// SQL 语句原文。
    /// </summary>
    /// <remarks>
    /// SQL 语句按用户写入的原文保存。单个 SQL 文件行为空，读取时再取文件原文。nvarchar(max)。
    /// </remarks>
    [SugarColumn(ColumnName = "SqlText", ColumnDescription = "SQL原文", ColumnDataType = "nvarchar(max)", Length = -1, IsNullable = false, DefaultValue = "")]
    public string SqlText { get; set; } = string.Empty;

    /// <summary>
    /// Cron 表达式。
    /// </summary>
    /// <remarks>
    /// Hangfire 五段或六段 Cron。空值表示只允许手工执行。
    /// </remarks>
    [SugarColumn(ColumnName = "Cron", ColumnDescription = "Cron表达式", Length = 80, ColumnDataType = "nvarchar", IsNullable = false)]
    public string Cron { get; set; } = string.Empty;

    /// <summary>
    /// 排序号。
    /// </summary>
    [SugarColumn(ColumnName = "SortOrder", ColumnDescription = "排序号", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 是否启用。
    /// </summary>
    /// <remarks>
    /// 1=启用，0=停用。
    /// </remarks>
    [SugarColumn(ColumnName = "IsEnabled", ColumnDescription = "是否启用", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int IsEnabled { get; set; } = 1;

}
