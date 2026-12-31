// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktDataSyncScriptService.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：SQL 脚本服务实现。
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
/// SQL 脚本服务实现。
/// </summary>
/// <remarks>
/// 单个 SQL 文件按 FileName 读写运行目录 scripts 原文。
/// SQL 语句按 SqlText 原文写入，不做改写。
/// </remarks>
public sealed class TaktDataSyncScriptService : ITaktDataSyncScriptService
{
    private readonly ITaktRepository<TaktDataSyncScript> _repository;

    /// <summary>
    /// 构造 SQL 脚本服务。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    public TaktDataSyncScriptService(ITaktRepository<TaktDataSyncScript> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 分页查询 SQL 脚本。
    /// </summary>
    /// <param name="query">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public async Task<TaktPagedResult<TaktDataSyncScriptDto>> GetDataSyncScriptListAsync(TaktDataSyncScriptQueryDto? query)
    {
        query ??= new TaktDataSyncScriptQueryDto();
        var predicate = QueryExpression(query);
        var (data, total) = await _repository.GetPagedAsync(query.PageIndex, query.PageSize, predicate).ConfigureAwait(false);
        var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        var pageSize = query.PageSize;
        return new TaktPagedResult<TaktDataSyncScriptDto>
        {
            Items = data.Select(entity => ToDto(entity, false)).ToList(),
            PageIndex = pageSize <= 0 ? 1 : pageIndex,
            PageSize = pageSize <= 0 ? data.Count : pageSize,
            TotalCount = total
        };
    }

    /// <summary>
    /// 读取一条 SQL 脚本。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    public async Task<TaktDataSyncScriptDto?> GetDataSyncScriptByIdAsync(long id)
    {
        var entity = await _repository.GetByIdAsync(id).ConfigureAwait(false);
        return entity is null ? null : ToDto(entity, true);
    }

    /// <summary>
    /// 读取全部启用脚本，按排序号排列。
    /// </summary>
    /// <returns>
    /// 启用脚本。
    /// </returns>
    public async Task<IReadOnlyList<TaktDataSyncScriptDto>> GetEnabledScriptsAsync()
    {
        var rows = await _repository.GetListAsync(x => x.IsEnabled == 1, x => x.SortOrder, false).ConfigureAwait(false);
        return rows.Select(entity => ToDto(entity, true)).OrderBy(x => x.SortOrder).ThenBy(x => x.Id).ToList();
    }

    /// <summary>
    /// 新增 SQL 脚本。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    public async Task<TaktDataSyncScriptDto> CreateDataSyncScriptAsync(TaktDataSyncScriptCreateDto dto)
    {
        PrepareWrite(dto);
        TaktDtoValidator.EnsureValid(dto);
        await EnsureFileNameUniqueAsync(dto, null).ConfigureAwait(false);
        PersistFileContent(dto);
        var entity = dto.Adapt<TaktDataSyncScript>();
        entity = await _repository.CreateAsync(entity).ConfigureAwait(false);
        return ToDto(entity, true);
    }

    /// <summary>
    /// 更新 SQL 脚本。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    public async Task<TaktDataSyncScriptDto> UpdateDataSyncScriptAsync(TaktDataSyncScriptUpdateDto dto)
    {
        PrepareWrite(dto);
        TaktDtoValidator.EnsureValid(dto);
        var entity = await _repository.GetByIdAsync(dto.Id).ConfigureAwait(false)
            ?? throw new InvalidOperationException("ui.text.recorddoesnotexist.message");
        await EnsureFileNameUniqueAsync(dto, dto.Id).ConfigureAwait(false);
        var oldScriptType = entity.ScriptType;
        var oldFileName = entity.FileName;
        PersistFileContent(dto);
        var keptExtField = entity.ExtField;
        var keptRemark = entity.Remark;
        dto.Adapt(entity);
        entity.ExtField ??= keptExtField;
        entity.Remark ??= keptRemark;
        await _repository.UpdateAsync(entity).ConfigureAwait(false);
        await RemoveUnusedFileAsync(oldScriptType, oldFileName, dto).ConfigureAwait(false);
        return ToDto(entity, true);
    }

