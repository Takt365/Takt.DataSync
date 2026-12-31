// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Models.Dtos.Auth
// 文件名称：TaktDataSyncScriptDtos.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：SQL 脚本 Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Auth;

/// <summary>
/// SQL 脚本。
/// </summary>
/// <remarks>
/// 对应实体 TaktDataSyncScript，表 Takt_Wpf_DataSync_Script。
/// ScriptType：file=单个 SQL 文件，text=SQL 语句。
/// SqlText：读取后的原文。file 为文件原文，text 为语句原文。保存 file 时把原文写回文件。
/// IsEnabled：1=启用，0=停用。
/// </remarks>
public sealed class TaktDataSyncScriptDto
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
    /// 脚本类型。
    /// </summary>
    /// <remarks>
    /// file=单个 SQL 文件，text=SQL 语句。
    /// </remarks>
    public string ScriptType { get; set; } = "text";

    /// <summary>
    /// 脚本类型显示名称。
    /// </summary>
    public string ScriptTypeName { get; set; } = string.Empty;

    /// <summary>
    /// 单个 SQL 文件名。
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// SQL 原文。
    /// </summary>
    /// <remarks>
    /// 单个 SQL 文件为文件原文，SQL 语句为表内原文。
    /// </remarks>
    public string SqlText { get; set; } = string.Empty;

    /// <summary>
    /// Cron 表达式。
    /// </summary>
    public string Cron { get; set; } = string.Empty;

    /// <summary>
    /// 排序号。
    /// </summary>
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 是否启用。
    /// </summary>
    public int IsEnabled { get; set; } = 1;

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
/// SQL 脚本查询。
/// </summary>
/// <remarks>
/// 普通查询只使用 Keyword。
/// 高级查询使用除主键外的实体字段。空值表示该字段不过滤。
/// 日期条件使用 Start、End 后缀表示期间。无业务日期时使用创建日期区间。
/// </remarks>
public sealed class TaktDataSyncScriptQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 脚本名称。
    /// </summary>
    public string ScriptName { get; set; } = string.Empty;

    /// <summary>
    /// 脚本类型。
    /// </summary>
    public string ScriptType { get; set; } = string.Empty;

    /// <summary>
    /// 是否启用。
    /// </summary>
    public int? IsEnabled { get; set; }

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
/// SQL 脚本新增。
/// </summary>
public class TaktDataSyncScriptCreateDto
{
    /// <summary>
    /// 脚本名称。
    /// </summary>
    public string ScriptName { get; set; } = string.Empty;

    /// <summary>
    /// 脚本类型。
    /// </summary>
    /// <remarks>
    /// file=单个 SQL 文件，text=SQL 语句。
    /// </remarks>
    public string ScriptType { get; set; } = "text";

    /// <summary>
    /// 单个 SQL 文件名。
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// SQL 语句原文。
    /// </summary>
    public string SqlText { get; set; } = string.Empty;

    /// <summary>
    /// Cron 表达式。
    /// </summary>
    public string Cron { get; set; } = string.Empty;

    /// <summary>
    /// 排序号。
    /// </summary>
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 是否启用。
    /// </summary>
    public int IsEnabled { get; set; } = 1;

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
/// SQL 脚本更新。
/// </summary>
public sealed class TaktDataSyncScriptUpdateDto : TaktDataSyncScriptCreateDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;
}

/// <summary>
/// SQL 脚本导入。
/// </summary>
public sealed class TaktDataSyncScriptImportDto
{
    /// <summary>
    /// 脚本名称。
    /// </summary>
    public string ScriptName { get; set; } = string.Empty;

    /// <summary>
    /// 脚本类型。
    /// </summary>
    public string ScriptType { get; set; } = "text";

    /// <summary>
    /// 单个 SQL 文件名。
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// SQL 原文。
    /// </summary>
    public string SqlText { get; set; } = string.Empty;

    /// <summary>
    /// Cron 表达式。
    /// </summary>
    public string Cron { get; set; } = string.Empty;

    /// <summary>
    /// 排序号。
    /// </summary>
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 是否启用。
    /// </summary>
    public int IsEnabled { get; set; } = 1;

    /// <summary>
    /// 备注。
    /// </summary>
    public string? Remark { get; set; }
}

/// <summary>
/// SQL 脚本导出。
/// </summary>
public sealed class TaktDataSyncScriptExportDto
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
    /// 脚本类型。
    /// </summary>
    public string ScriptType { get; set; } = string.Empty;

    /// <summary>
    /// 单个 SQL 文件名。
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// SQL 原文。
    /// </summary>
    public string SqlText { get; set; } = string.Empty;

    /// <summary>
    /// Cron 表达式。
    /// </summary>
    public string Cron { get; set; } = string.Empty;

    /// <summary>
    /// 排序号。
    /// </summary>
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 是否启用。
    /// </summary>
    public int IsEnabled { get; set; } = 1;

    /// <summary>
    /// 备注。
    /// </summary>
    public string? Remark { get; set; }
}
