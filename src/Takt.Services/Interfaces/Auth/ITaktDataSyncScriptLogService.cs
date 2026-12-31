// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Services.Interfaces.Auth
// 文件名称：ITaktDataSyncScriptLogService.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：脚本日志服务接口。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;
using Takt.Models.Dtos.Auth;

namespace Takt.Services.Interfaces.Auth;

/// <summary>
/// 脚本日志服务。
/// </summary>
/// <remarks>
/// 对应 TaktDataSyncScriptLogDtos。
/// </remarks>
public interface ITaktDataSyncScriptLogService
{
    /// <summary>
    /// 分页查询脚本日志。
    /// </summary>
    /// <param name="query">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    Task<TaktPagedResult<TaktDataSyncScriptLogDto>> GetDataSyncScriptLogListAsync(TaktDataSyncScriptLogQueryDto? query);

    /// <summary>
    /// 写入一条脚本日志。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 写入后的行。
    /// </returns>
    Task<TaktDataSyncScriptLogDto> CreateDataSyncScriptLogAsync(TaktDataSyncScriptLogCreateDto dto);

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
    Task<(string fileName, byte[] fileContent)> ExportDataSyncScriptLogAsync(TaktDataSyncScriptLogQueryDto? query = null, string? sheetName = null, string? fileName = null);
}
