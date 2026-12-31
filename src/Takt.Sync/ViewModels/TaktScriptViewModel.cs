// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Sync.ViewModels
// 文件名称：TaktScriptViewModel.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：SQL 脚本增删改、导入原文与手工执行选中脚本。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Takt.Models.Common;
using Takt.Models.Constants;
using Takt.Models.Dtos.Auth;
using Takt.Models.Helpers;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Sync.Controls;
using Takt.Sync.Scheduling;
using Takt.Sync.Services;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace Takt.Sync.ViewModels;

/// <summary>
/// SQL 脚本页视图模型。
/// </summary>
/// <remarks>
/// 单个 SQL 文件保存 FileName，并把原文写入运行目录 scripts。
/// SQL 语句保存 SqlText。导入 .sql 时登记为独立文件。
/// 新增与编辑都显示 SQL 原文，语句和文件都可以修改与新增。
/// </remarks>
public partial class TaktScriptViewModel : ObservableObject
{
    private readonly ITaktDataSyncScriptService _scripts;
    private readonly ITaktScriptRunService _runService;
    private readonly TaktHangfireScheduler _scheduler;
    private readonly ITaktRbacService _rbac;
    private readonly ITaktDialogService _dialogs;
    private readonly ITaktAppStatusService _status;
    private bool _loaded;

    /// <summary>
    /// 脚本分页。
    /// </summary>
    public TaktPagedSource<TaktDataSyncScriptDto> Rows { get; } = new();

    /// <summary>
    /// 查询关键字。
    /// </summary>
    [ObservableProperty]
    public partial string QueryKeyword { get; set; } = string.Empty;

