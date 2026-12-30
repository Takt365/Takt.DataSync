// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Sync.ViewModels
// 文件名称：TaktScheduleViewModel.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：定时任务启停、手工执行与执行日志。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using Takt.Models.Common;
using Takt.Models.Constants;
using Takt.Models.Dtos.Auth;
using Takt.Models.Helpers;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Sync.Controls;
using Takt.Sync.Localization;
using Takt.Sync.Scheduling;
using Takt.Sync.Services;

namespace Takt.Sync.ViewModels;

/// <summary>
/// 定时任务页视图模型。
/// </summary>
public partial class TaktScheduleViewModel : ObservableObject
{
    private readonly ITaktScriptRunService _runService;
    private readonly ITaktDataSyncRunLogService _runLogs;
    private readonly ITaktAppStatusService _status;
    private readonly TaktHangfireScheduler _scheduler;
    private readonly ITaktRbacService _rbac;
    private readonly ITaktDialogService _dialogs;
    private readonly List<string> _executionLogsAll = [];

    /// <summary>
    /// 执行日志分页。
    /// </summary>
    public TaktPagedSource<string> ExecutionLogs { get; } = new();

    /// <summary>
    /// 共享数据库连接。
    /// </summary>
    public TaktDbConnectionViewModel Connection { get; }

    /// <summary>
    /// 当前数据库摘要。
    /// </summary>
    public string EnvironmentDbText { get; }

    /// <summary>
    /// 查询关键字。
    /// </summary>
    [ObservableProperty]
    public partial string LogKeyword { get; set; } = string.Empty;

    /// <summary>
    /// 定时计划说明。
    /// </summary>
    [ObservableProperty]
    public partial string ScheduleTimeText { get; set; } = TaktLocalizer.T("ui.text.dailyscriptsseven.message");

    /// <summary>
    /// 定时状态。
    /// </summary>
    [ObservableProperty]
    public partial string ScheduleStateText { get; set; } = TaktLocalizer.T("ui.text.notstarted.message");

