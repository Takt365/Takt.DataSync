// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Sync.Scheduling
// 文件名称：TaktHangfireScheduler.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：进程内 Hangfire。每天 7:00 登记一条任务，依次执行当前全部启用脚本。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Hangfire;
using Hangfire.InMemory;
using Serilog;
using Takt.Sync.Services;

namespace Takt.Sync.Scheduling;

/// <summary>
/// 进程内 Hangfire。
/// </summary>
/// <remarks>
/// 使用内存存储，不在业务库建 Hangfire 表。
/// 只登记一条 RecurringJob：每天 7:00 按排序号依次执行当前全部启用脚本。
/// WorkerCount=1，脚本串行执行。
/// </remarks>
public sealed class TaktHangfireScheduler : IDisposable
{
    /// <summary>
    /// 每日脚本任务标识。
    /// </summary>
    public const string DailyJobId = "takt-DataSync-daily-scripts";

    /// <summary>
    /// 每天 7:00 的 Cron。
    /// </summary>
    /// <remarks>
    /// Hangfire 五段式：分 时 日 月 周。
    /// </remarks>
    public const string DailyCron = "0 7 * * *";

    private readonly IServiceProvider _services;
    private readonly ITaktAppStatusService _status;
    private BackgroundJobServer? _server;
    private bool _configured;
    private bool _started;

    /// <summary>
    /// 构造调度器。
    /// </summary>
    /// <param name="services">
    /// 服务提供器。
    /// </param>
    /// <param name="status">
    /// 状态栏。
    /// </param>
    public TaktHangfireScheduler(
        IServiceProvider services,
        ITaktAppStatusService status)
    {
        _services = services;
        _status = status;
    }

    /// <summary>
    /// 是否已启动。
    /// </summary>
    public bool IsStarted => _started;

    /// <summary>
    /// 启动调度并登记每天 7:00 的脚本任务。
    /// </summary>
    public void Start()
    {
        if (_started)
            return;

        try
        {
            EnsureServer();
            RegisterJobs();
            _started = true;
            Log.Information("Hangfire 定时已启动 Cron={Cron} TimeZone={TimeZone}", DailyCron, TimeZoneInfo.Local.Id);
            _status.Set("ui.text.timerhasbeenstarted.message", "ui.text.timerhasbeenstarted.message");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Hangfire 启动失败");
            _status.Set("ui.text.scheduledstartfailed.error", "ui.text.scheduledstartfailed.error");
            Stop();
            throw;
        }
    }

    /// <summary>
    /// 调度已启动时重新登记每天 7:00 的脚本任务。
    /// </summary>
    public void RefreshJobs()
    {
        if (!_started)
            return;
        EnsureServer();
        RegisterJobs();
    }

    /// <summary>
    /// 停止调度。
    /// </summary>
    public void Stop()
    {
        if (!_started && _server is null)
            return;

        try
        {
            if (_configured)
                RecurringJob.RemoveIfExists(DailyJobId);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "移除 Hangfire 任务失败");
        }

        if (_server is not null)
        {
            _server.SendStop();
            _server.Dispose();
            _server = null;
        }

        _started = false;
        Log.Information("Hangfire 定时已停止");
        _status.Set("ui.text.timerhasstopped.message", "ui.text.timerhasstopped.message");
    }

    /// <summary>
    /// 释放调度器。
    /// </summary>
    public void Dispose() => Stop();

    /// <summary>
    /// 登记每天 7:00 依次执行全部启用脚本的任务。
    /// </summary>
    private void RegisterJobs()
    {
        RecurringJob.AddOrUpdate<TaktScriptJob>(
            DailyJobId,
            job => job.RunAll(),
            DailyCron,
            new RecurringJobOptions { TimeZone = TimeZoneInfo.Local });
    }

    /// <summary>
    /// 确保内存存储与后台服务已创建。
    /// </summary>
    private void EnsureServer()
    {
        if (!_configured)
        {
            GlobalConfiguration.Configuration
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseInMemoryStorage()
                .UseActivator(new TaktHangfireJobActivator(_services));
            _configured = true;
        }

        if (_server is not null)
            return;

        _server = new BackgroundJobServer(new BackgroundJobServerOptions
        {
            WorkerCount = 1,
            ServerName = Environment.MachineName + ":Takt.DataSync"
        });
    }
}
