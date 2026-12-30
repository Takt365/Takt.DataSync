// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Models.Common
// 文件名称：TaktScriptFiles.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：按脚本类型读取单个 SQL 文件原文或语句原文。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Text;
using Takt.Models.Constants;
using Takt.Models.Helpers;

namespace Takt.Models.Common;

/// <summary>
/// SQL 脚本原文读取。
/// </summary>
/// <remarks>
/// 单个 SQL 文件从运行目录 scripts 读取文件原文，不改写。
/// FileName 为空时，按脚本名称对照 scripts 文件头中的脚本名称定位文件。
/// SQL 语句返回表内 SqlText。
/// </remarks>
public static class TaktScriptFiles
{
    /// <summary>
    /// 运行目录中的脚本文件夹名。
    /// </summary>
    public const string FolderName = "scripts";

    /// <summary>
    /// 运行目录下的脚本文件夹。
    /// </summary>
    public static string FolderPath => Path.Combine(AppContext.BaseDirectory, FolderName);

    /// <summary>
    /// 按脚本类型读取原文。
    /// </summary>
    /// <param name="scriptType">
    /// 脚本类型编码或字典名称。
    /// </param>
    /// <param name="fileName">
    /// 单个 SQL 文件名。
    /// </param>
    /// <param name="sqlText">
    /// 语句原文。
    /// </param>
    /// <param name="scriptName">
    /// 脚本名称。FileName 为空时用于对照 scripts 文件头。
    /// </param>
    /// <returns>
    /// 文件原文或语句原文。
    /// </returns>
    public static string ReadOriginal(string? scriptType, string? fileName, string? sqlText, string? scriptName = null)
    {
        var resolved = ResolveFileName(scriptType, fileName, scriptName);
        if (TaktScriptTypes.IsFile(scriptType) || !TaktStringHelper.IsNullOrWhiteSpace(resolved))
            return ReadFile(resolved);
        return sqlText ?? string.Empty;
    }

    /// <summary>
    /// 解析单个 SQL 文件名。
    /// </summary>
    /// <param name="scriptType">
    /// 脚本类型编码或字典名称。
    /// </param>
    /// <param name="fileName">
    /// 表内文件名。
    /// </param>
    /// <param name="scriptName">
    /// 脚本名称。
    /// </param>
    /// <returns>
    /// 文件名；语句脚本且找不到对照文件时为空。
    /// </returns>
    public static string ResolveFileName(string? scriptType, string? fileName, string? scriptName)
    {
        var name = Path.GetFileName((fileName ?? string.Empty).Trim());
        if (!TaktStringHelper.IsNullOrWhiteSpace(name))
            return name;
        if (TaktScriptTypes.IsFile(scriptType))
            return name;

        return FindFileNameByScriptName(scriptName) ?? string.Empty;
    }

    /// <summary>
    /// 按脚本名称对照运行目录 scripts 中的文件。
    /// </summary>
    /// <param name="scriptName">
    /// 脚本名称，对应文件头「脚本名称」。
    /// </param>
    /// <returns>
    /// 文件名；没有对照文件时为 null。
    /// </returns>
    public static string? FindFileNameByScriptName(string? scriptName)
    {
        var expected = (scriptName ?? string.Empty).Trim();
        if (TaktStringHelper.IsNullOrWhiteSpace(expected) || !Directory.Exists(FolderPath))
            return null;

        foreach (var file in Directory.GetFiles(FolderPath, "*.sql").OrderBy(path => Path.GetFileName(path), StringComparer.OrdinalIgnoreCase))
        {
            var text = File.ReadAllText(file, Encoding.UTF8);
            var headerName = ReadHeaderValue(text, "脚本名称") ?? Path.GetFileNameWithoutExtension(file);
            if (string.Equals(headerName, expected, StringComparison.OrdinalIgnoreCase))
                return Path.GetFileName(file);
        }

        return null;
    }

    /// <summary>
    /// 读取单个 SQL 文件原文。
    /// </summary>
    /// <param name="fileName">
    /// 文件名或绝对路径。
    /// </param>
    /// <returns>
    /// 文件原文。
    /// </returns>
    public static string ReadFile(string? fileName)
    {
        var path = ResolvePath(fileName);
        if (!File.Exists(path))
            throw new InvalidOperationException("ui.text.sqlfilenotfound.error");

        return File.ReadAllText(path, Encoding.UTF8);
    }

