// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Services.Interfaces.Auth
// 文件名称：ITaktDataSyncScriptService.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：SQL 脚本服务接口。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;
using Takt.Models.Dtos.Auth;

namespace Takt.Services.Interfaces.Auth;

/// <summary>
/// SQL 脚本服务。
/// </summary>
/// <remarks>
/// 对应 TaktDataSyncScriptDtos。
/// 单个 SQL 文件读取文件原文，SQL 语句读取表内原文。
/// </remarks>
public interface ITaktDataSyncScriptService
{
    /// <summary>
    /// 分页查询 SQL 脚本。
    /// </summary>
    /// <param name="query">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    Task<TaktPagedResult<TaktDataSyncScriptDto>> GetDataSyncScriptListAsync(TaktDataSyncScriptQueryDto? query);

    /// <summary>
    /// 读取一条 SQL 脚本。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    Task<TaktDataSyncScriptDto?> GetDataSyncScriptByIdAsync(long id);

    /// <summary>
    /// 读取全部启用脚本，按排序号排列。
    /// </summary>
    /// <returns>
    /// 启用脚本。
    /// </returns>
    Task<IReadOnlyList<TaktDataSyncScriptDto>> GetEnabledScriptsAsync();

    /// <summary>
    /// 新增 SQL 脚本。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    Task<TaktDataSyncScriptDto> CreateDataSyncScriptAsync(TaktDataSyncScriptCreateDto dto);

    /// <summary>
    /// 更新 SQL 脚本。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    Task<TaktDataSyncScriptDto> UpdateDataSyncScriptAsync(TaktDataSyncScriptUpdateDto dto);

    /// <summary>
    /// 删除 SQL 脚本。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    Task DeleteDataSyncScriptAsync(long id);

    /// <summary>
    /// 导出 Excel。
    /// </summary>
    /// <param name="query">
    /// 查询条件。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。
    /// </param>
    /// <param name="fileName">
    /// 文件名。
    /// </param>
    /// <returns>
    /// 文件名与文件内容。
    /// </returns>
    Task<(string fileName, byte[] fileContent)> ExportDataSyncScriptAsync(TaktDataSyncScriptQueryDto? query = null, string? sheetName = null, string? fileName = null);
}