    /// <summary>
    /// 当前选中脚本。
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditSelectedCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteSelectedCommand))]
    [NotifyCanExecuteChangedFor(nameof(RunSelectedCommand))]
    public partial TaktDataSyncScriptDto? SelectedRow { get; set; }

    /// <summary>
    /// 表格已选行数。
    /// </summary>
    /// <remarks>
    /// 编辑只在恰好 1 行时可用。删除在至少 1 行时可用。
    /// </remarks>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditSelectedCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteSelectedCommand))]
    public partial int SelectedCount { get; set; }

    /// <summary>
    /// 脚本表已选行。
    /// </summary>
    [ObservableProperty]
    public partial IReadOnlyList<object> SelectedRows { get; set; } = new List<object>();

    /// <summary>
    /// 状态说明。
    /// </summary>
    [ObservableProperty]
    public partial string StatusText { get; set; } = string.Empty;

    /// <summary>
    /// 构造脚本页。
    /// </summary>
    /// <param name="scripts">
    /// 脚本服务。
    /// </param>
    /// <param name="runService">
    /// 执行服务。
    /// </param>
    /// <param name="scheduler">
    /// 调度器。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    /// <param name="dialogs">
    /// 对话框。
    /// </param>
    /// <param name="status">
    /// 状态栏。
    /// </param>
    public TaktScriptViewModel(
        ITaktDataSyncScriptService scripts,
        ITaktScriptRunService runService,
        TaktHangfireScheduler scheduler,
        ITaktRbacService rbac,
        ITaktDialogService dialogs,
        ITaktAppStatusService status)
    {
        _scripts = scripts;
        _runService = runService;
        _scheduler = scheduler;
        _rbac = rbac;
        _dialogs = dialogs;
        _status = status;
    }

    /// <summary>
    /// 首次进入时刷新。
    /// </summary>
    public async Task EnsureLoadedAsync()
    {
        if (_loaded)
            return;
        await ReloadCoreAsync();
    }

    /// <summary>
    /// 查询脚本。
    /// </summary>
    [RelayCommand]
    private async Task QueryAsync()
        => await ReloadCoreAsync();

    /// <summary>
    /// 重置查询。
    /// </summary>
    [RelayCommand]
    private async Task ResetQueryAsync()
    {
        QueryKeyword = string.Empty;
        await ReloadCoreAsync();
    }

    /// <summary>
    /// 刷新脚本。
    /// </summary>
    [RelayCommand]
    private async Task ReloadAsync()
        => await ReloadCoreAsync();

    /// <summary>
    /// 新增脚本。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanCreate))]
    private async Task NewAsync()
        => await PromptSaveAsync(null, string.Empty, TaktScriptTypes.Text, string.Empty, string.Empty);

    /// <summary>
    /// 编辑当前选中脚本。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanEdit))]
    private async Task EditSelectedAsync()
    {
        if (!CanEdit() || SelectedRow is null)
        {
            StatusText = "ui.text.pleaseselectsavedscript.message";
            return;
        }

        await EditAsync(SelectedRow);
    }

    /// <summary>
    /// 编辑指定脚本。
    /// </summary>
    /// <param name="row">
    /// 脚本行。
    /// </param>
    public async Task EditAsync(TaktDataSyncScriptDto row)
    {
        try
        {
            var full = await _scripts.GetDataSyncScriptByIdAsync(row.Id)
                ?? throw new InvalidOperationException("ui.text.recorddoesnotexist.message");
            await PromptSaveAsync(full, full.ScriptName, full.ScriptType, full.FileName, full.SqlText);
        }
        catch (Exception ex)
        {
            StatusText = ex.Message;
            await _dialogs.ShowErrorAsync("ui.text.savefailed.error", ex.Message);
        }
    }

    /// <summary>
    /// 删除当前选中脚本。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanDelete))]
    private async Task DeleteSelectedAsync()
    {
        var rows = TaktSelectedRows.OfType<TaktDataSyncScriptDto>(SelectedRows);
        if (rows.Count == 0 && SelectedRow is not null)
            rows.Add(SelectedRow);
        if (!CanDelete() || rows.Count == 0)
        {
            StatusText = "ui.text.pleaseselectsavedscript.message";
            return;
        }

        await DeleteScriptsAsync(rows);
    }

    /// <summary>
    /// 删除指定脚本。
    /// </summary>
    /// <param name="row">
    /// 脚本行。
    /// </param>
    public async Task DeleteAsync(TaktDataSyncScriptDto row)
        => await DeleteScriptsAsync([row]);

    /// <summary>
    /// 导入独立 .sql 文件，并打开新增弹窗。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanImport))]
    private async Task ImportSqlAsync()
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionScriptImport))
            return;

        var picker = new FileOpenPicker();
        picker.FileTypeFilter.Add(".sql");
        picker.FileTypeFilter.Add(".txt");
        InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);
        var file = await picker.PickSingleFileAsync();
        if (file is null)
            return;

        var fileName = TaktScriptFiles.Accept(file.Path);
        var text = TaktScriptFiles.ReadFile(fileName);
        await PromptSaveAsync(null, file.DisplayName, TaktScriptTypes.File, fileName, text);
    }

    /// <summary>
    /// 手工执行当前选中脚本。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanRun))]
    private async Task RunSelectedAsync()
    {
        if (SelectedRow is null)
        {
            StatusText = "ui.text.pleaseselectsavedscript.message";
            _status.Set(StatusText);
            await _dialogs.ShowErrorAsync("ui.text.scriptexecutefailed.error", StatusText);
            return;
        }

        if (!await TryDemandAsync(TaktPermCodes.ActionScheduleRun))
            return;

        try
        {
            var result = await _runService.RunScriptAsync(SelectedRow.Id, "manual");
            StatusText = result.OperStatus == 1 ? "ui.text.scriptexecuted.success" : result.Message;
            _status.Set(StatusText);
            if (result.OperStatus != 1)
                await _dialogs.ShowErrorAsync("ui.text.scriptexecutefailed.error", result.Message);
        }
        catch (Exception ex)
        {
            StatusText = ex.Message;
            _status.Set(StatusText);
            await _dialogs.ShowErrorAsync("ui.text.scriptexecutefailed.error", ex.Message);
        }
    }

    /// <summary>
    /// 是否可新增。
    /// </summary>
    /// <returns>
    /// 具备新增权限时为 true。
    /// </returns>
    private bool CanCreate() => _rbac.Has(TaktPermCodes.ActionScriptCreate);

    /// <summary>
    /// 是否可编辑。
    /// </summary>
    /// <returns>
    /// 已选中且具备更新权限时为 true。
    /// </returns>
    private bool CanEdit() => SelectedRow is not null && SelectedCount == 1 && _rbac.Has(TaktPermCodes.ActionScriptUpdate);

    /// <summary>
    /// 是否可删除。
    /// </summary>
    /// <returns>
    /// 已选中且具备删除权限时为 true。
    /// </returns>
    private bool CanDelete() => SelectedCount >= 1 && _rbac.Has(TaktPermCodes.ActionScriptDelete);

    /// <summary>
    /// 是否可导入。
    /// </summary>
    /// <returns>
    /// 具备导入权限时为 true。
    /// </returns>
    private bool CanImport() => _rbac.Has(TaktPermCodes.ActionScriptImport);

    /// <summary>
    /// 是否可执行。
    /// </summary>
    /// <returns>
    /// 已选中且具备执行权限时为 true。
    /// </returns>
    private bool CanRun() => SelectedRow is not null && _rbac.Has(TaktPermCodes.ActionScheduleRun);

    /// <summary>
    /// 打开新增或编辑弹窗并保存。
    /// </summary>
    /// <param name="row">
    /// 已有脚本；新增时为 null。
    /// </param>
    /// <param name="scriptName">
    /// 脚本名称初始值。
    /// </param>
    /// <param name="scriptType">
    /// 脚本类型初始值。
    /// </param>
    /// <param name="fileName">
    /// SQL 文件名初始值。
    /// </param>
    /// <param name="sqlText">
    /// SQL 原文初始值。
    /// </param>
    private async Task PromptSaveAsync(TaktDataSyncScriptDto? row, string scriptName, string scriptType, string fileName, string sqlText)
    {
        var isNew = row is null;
        if (!await TryDemandAsync(isNew ? TaktPermCodes.ActionScriptCreate : TaktPermCodes.ActionScriptUpdate))
            return;

        var values = await _dialogs.PromptFieldsAsync(
            isNew ? "ui.text.newscript.label" : "ui.text.editscript.label",
            [
                new TaktDialogField("ui.text.scriptname.label", scriptName, false, true),
                new TaktDialogField("ui.text.scripttype.label", TaktScriptTypes.Normalize(scriptType), false, true, dict: TaktQueryDicts.ScriptTypeDict),
                new TaktDialogField("ui.text.sqlfilename.label", fileName),
                new TaktDialogField("ui.text.sequencenumber.label", (row?.SortOrder ?? 0).ToString()),
                new TaktDialogField("ui.text.enabled.label", (row?.IsEnabled ?? 1).ToString(), false, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.remark.label", row?.Remark ?? string.Empty),
                new TaktDialogField("ui.text.sqltext.label", sqlText, false, true, isMultiline: true),
                new TaktDialogField("ui.text.cron.label", row?.Cron ?? string.Empty),
                new TaktDialogField("ui.text.extfield.label", row?.ExtField ?? string.Empty)
            ]);
        if (values is null)
            return;

        await SaveAsync(row, values);
    }

    /// <summary>
    /// 保存新增或编辑。
    /// </summary>
    /// <param name="row">
    /// 已有脚本；新增时为 null。
    /// </param>
    /// <param name="values">
    /// 弹窗录入值。
    /// </param>
    private async Task SaveAsync(TaktDataSyncScriptDto? row, IReadOnlyList<string> values)
    {
        try
        {
            var scriptType = TaktScriptTypes.Normalize(values[1]);
            if (!TryParseSortOrder(values[3], out var sortOrder))
                throw new InvalidOperationException("ui.text.sortorder.invalid");

            if (row is null)
            {
                await _scripts.CreateDataSyncScriptAsync(new TaktDataSyncScriptCreateDto
                {
                    ScriptName = values[0].Trim(),
                    ScriptType = scriptType,
                    FileName = values[2].Trim(),
                    Cron = values[7].Trim(),
                    ExtField = values[8],
                    SortOrder = sortOrder,
                    IsEnabled = ParseFlag(values[4]),
                    Remark = values[5].Trim(),
                    SqlText = values[6]
                });
            }
            else
            {
                await _scripts.UpdateDataSyncScriptAsync(new TaktDataSyncScriptUpdateDto
                {
                    Id = row.Id,
                    ScriptName = values[0].Trim(),
                    ScriptType = scriptType,
                    FileName = values[2].Trim(),
                    Cron = values[7].Trim(),
                    ExtField = values[8],
                    SortOrder = sortOrder,
                    IsEnabled = ParseFlag(values[4]),
                    Remark = values[5].Trim(),
                    SqlText = values[6]
                });
            }

            _scheduler.RefreshJobs();
            await ReloadCoreAsync();
            StatusText = "ui.text.scriptsaved.success";
            _status.Set(StatusText);
        }
        catch (Exception ex)
        {
            StatusText = ex.Message;
            await _dialogs.ShowErrorAsync("ui.text.savefailed.error", ex.Message);
        }
    }

    /// <summary>
    /// 删除已选脚本并弹出确认窗。
    /// </summary>
    /// <param name="rows">
    /// 已选脚本。
    /// </param>
    private async Task DeleteScriptsAsync(IReadOnlyList<TaktDataSyncScriptDto> rows)
    {
        if (rows.Count == 0)
            return;
        if (!await TryDemandAsync(TaktPermCodes.ActionScriptDelete))
            return;

        var confirm = rows.Count == 1
            ? "ui.text.confirmdeletionscript.confirm" + rows[0].ScriptName + " ？"
            : "ui.text.confirmdeleteselected.confirm" + rows.Count + "ui.text.scriptrecordsirreversible.fragment";
        if (!await _dialogs.ConfirmAsync("ui.text.deletescript.label", confirm))
            return;

        try
        {
            foreach (var row in rows)
                await _scripts.DeleteDataSyncScriptAsync(row.Id);
            _scheduler.RefreshJobs();
            await ReloadCoreAsync();
            StatusText = rows.Count == 1
                ? "ui.text.scriptdeleted.success"
                : "ui.text.deletedrecords.message" + rows.Count + "ui.text.scriptrecords.fragment";
            _status.Set(StatusText);
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("ui.text.deletefailed.error", ex.Message);
        }
    }

    /// <summary>
    /// 读取脚本列表。
    /// </summary>
    private async Task ReloadCoreAsync()
    {
        var rows = (await _scripts.GetDataSyncScriptListAsync(new TaktDataSyncScriptQueryDto
        {
            Keyword = QueryKeyword,
            PageIndex = 1,
            PageSize = 200
        })).Items;
        Rows.SetItems(rows);
        _loaded = true;
    }

    /// <summary>
    /// 校验操作权限。
    /// </summary>
    /// <param name="permCode">
    /// 权限编码。
    /// </param>
    /// <returns>
    /// 具备权限时为 true。
    /// </returns>
    private async Task<bool> TryDemandAsync(string permCode)
    {
        if (_rbac.TryDemand(permCode, out var deny))
            return true;
        await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", deny);
        return false;
    }

    /// <summary>
    /// 解析是否启用。
    /// </summary>
    /// <param name="value">
    /// 开关值。
    /// </param>
    /// <returns>
    /// 1=启用，0=停用。
    /// </returns>
    private static int ParseFlag(string value)
    {
        var text = (value ?? string.Empty).Trim();
        if (text is "1" or "是" || text.Equals("true", StringComparison.OrdinalIgnoreCase) || text.Equals("y", StringComparison.OrdinalIgnoreCase))
            return 1;
        if (text is "0" or "否" || text.Equals("false", StringComparison.OrdinalIgnoreCase) || text.Equals("n", StringComparison.OrdinalIgnoreCase))
            return 0;
        throw new InvalidOperationException("ui.text.enabledflag.invalid");
    }

    /// <summary>
    /// 解析排序号。
    /// </summary>
    /// <param name="value">
    /// 排序号文本。
    /// </param>
    /// <param name="sortOrder">
    /// 解析结果。
    /// </param>
    /// <returns>
    /// 解析成功时为 true。
    /// </returns>
    private static bool TryParseSortOrder(string value, out int sortOrder)
        => int.TryParse((value ?? string.Empty).Trim(), out sortOrder);
}