    /// <summary>
    /// 读取脚本头中的指定字段。
    /// </summary>
    /// <param name="text">
    /// SQL 原文。
    /// </param>
    /// <param name="name">
    /// 字段名，例如脚本名称。
    /// </param>
    /// <returns>
    /// 字段值；没有时为 null。
    /// </returns>
    public static string? ReadHeaderValue(string text, string name)
    {
        foreach (var raw in (text ?? string.Empty).Split(["\r\n", "\n"], StringSplitOptions.None))
        {
            var line = raw.Trim();
            if (!line.StartsWith("--", StringComparison.Ordinal))
                continue;

            var body = line[2..].Trim();
            var prefix = name + "：";
            if (!body.StartsWith(prefix, StringComparison.Ordinal))
                continue;

            var value = body[prefix.Length..].Trim();
            return TaktStringHelper.IsNullOrWhiteSpace(value) ? null : value;
        }

        return null;
    }

    /// <summary>
    /// 读取单个 SQL 文件的执行顺序。
    /// </summary>
    /// <param name="fileName">
    /// 文件名或绝对路径。
    /// </param>
    /// <param name="fallback">
    /// 无法解析时的排序号。
    /// </param>
    /// <returns>
    /// 文件头执行顺序；无法解析时按文件名前两位数字乘 10，否则返回 fallback。
    /// </returns>
    public static int ReadSortOrder(string? fileName, int fallback)
    {
        try
        {
            var text = ReadFile(fileName);
            var header = ReadHeaderValue(text, "执行顺序");
            if (int.TryParse(header, out var sortOrder))
                return sortOrder;

            var digits = new string(Path.GetFileName(fileName ?? string.Empty).TakeWhile(char.IsDigit).ToArray());
            return int.TryParse(digits, out var fileNo) ? fileNo * 10 : fallback;
        }
        catch (Exception)
        {
            return fallback;
        }
    }

    /// <summary>
    /// 把选中的 SQL 文件放到运行目录 scripts，并返回文件名。
    /// </summary>
    /// <param name="sourcePath">
    /// 用户选择的文件路径。
    /// </param>
    /// <returns>
    /// 运行目录 scripts 中的文件名。
    /// </returns>
    public static string Accept(string sourcePath)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath))
            throw new InvalidOperationException("ui.text.sqlfilenotfound.error");

        Directory.CreateDirectory(FolderPath);
        var name = Path.GetFileName(sourcePath);
        if (TaktStringHelper.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("ui.text.sqlfilename.required");

        var dest = Path.Combine(FolderPath, name);
        var sourceFull = Path.GetFullPath(sourcePath);
        var destFull = Path.GetFullPath(dest);
        if (string.Equals(sourceFull, destFull, StringComparison.OrdinalIgnoreCase))
            return name;

        if (File.Exists(dest))
        {
            name = Path.GetFileNameWithoutExtension(name)
                + "-"
                + DateTime.Now.ToString("yyyyMMddHHmmss")
                + Path.GetExtension(name);
            dest = Path.Combine(FolderPath, name);
        }

        File.Copy(sourcePath, dest, false);
        return name;
    }

    /// <summary>
    /// 解析单个 SQL 文件路径。
    /// </summary>
    /// <param name="fileName">
    /// 文件名或绝对路径。
    /// </param>
    /// <returns>
    /// 可读取的文件路径。
    /// </returns>
    public static string ResolvePath(string? fileName)
    {
        var value = (fileName ?? string.Empty).Trim();
        if (TaktStringHelper.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException("ui.text.sqlfilename.required");
        if (value.Contains("..", StringComparison.Ordinal))
            throw new InvalidOperationException("ui.text.sqlfilename.invalid");

        if (Path.IsPathRooted(value))
            return Path.GetFullPath(value);

        var name = Path.GetFileName(value);
        if (TaktStringHelper.IsNullOrWhiteSpace(name) || !string.Equals(name, value, StringComparison.Ordinal))
            throw new InvalidOperationException("ui.text.sqlfilename.invalid");

        return Path.GetFullPath(Path.Combine(FolderPath, name));
    }
}
