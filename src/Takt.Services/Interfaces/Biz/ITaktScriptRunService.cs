// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Services.Interfaces.Biz
// 文件名称：ITaktScriptRunService.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：按原文执行 SQL 脚本并写脚本日志。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Dtos.Auth;

namespace Takt.Services.Interfaces.Biz;

/// <summary>
/// SQL 脚本执行。
/// </summary>
/// <remarks>
/// SqlSugar 按脚本原文执行，不改写 SQL。
/// TriggerKind：schedule=定时，manual=手工。
/// </remarks>
public interface ITaktScriptRunService
{
    /// <summary>
    /// 是否正在执行。
    /// </summary>
    bool IsRunning { get; }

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
    Task<TaktDataSyncScriptLogDto> RunScriptAsync(long scriptId, string triggerKind);

    /// <summary>
    /// 按排序号执行全部启用脚本。
    /// </summary>
    /// <param name="triggerKind">
    /// schedule 或 manual。
    /// </param>
    /// <returns>
    /// 本次脚本日志。
    /// </returns>
    Task<IReadOnlyList<TaktDataSyncScriptLogDto>> RunEnabledScriptsAsync(string triggerKind);
}