    /// <summary>
    /// 是否忙碌。
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanRunManual))]
    [NotifyPropertyChangedFor(nameof(CanToggleSchedule))]
    [NotifyPropertyChangedFor(nameof(ScheduleButtonText))]
    [NotifyPropertyChangedFor(nameof(ScheduleButtonToolTip))]
    public partial bool IsBusy { get; set; }

    /// <summary>
    /// 定时是否已启动。
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanRunManual))]
    [NotifyPropertyChangedFor(nameof(CanToggleSchedule))]
    [NotifyPropertyChangedFor(nameof(ScheduleButtonText))]
    [NotifyPropertyChangedFor(nameof(ScheduleButtonToolTip))]
    public partial bool IsScheduleOn { get; set; }

    /// <summary>
    /// 页面消息。
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MessageVisibility))]
    [NotifyPropertyChangedFor(nameof(MessageText))]
    public partial string Message { get; set; } = string.Empty;

    /// <summary>
    /// 消息可见性。
    /// </summary>
    public Visibility MessageVisibility => TaktStringHelper.IsNullOrWhiteSpace(Message) ? Visibility.Collapsed : Visibility.Visible;

    /// <summary>
    /// 当前语言下的状态说明。
    /// </summary>
    public string MessageText => TaktLocalizer.T(Message);

    /// <summary>
    /// 定时按钮文字。
    /// </summary>
    /// <remarks>
    /// 已开启时为停止，未开启时为定时。
    /// </remarks>
    public string ScheduleButtonText => TaktLocalizer.T(IsScheduleOn ? "ui.text.stop.label" : "ui.text.timing.message");

    /// <summary>
    /// 定时按钮提示。
    /// </summary>
    /// <remarks>
    /// 已开启时为停止，未开启时为启动定时任务。
    /// </remarks>
    public string ScheduleButtonToolTip => TaktLocalizer.T(IsScheduleOn ? "ui.text.stop.hint" : "ui.text.startascheduledtask.message");

    /// <summary>
    /// 可手工执行。
    /// </summary>
    public bool CanRunManual => !IsBusy && !IsScheduleOn && !_runService.IsRunning && _rbac.Has(TaktPermCodes.ActionScheduleRun);

    /// <summary>
    /// 可启停定时。
    /// </summary>
    public bool CanToggleSchedule => (IsScheduleOn || (!IsBusy && !_runService.IsRunning)) && _rbac.Has(TaktPermCodes.ActionScheduleToggle);

    /// <summary>
    /// 构造定时任务页。
    /// </summary>
    /// <param name="runService">
    /// 脚本执行服务。
    /// </param>
    /// <param name="runLogs">
    /// 执行日志服务。
    /// </param>
    /// <param name="status">
    /// 状态栏。
    /// </param>
    /// <param name="scheduler">
    /// Hangfire 调度器。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    /// <param name="dialogs">
    /// 对话框。
    /// </param>
    /// <param name="connection">
    /// 数据库连接。
    /// </param>
    public TaktScheduleViewModel(
        ITaktScriptRunService runService,
        ITaktDataSyncRunLogService runLogs,
        ITaktAppStatusService status,
        TaktHangfireScheduler scheduler,
        ITaktRbacService rbac,
        ITaktDialogService dialogs,
        TaktDbConnectionViewModel connection)
    {
        _runService = runService;
        _runLogs = runLogs;
        _status = status;
        _scheduler = scheduler;
        _rbac = rbac;
        _dialogs = dialogs;
        Connection = connection;
        EnvironmentDbText = connection.Server + " / " + connection.Database;
        TaktLocalizer.Changed += (_, _) =>
        {
            ScheduleTimeText = TaktLocalizer.T("ui.text.dailyscriptsseven.message");
            ScheduleStateText = TaktLocalizer.T(IsScheduleOn ? "ui.text.timerhasbeenstarted.message" : "ui.text.notstarted.message");
            OnPropertyChanged(nameof(ScheduleButtonText));
            OnPropertyChanged(nameof(ScheduleButtonToolTip));
            OnPropertyChanged(nameof(MessageText));
        };
    }

    /// <summary>
    /// 显示页面消息。
    /// </summary>
    /// <param name="message">
    /// 翻译键或原文。
    /// </param>
    public void ShowScheduleMessage(string message)
    {
        Message = message;
        _status.Set(message);
    }

    /// <summary>
    /// 追加一条执行日志到当前列表。
    /// </summary>
    /// <param name="row">
    /// 执行日志。
    /// </param>
    public void AppendRunLog(TaktDataSyncRunLogDto row)
    {
        var line = row.StartedAt.ToString("yyyy-MM-dd HH:mm:ss")
            + "  " + row.ScriptName
            + "  " + TaktLocalizer.T(row.OperStatusText)
            + "  " + row.AffectedRows
            + "  " + TaktLocalizer.T(row.Message);
        _executionLogsAll.Insert(0, line);
        ApplyLogFilter();
    }

    /// <summary>
    /// 启动定时。
    /// </summary>
    public void StartSchedule()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionScheduleToggle, out var deny))
        {
            ShowScheduleMessage(deny);
            return;
        }

        try
        {
            _scheduler.Start();
            IsScheduleOn = true;
            ScheduleStateText = TaktLocalizer.T("ui.text.timerhasbeenstarted.message");
            ShowScheduleMessage("ui.text.timerhasbeenstarted.message");
        }
        catch (Exception ex)
        {
            IsScheduleOn = false;
            ShowScheduleMessage(ex.Message);
        }
    }

    /// <summary>
    /// 停止定时。
    /// </summary>
    public void StopSchedule()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionScheduleToggle, out var deny))
        {
            ShowScheduleMessage(deny);
            return;
        }

        _scheduler.Stop();
        IsScheduleOn = false;
        ScheduleStateText = TaktLocalizer.T("ui.text.notstarted.message");
        ShowScheduleMessage("ui.text.timerhasstopped.message");
    }

    /// <summary>
    /// 手工执行全部启用脚本。
    /// </summary>
    public async Task RunManualAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionScheduleRun, out var deny))
        {
            ShowScheduleMessage(deny);
            return;
        }

        try
        {
            IsBusy = true;
            ShowScheduleMessage("ui.text.scriptrunning.status");
            var rows = await _runService.RunEnabledScriptsAsync("manual");
            foreach (var row in rows)
                AppendRunLog(row);
            if (rows.Count == 0)
            {
                ShowScheduleMessage("ui.text.noenabledscript.empty");
                return;
            }

            var failed = rows.Count(x => x.OperStatus != 1);
            ShowScheduleMessage(failed == 0 ? "ui.text.scriptexecuted.success" : "ui.text.scriptexecutefailed.error");
        }
        catch (Exception ex)
        {
            ShowScheduleMessage(ex.Message);
            await _dialogs.ShowErrorAsync("ui.text.scriptexecutefailed.error", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 查询执行日志。
    /// </summary>
    [RelayCommand]
    private async Task QueryLogsAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionScheduleQuery, out var deny))
        {
            ShowScheduleMessage(deny);
            return;
        }

        await ReloadLogsCoreAsync();
    }

    /// <summary>
    /// 重置执行日志查询。
    /// </summary>
    [RelayCommand]
    private async Task ResetLogsAsync()
    {
        LogKeyword = string.Empty;
        await ReloadLogsCoreAsync();
    }

    /// <summary>
    /// 刷新执行日志。
    /// </summary>
    [RelayCommand]
    private async Task ReloadLogsAsync()
        => await ReloadLogsCoreAsync();

    /// <summary>
    /// 读取最近执行日志。
    /// </summary>
    private async Task ReloadLogsCoreAsync()
    {
        var rows = (await _runLogs.GetDataSyncRunLogListAsync(new TaktDataSyncRunLogQueryDto
        {
            Keyword = LogKeyword,
            PageIndex = 1,
            PageSize = 200
        })).Items;
        _executionLogsAll.Clear();
        foreach (var row in rows)
        {
            _executionLogsAll.Add(
                row.StartedAt.ToString("yyyy-MM-dd HH:mm:ss")
                + "  " + row.ScriptName
                + "  " + TaktLocalizer.T(row.OperStatusText)
                + "  " + row.AffectedRows
                + "  " + TaktLocalizer.T(row.Message));
        }

        ApplyLogFilter();
    }

    /// <summary>
    /// 按关键字过滤当前日志。
    /// </summary>
    private void ApplyLogFilter()
    {
        var keyword = TaktKeyword.Normalize(LogKeyword);
        var rows = keyword.Length == 0
            ? _executionLogsAll
            : _executionLogsAll.Where(x => x.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
        ExecutionLogs.SetItems(rows);
    }
}
