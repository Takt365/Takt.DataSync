// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktDataSyncScriptLogService.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：脚本日志服务实现。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Mapster;
using SqlSugar;
using System.Linq.Expressions;
using Takt.Models.Common;
using Takt.Models.Constants;
using Takt.Models.Dtos.Auth;
using Takt.Models.Entities.Auth;
using Takt.Models.Helpers;
using Takt.Models.Repositories;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Validators;

namespace Takt.Services.Implementations.Auth;

/// <summary>
/// 脚本日志服务实现。
/// </summary>
public sealed class TaktDataSyncScriptLogService : ITaktDataSyncScriptLogService
{
    private readonly ITaktRepository<TaktDataSyncScriptLog> _repository;

    /// <summary>
    /// 构造脚本日志服务。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    public TaktDataSyncScriptLogService(ITaktRepository<TaktDataSyncScriptLog> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 分页查询脚本日志。
    /// </summary>
    /// <param name="query">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public async Task<TaktPagedResult<TaktDataSyncScriptLogDto>> GetDataSyncScriptLogListAsync(TaktDataSyncScriptLogQueryDto? query)
    {
        query ??= new TaktDataSyncScriptLogQueryDto();
        var predicate = QueryExpression(query);
        var (data, total) = await _repository.GetPagedAsync(query.PageIndex, query.PageSize, predicate).ConfigureAwait(false);
        var items = data.Adapt<List<TaktDataSyncScriptLogDto>>();
        foreach (var item in items)
            item.OperStatusText = TaktResultDict.DisplayName(item.OperStatus == 1);

        var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        var pageSize = query.PageSize;
        return new TaktPagedResult<TaktDataSyncScriptLogDto>
        {
            Items = items,
            PageIndex = pageSize <= 0 ? 1 : pageIndex,
            PageSize = pageSize <= 0 ? data.Count : pageSize,
            TotalCount = total
        };
    }

    /// <summary>
    /// 写入一条脚本日志。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 写入后的行。
    /// </returns>
    public async Task<TaktDataSyncScriptLogDto> CreateDataSyncScriptLogAsync(TaktDataSyncScriptLogCreateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = dto.Adapt<TaktDataSyncScriptLog>();
        entity = await _repository.CreateAsync(entity).ConfigureAwait(false);
        var result = entity.Adapt<TaktDataSyncScriptLogDto>();
        result.OperStatusText = TaktResultDict.DisplayName(result.OperStatus == 1);
        return result;
    }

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
    public async Task<(string fileName, byte[] fileContent)> ExportDataSyncScriptLogAsync(TaktDataSyncScriptLogQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _repository.GetListForExportAsync(predicate).ConfigureAwait(false);
        var export = list.Adapt<List<TaktDataSyncScriptLogExportDto>>();
        foreach (var item in export)
            item.OperStatusText = TaktResultDict.DisplayName(list.First(x => x.Id == item.Id).OperStatus == 1);
        return TaktExcelHelper.BuildExport(export, sheetName, fileName);
    }

    /// <summary>
    /// 组装查询表达式。
    /// </summary>
    /// <param name="queryDto">
    /// 查询条件。空值不过滤。
    /// </param>
    /// <returns>
    /// 实体查询表达式。
    /// </returns>
    private static Expression<Func<TaktDataSyncScriptLog, bool>> QueryExpression(TaktDataSyncScriptLogQueryDto? queryDto)
    {
        queryDto ??= new TaktDataSyncScriptLogQueryDto();
        var exp = Expressionable.Create<TaktDataSyncScriptLog>();
        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.ScriptName != null && x.ScriptName.Contains(keyword)) ||
                (x.SqlText != null && x.SqlText.Contains(keyword)) ||
                (x.TriggerKind != null && x.TriggerKind.Contains(keyword)) ||
                (x.Message != null && x.Message.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.ScriptName))
            exp = exp.And(x => x.ScriptName != null && x.ScriptName.Contains(queryDto.ScriptName.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.TriggerKind))
            exp = exp.And(x => x.TriggerKind == queryDto.TriggerKind.Trim());

        if (queryDto.OperStatus is not null)
            exp = exp.And(x => x.OperStatus == queryDto.OperStatus.Value);

        if (queryDto.CreatedAtStart is not null)
            exp = exp.And(x => x.CreatedAt >= queryDto.CreatedAtStart.Value);

        if (queryDto.CreatedAtEnd is not null)
        {
            var createdAtEnd = queryDto.CreatedAtEnd.Value;
            if (createdAtEnd.TimeOfDay == TimeSpan.Zero)
            {
                var createdAtNext = createdAtEnd.Date.AddDays(1);
                exp = exp.And(x => x.CreatedAt < createdAtNext);
            }
            else
            {
                exp = exp.And(x => x.CreatedAt <= createdAtEnd);
            }
        }

        return exp.ToExpression();
    }
}
