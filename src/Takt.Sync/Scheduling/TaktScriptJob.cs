// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Sync.Scheduling
// 文件名称：TaktScriptJob.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：Hangfire 定时入口，每天 7:00 依次执行当前全部启用脚本。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Newtonsoft.Json;
using Serilog;
using Takt.Models.Options;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Sync.Services;
using Takt.Sync.ViewModels;

namespace Takt.Sync.Scheduling;

/// <summary>
/// Hangfire 定时入口。
/// </summary>
/// <remarks>
/// 到点读取当前启用脚本，按排序号依次执行原文 SQL。
/// </remarks>
public sealed class TaktScriptJob
{
    private static readonly JsonSerializerSettings JsonOptions = new()
    {
        StringEscapeHandling = StringEscapeHandling.Default
    };

    private readonly ITaktScriptRunService _runService;
    private readonly TaktScheduleViewModel _page;
    private readonly ITaktDataSyncOperLogService _operLogService;
    private readonly TaktUiDispatch _ui;
    private readonly TaktRuntimeSettings _runtime;

    /// <summary>
    /// 构造定时作业。
    /// </summary>
    /// <param name="runService">
    /// 脚本执行服务。
    /// </param>
    /// <param name="page">
    /// 定时任务页。
    /// </param>
    /// <param name="operLogService">
    /// 操作日志。
    /// </param>
    /// <param name="ui">
    /// 界面调度。
    /// </param>
    /// <param name="runtime">
    /// 运行时设置。
    /// </param>
    public TaktScriptJob(
        ITaktScriptRunService runService,
        TaktScheduleViewModel page,
        ITaktDataSyncOperLogService operLogService,
        TaktUiDispatch ui,
        TaktRuntimeSettings runtime)
    {
        _runService = runService;
        _page = page;
        _operLogService = operLogService;
        _ui = ui;
        _runtime = runtime;
    }

    /// <summary>
    /// 定时依次执行当前全部启用脚本。
    /// </summary>
    public void RunAll()
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            _ui.Post(() => _page.ShowScheduleMessage("ui.text.scriptrunning.status"));
            var results = _runService.RunEnabledScriptsAsync("schedule").GetAwaiter().GetResult();
            watch.Stop();
            var failed = results.Count(x => x.OperStatus != 1);
            var success = results.Count > 0 && failed == 0;
            var message = results.Count == 0
                ? "ui.text.noenabledscript.empty"
                : failed == 0
                    ? "ui.text.scriptexecuted.success"
                    : "ui.text.scriptexecutefailed.error";
            _operLogService.Write(
                "schedule",
                nameof(TaktScriptJob),
                JsonConvert.SerializeObject(new { trigger = "schedule", count = results.Count }, JsonOptions),
                JsonConvert.SerializeObject(results, JsonOptions),
                success || results.Count == 0 ? string.Empty : message,
                success || results.Count == 0,
                (int)watch.ElapsedMilliseconds,
                true,
                _runtime.InitDb);
            _ui.Post(() =>
            {
                foreach (var result in results)
                    _page.AppendScriptLog(result);
                _page.ShowScheduleMessage(message);
            });
        }
        catch (Exception ex)
        {
            watch.Stop();
            Log.Error(ex, "定时脚本执行失败");
            _operLogService.Write(
                "schedule",
                nameof(TaktScriptJob),
                JsonConvert.SerializeObject(new { trigger = "schedule" }, JsonOptions),
                string.Empty,
                ex.ToString(),
                false,
                (int)watch.ElapsedMilliseconds,
                true,
                _runtime.InitDb,
                ex);
            _ui.Post(() => _page.ShowScheduleMessage(ex.Message));
        }
    }
}