    /// <summary>
    /// 删除 SQL 脚本。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    public async Task DeleteDataSyncScriptAsync(long id)
    {
        await _repository.DeleteAsync(id).ConfigureAwait(false);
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
    public async Task<(string fileName, byte[] fileContent)> ExportDataSyncScriptAsync(TaktDataSyncScriptQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _repository.GetListForExportAsync(predicate).ConfigureAwait(false);
        return TaktExcelHelper.BuildExport(list.Select(entity => ToExportDto(entity)).ToList(), sheetName, fileName);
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
    private static Expression<Func<TaktDataSyncScript, bool>> QueryExpression(TaktDataSyncScriptQueryDto? queryDto)
    {
        queryDto ??= new TaktDataSyncScriptQueryDto();
        var exp = Expressionable.Create<TaktDataSyncScript>();
        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.ScriptName != null && x.ScriptName.Contains(keyword)) ||
                (x.FileName != null && x.FileName.Contains(keyword)) ||
                (x.SqlText != null && x.SqlText.Contains(keyword)) ||
                (x.Cron != null && x.Cron.Contains(keyword)) ||
                (x.Remark != null && x.Remark.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.ScriptName))
            exp = exp.And(x => x.ScriptName != null && x.ScriptName.Contains(queryDto.ScriptName.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.ScriptType))
        {
            var scriptType = TaktScriptTypes.Normalize(queryDto.ScriptType);
            exp = exp.And(x => x.ScriptType == scriptType);
        }

        if (queryDto.IsEnabled is not null)
            exp = exp.And(x => x.IsEnabled == queryDto.IsEnabled.Value);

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

    /// <summary>
    /// 写入前按脚本类型整理字段。
    /// </summary>
    /// <param name="dto">
    /// 新增或更新传输对象。
    /// </param>
    private static void PrepareWrite(TaktDataSyncScriptCreateDto dto)
    {
        dto.ScriptType = TaktScriptTypes.Normalize(dto.ScriptType);
        if (TaktScriptTypes.IsFile(dto.ScriptType))
        {
            dto.FileName = TaktScriptFiles.NormalizeFileName(dto.FileName);
            dto.SqlText ??= string.Empty;
            return;
        }

        dto.FileName = string.Empty;
        dto.SqlText ??= string.Empty;
    }

    /// <summary>
    /// 单个 SQL 文件把原文写入运行目录 scripts，表内 SqlText 置空。
    /// </summary>
    /// <param name="dto">
    /// 新增或更新传输对象。
    /// </param>
    private static void PersistFileContent(TaktDataSyncScriptCreateDto dto)
    {
        if (!TaktScriptTypes.IsFile(dto.ScriptType))
            return;

        TaktScriptFiles.WriteFile(dto.FileName, dto.SqlText);
        dto.SqlText = string.Empty;
    }

    /// <summary>
    /// 校验单个 SQL 文件名未被其他脚本占用。
    /// </summary>
    /// <param name="dto">
    /// 新增或更新传输对象。
    /// </param>
    /// <param name="excludeId">
    /// 更新时排除当前行；新增时为 null。
    /// </param>
    private async Task EnsureFileNameUniqueAsync(TaktDataSyncScriptCreateDto dto, long? excludeId)
    {
        if (!TaktScriptTypes.IsFile(dto.ScriptType))
            return;

        var fileName = dto.FileName;
        var rows = await _repository.GetListAsync(x => x.FileName == fileName).ConfigureAwait(false);
        if (rows.Any(row => TaktScriptTypes.IsFile(row.ScriptType)
            && (excludeId is null || row.Id != excludeId.Value)))
            throw new InvalidOperationException("ui.text.sqlfilenamealreadyexists.message" + fileName);
    }

    /// <summary>
    /// 文件名变更或改成 SQL 语句后，删除不再被占用的旧文件。
    /// </summary>
    /// <param name="oldScriptType">
    /// 更新前的脚本类型。
    /// </param>
    /// <param name="oldFileName">
    /// 更新前的文件名。
    /// </param>
    /// <param name="dto">
    /// 更新后的传输对象。
    /// </param>
    private async Task RemoveUnusedFileAsync(string? oldScriptType, string? oldFileName, TaktDataSyncScriptCreateDto dto)
    {
        if (!TaktScriptTypes.IsFile(oldScriptType) || TaktStringHelper.IsNullOrWhiteSpace(oldFileName))
            return;
        if (TaktScriptTypes.IsFile(dto.ScriptType)
            && string.Equals(oldFileName, dto.FileName, StringComparison.OrdinalIgnoreCase))
            return;

        var rows = await _repository.GetListAsync(x => x.FileName == oldFileName).ConfigureAwait(false);
        if (rows.Any(row => TaktScriptTypes.IsFile(row.ScriptType)))
            return;

        var path = TaktScriptFiles.ResolvePath(oldFileName);
        var folder = Path.GetFullPath(TaktScriptFiles.FolderPath)
            .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            + Path.DirectorySeparatorChar;
        if (!path.StartsWith(folder, StringComparison.OrdinalIgnoreCase) || !File.Exists(path))
            return;

        File.Delete(path);
    }

    /// <summary>
    /// 实体转列表行，并填入原文。
    /// </summary>
    /// <param name="entity">
    /// 脚本实体。
    /// </param>
    /// <param name="throwOnMissingFile">
    /// 单个 SQL 文件缺失时是否抛出异常。列表查询为 false。
    /// </param>
    /// <returns>
    /// 带原文的传输对象。
    /// </returns>
    private static TaktDataSyncScriptDto ToDto(TaktDataSyncScript entity, bool throwOnMissingFile)
    {
        var dto = entity.Adapt<TaktDataSyncScriptDto>();
        dto.ScriptType = TaktScriptTypes.Normalize(entity.ScriptType);
        dto.FileName = entity.FileName ?? string.Empty;
        dto.ScriptTypeName = TaktScriptTypes.DisplayName(dto.ScriptType);
        try
        {
            dto.SqlText = TaktScriptFiles.ReadOriginal(dto.ScriptType, dto.FileName, entity.SqlText);
        }
        catch (Exception ex) when (!throwOnMissingFile)
        {
            dto.SqlText = ex.Message;
        }

        return dto;
    }

    /// <summary>
    /// 实体转导出对象，并填入原文。
    /// </summary>
    /// <param name="entity">
    /// 脚本实体。
    /// </param>
    /// <returns>
    /// 带原文的导出对象。
    /// </returns>
    private static TaktDataSyncScriptExportDto ToExportDto(TaktDataSyncScript entity)
    {
        var dto = ToDto(entity, false);
        return new TaktDataSyncScriptExportDto
        {
            Id = dto.Id,
            ScriptName = dto.ScriptName,
            ScriptType = dto.ScriptTypeName,
            FileName = dto.FileName,
            SqlText = dto.SqlText,
            Cron = dto.Cron,
            SortOrder = dto.SortOrder,
            IsEnabled = dto.IsEnabled,
            Remark = dto.Remark
        };
    }
}
