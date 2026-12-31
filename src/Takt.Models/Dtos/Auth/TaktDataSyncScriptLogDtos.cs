// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Models.Dtos.Auth
// 文件名称：TaktDataSyncScriptLogDtos.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：脚本日志 Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Auth;

/// <summary>
/// 脚本日志。
/// </summary>
/// <remarks>
/// 对应实体 TaktDataSyncScriptLog，表 Takt_Wpf_DataSync_ScriptLog。
/// OperStatus：0=失败，1=成功。
/// TriggerKind：schedule=定时，manual=手工。
/// </remarks>
public sealed class TaktDataSyncScriptLogDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;

    /// <summary>
    /// 脚本主键。
    /// </summary>
    public long ScriptId { get; set; } = 0;

    /// <summary>
    /// 脚本名称。
    /// </summary>
    public string ScriptName { get; set; } = string.Empty;

    /// <summary>
    /// SQL 原文快照。
    /// </summary>
    public string SqlText { get; set; } = string.Empty;

    /// <summary>
    /// 触发方式。
    /// </summary>
    public string TriggerKind { get; set; } = string.Empty;

    /// <summary>
    /// 开始时间。
    /// </summary>
    public DateTime StartedAt { get; set; }

    /// <summary>
    /// 结束时间。
    /// </summary>
    public DateTime? FinishedAt { get; set; }

    /// <summary>
    /// 受影响行数。
    /// </summary>
    public int AffectedRows { get; set; } = 0;

    /// <summary>
    /// 耗时毫秒。
    /// </summary>
    public int ElapsedMs { get; set; } = 0;

    /// <summary>
    /// 操作状态。
    /// </summary>
    public int OperStatus { get; set; } = 0;

    /// <summary>
    /// 操作状态文本。
    /// </summary>
    public string OperStatusText { get; set; } = string.Empty;

    /// <summary>
    /// 处理消息。
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间。
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 创建人。
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// 备注。
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 扩展字段。
    /// </summary>
    public string? ExtField { get; set; }
    /// <summary>
    /// 创建 IP 地址。
    /// </summary>
    /// <remarks>
    /// 紧跟 CreatedBy。nvarchar(200)，不可空。
    /// </remarks>
    public string CreatedIpAddr { get; set; } = string.Empty;

    /// <summary>
    /// 更新人。
    /// </summary>
    /// <remarks>
    /// 更新时写入操作用户。nvarchar(200)，可空。
    /// </remarks>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// 更新 IP 地址。
    /// </summary>
    /// <remarks>
    /// 紧跟 UpdatedBy。nvarchar(200)，可空。
    /// </remarks>
    public string? UpdatedIpAddr { get; set; }

    /// <summary>
    /// 更新时间。
    /// </summary>
    /// <remarks>
    /// datetime，可空。
    /// </remarks>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 是否删除。
    /// </summary>
    /// <remarks>
    /// 0=未删除，1=已删除。
    /// </remarks>
    public int IsDeleted { get; set; } = 0;

    /// <summary>
    /// 删除人。
    /// </summary>
    /// <remarks>
    /// 软删除时写入操作用户；未删除时为空。
    /// </remarks>
    public string? DeletedBy { get; set; }

    /// <summary>
    /// 删除 IP 地址。
    /// </summary>
    /// <remarks>
    /// 紧跟 DeletedBy。软删除时写入操作 IP；未删除时为空。
    /// </remarks>
    public string? DeletedIpAddr { get; set; }

    /// <summary>
    /// 删除时间。
    /// </summary>
    /// <remarks>
    /// 软删除时写入删除时刻；未删除时为空。
    /// </remarks>
    public DateTime? DeletedAt { get; set; }

}

/// <summary>
/// 脚本日志查询。
/// </summary>
/// <remarks>
/// 普通查询只使用 Keyword。
/// 高级查询使用除主键外的实体字段。空值表示该字段不过滤。
/// 日期条件使用 Start、End 后缀表示期间。无业务日期时使用创建日期区间。
/// </remarks>
public sealed class TaktDataSyncScriptLogQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 脚本名称。
    /// </summary>
    public string ScriptName { get; set; } = string.Empty;

    /// <summary>
    /// 触发方式。
    /// </summary>
    public string TriggerKind { get; set; } = string.Empty;

    /// <summary>
    /// 操作状态。
    /// </summary>
    public int? OperStatus { get; set; }

    /// <summary>
    /// 创建时间期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public DateTime? CreatedAtStart { get; set; }

    /// <summary>
    /// 创建时间期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public DateTime? CreatedAtEnd { get; set; }
}

/// <summary>
/// 脚本日志新增。
/// </summary>
public class TaktDataSyncScriptLogCreateDto
{
    /// <summary>
    /// 脚本主键。
    /// </summary>
    public long ScriptId { get; set; } = 0;

    /// <summary>
    /// 脚本名称。
    /// </summary>
    public string ScriptName { get; set; } = string.Empty;

    /// <summary>
    /// SQL 原文快照。
    /// </summary>
    public string SqlText { get; set; } = string.Empty;

    /// <summary>
    /// 触发方式。
    /// </summary>
    public string TriggerKind { get; set; } = string.Empty;

    /// <summary>
    /// 开始时间。
    /// </summary>
    public DateTime StartedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 结束时间。
    /// </summary>
    public DateTime? FinishedAt { get; set; }

    /// <summary>
    /// 受影响行数。
    /// </summary>
    public int AffectedRows { get; set; } = 0;

    /// <summary>
    /// 耗时毫秒。
    /// </summary>
    public int ElapsedMs { get; set; } = 0;

    /// <summary>
    /// 操作状态。
    /// </summary>
    public int OperStatus { get; set; } = 0;

    /// <summary>
    /// 处理消息。
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// 备注。
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 扩展字段。
    /// </summary>
    public string? ExtField { get; set; }
}

/// <summary>
/// 脚本日志更新。
/// </summary>
public sealed class TaktDataSyncScriptLogUpdateDto : TaktDataSyncScriptLogCreateDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;
}

/// <summary>
/// 脚本日志导入。
/// </summary>
public sealed class TaktDataSyncScriptLogImportDto
{
    /// <summary>
    /// 脚本名称。
    /// </summary>
    public string ScriptName { get; set; } = string.Empty;

    /// <summary>
    /// 触发方式。
    /// </summary>
    public string TriggerKind { get; set; } = string.Empty;

    /// <summary>
    /// 操作状态。
    /// </summary>
    public int OperStatus { get; set; } = 0;

    /// <summary>
    /// 处理消息。
    /// </summary>
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// 脚本日志导出。
/// </summary>
public sealed class TaktDataSyncScriptLogExportDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;

    /// <summary>
    /// 脚本名称。
    /// </summary>
    public string ScriptName { get; set; } = string.Empty;

    /// <summary>
    /// 触发方式。
    /// </summary>
    public string TriggerKind { get; set; } = string.Empty;

    /// <summary>
    /// 开始时间。
    /// </summary>
    public DateTime StartedAt { get; set; }

    /// <summary>
    /// 受影响行数。
    /// </summary>
    public int AffectedRows { get; set; } = 0;

    /// <summary>
    /// 耗时毫秒。
    /// </summary>
    public int ElapsedMs { get; set; } = 0;

    /// <summary>
    /// 操作状态文本。
    /// </summary>
    public string OperStatusText { get; set; } = string.Empty;

    /// <summary>
    /// 处理消息。
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// 创建人。
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;
}
