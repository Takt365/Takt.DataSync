// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Infrastructure.Db
// 文件名称：TaktScriptFileSeed.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：从运行目录 scripts 登记单个 SQL 文件，生成脚本表种子。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Text;
using Takt.Models.Common;
using Takt.Models.Constants;
using Takt.Models.Entities.Auth;
using Takt.Models.Helpers;
using Serilog;

namespace Takt.Infrastructure.Db;

/// <summary>
/// 打包 SQL 脚本种子。
/// </summary>
/// <remarks>
/// 脚本目录为运行目录下的 scripts。
/// 种子行为单个 SQL 文件：保存 FileName，不把文件内容写入 SqlText。
/// 文件头没有执行顺序时排序号为 0。
/// 文件名以 00- 开头的合并脚本写入后默认停用，避免与 01 到 12 分脚本重复执行。
/// 运行目录已删除的脚本由 SeedScripts 停用。
/// </remarks>
internal static class TaktScriptFileSeed
{
    /// <summary>
    /// 运行目录中的脚本文件夹名。
    /// </summary>
    public const string FolderName = "scripts";

    /// <summary>
    /// 读取当前运行目录 scripts 中的 SQL 文件。
    /// </summary>
    /// <returns>
    /// 按文件名排序的脚本种子行。目录不存在或没有 sql 文件时返回空列表。
    /// </returns>
    public static IReadOnlyList<TaktDataSyncScript> Rows()
    {
        var folder = Path.Combine(AppContext.BaseDirectory, FolderName);
        if (!Directory.Exists(folder))
        {
            Log.Warning("脚本种子目录不存在 Folder={Folder}", folder);
            return [];
        }

        var files = Directory.GetFiles(folder, "*.sql")
            .OrderBy(path => Path.GetFileName(path), StringComparer.OrdinalIgnoreCase)
            .ToArray();
        if (files.Length == 0)
        {
            Log.Warning("脚本种子目录没有 sql 文件 Folder={Folder}", folder);
            return [];
        }

        var rows = new List<TaktDataSyncScript>(files.Length);
        foreach (var file in files)
        {
            var text = File.ReadAllText(file, Encoding.UTF8);
            if (TaktStringHelper.IsNullOrWhiteSpace(text))
            {
                Log.Warning("脚本种子文件为空 File={File}", file);
                continue;
            }

            var fileName = Path.GetFileName(file);
            var sortText = TaktScriptFiles.ReadHeaderValue(text, "执行顺序");
            rows.Add(new TaktDataSyncScript
            {
                ScriptName = TaktScriptFiles.ReadHeaderValue(text, "脚本名称") ?? Path.GetFileNameWithoutExtension(file),
                ScriptType = TaktScriptTypes.File,
                FileName = fileName,
                SqlText = string.Empty,
                Cron = string.Empty,
                SortOrder = int.TryParse(sortText, out var sortOrder) ? sortOrder : 0,
                IsEnabled = fileName.StartsWith("00-", StringComparison.OrdinalIgnoreCase) ? 0 : 1,
                Remark = ReadRemark(text)
            });
        }

        return rows;
    }

    /// <summary>
    /// 读取脚本备注。
    /// </summary>
    /// <param name="text">
    /// SQL 原文。
    /// </param>
    /// <returns>
    /// 功能说明首行；超过 500 字时截断。没有时为 null。
    /// </returns>
    private static string? ReadRemark(string text)
    {
        var remark = TaktScriptFiles.ReadHeaderValue(text, "功能说明");
        if (TaktStringHelper.IsNullOrWhiteSpace(remark))
        {
            foreach (var raw in text.Split(["\r\n", "\n"], StringSplitOptions.None))
            {
                var line = raw.Trim();
                if (!line.StartsWith("--", StringComparison.Ordinal))
                    continue;
                var body = line[2..].Trim();
                if (body.StartsWith("功能说明", StringComparison.Ordinal))
                    continue;
                if (body.StartsWith("项目名称", StringComparison.Ordinal)
                    || body.StartsWith("文件名称", StringComparison.Ordinal)
                    || body.StartsWith("创建时间", StringComparison.Ordinal)
                    || body.StartsWith("创建人", StringComparison.Ordinal)
                    || body.StartsWith("脚本名称", StringComparison.Ordinal)
                    || body.StartsWith("执行顺序", StringComparison.Ordinal)
                    || body.StartsWith("涉及库表", StringComparison.Ordinal)
                    || body.StartsWith("日志说明", StringComparison.Ordinal)
                    || body.StartsWith("====", StringComparison.Ordinal)
                    || TaktStringHelper.IsNullOrWhiteSpace(body))
                    continue;

                remark = body;
                break;
            }
        }

        if (TaktStringHelper.IsNullOrWhiteSpace(remark))
            return null;
        return remark.Length <= 500 ? remark : remark[..500];
    }
}
