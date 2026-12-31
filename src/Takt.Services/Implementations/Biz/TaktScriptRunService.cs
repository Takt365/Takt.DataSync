// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktScriptRunService.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：按原文执行 SQL 脚本并写脚本日志。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Diagnostics;
using Serilog;
using Takt.Models.Common;
using Takt.Models.Dtos.Auth;
using Takt.Models.Helpers;
using Takt.Models.Repositories;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;

namespace Takt.Services.Implementations.Biz;

/// <summary>
/// SQL 脚本执行。
/// </summary>
/// <remarks>
/// 单个 SQL 文件先按 FileName 或脚本名称读取运行目录 scripts 原文，再交给 SqlSugar 执行。
/// SQL 语句按表内 SqlText 原文执行。SELECT 与 WITH 取结果行数，其余语句取受影响行数。
/// 脚本日志写入各批步骤、行数和 PRINT。
/// 同一时刻只允许一次执行。
/// </remarks>
public sealed class TaktScriptRunService : ITaktScriptRunService
{
    private readonly ITaktDataSyncScriptService _scripts;
    private readonly ITaktDataSyncScriptLogService _scriptLogs;
    private readonly ITaktDbContext _dbContext;
    private readonly object _gate = new();
    private bool _running;

    /// <summary>
    /// 构造脚本执行服务。
    /// </summary>
    /// <param name="scripts">
    /// 脚本服务。
    /// </param>
    /// <param name="scriptLogs">
    /// 脚本日志服务。
    /// </param>
    /// <param name="dbContext">
    /// 数据上下文。
    /// </param>
    public TaktScriptRunService(
        ITaktDataSyncScriptService scripts,
        ITaktDataSyncScriptLogService scriptLogs,
        ITaktDbContext dbContext)
    {
        _scripts = scripts ?? throw new ArgumentNullException(nameof(scripts));
        _scriptLogs = scriptLogs ?? throw new ArgumentNullException(nameof(scriptLogs));
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    /// <summary>
    /// 是否正在执行。
    /// </summary>
    public bool IsRunning
    {
        get
        {
            lock (_gate)
                return _running;
        }
    }

    /// <summary>
    /// 执行一条脚本。
    /// </summary>
    /// <param name="scriptId">
    /// 脚本主键。
    /// </param>
    /// <param name="triggerKind">
    /// schedule 或 manual。
    /// </param>
    /// <returns>
    /// 本次脚本日志。
    /// </returns>
    public async Task<TaktDataSyncScriptLogDto> RunScriptAsync(long scriptId, string triggerKind)
    {
        Enter();
        try
        {
            var script = await _scripts.GetDataSyncScriptByIdAsync(scriptId).ConfigureAwait(false)
                ?? throw new InvalidOperationException("ui.text.scriptnotfound.error");
            return await ExecuteOneAsync(script, triggerKind).ConfigureAwait(false);
        }
        finally
        {
            Leave();
        }
    }

    /// <summary>
    /// 按排序号执行全部启用脚本。
    /// </summary>
    /// <param name="triggerKind">
    /// schedule 或 manual。
    /// </param>
    /// <returns>
    /// 本次脚本日志。
    /// </returns>
    public async Task<IReadOnlyList<TaktDataSyncScriptLogDto>> RunEnabledScriptsAsync(string triggerKind)
    {
        Enter();
        try
        {
            var scripts = await _scripts.GetEnabledScriptsAsync().ConfigureAwait(false);
            var results = new List<TaktDataSyncScriptLogDto>();
            foreach (var script in scripts)
                results.Add(await ExecuteOneAsync(script, triggerKind).ConfigureAwait(false));
            return results;
        }
        finally
        {
            Leave();
        }
    }

    /// <summary>
    /// 执行一条已读取的脚本并写日志。
    /// </summary>
    /// <param name="script">
    /// 脚本。
    /// </param>
    /// <param name="triggerKind">
    /// schedule 或 manual。
    /// </param>
    /// <returns>
    /// 本次脚本日志。
    /// </returns>
    private async Task<TaktDataSyncScriptLogDto> ExecuteOneAsync(TaktDataSyncScriptDto script, string triggerKind)
    {
        var started = DateTime.Now;
        var watch = Stopwatch.StartNew();
        var affected = 0;
        var success = false;
        var message = string.Empty;
        var sqlText = string.Empty;
        try
        {
            sqlText = TaktScriptFiles.ReadOriginal(script.ScriptType, script.FileName, script.SqlText);
            var executed = _dbContext.ExecuteScript(sqlText);
            affected = executed.AffectedRows;
            success = true;
            message = string.IsNullOrWhiteSpace(executed.LogText)
                ? "ui.text.scriptexecuted.success"
                : "ui.text.scriptexecuted.success" + Environment.NewLine + executed.LogText;
        }
        catch (Exception ex)
        {
            if (string.IsNullOrWhiteSpace(sqlText))
                sqlText = string.IsNullOrWhiteSpace(script.FileName) ? (script.SqlText ?? script.ScriptName) : script.FileName;
            message = ex.Message;
            Log.Error(ex, "脚本执行失败 ScriptId={ScriptId} ScriptName={ScriptName}", script.Id, script.ScriptName);
        }

        watch.Stop();
        return await _scriptLogs.CreateDataSyncScriptLogAsync(new TaktDataSyncScriptLogCreateDto
        {
            ScriptId = script.Id,
            ScriptName = script.ScriptName,
            SqlText = sqlText,
            TriggerKind = TaktStringHelper.IsNullOrWhiteSpace(triggerKind) ? "manual" : triggerKind.Trim(),
            StartedAt = started,
            FinishedAt = DateTime.Now,
            AffectedRows = affected,
            ElapsedMs = (int)watch.ElapsedMilliseconds,
            OperStatus = success ? 1 : 0,
            Message = message
        }).ConfigureAwait(false);
    }

    /// <summary>
    /// 进入执行互斥。
    /// </summary>
    private void Enter()
    {
        lock (_gate)
        {
            if (_running)
                throw new InvalidOperationException("ui.text.scriptisrunning.status");
            _running = true;
        }
    }

    /// <summary>
    /// 离开执行互斥。
    /// </summary>
    private void Leave()
    {
        lock (_gate)
            _running = false;
    }
}
