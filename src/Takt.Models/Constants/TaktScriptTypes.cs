// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Models.Constants
// 文件名称：TaktScriptTypes.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：脚本类型字典：单个 SQL 文件与 SQL 语句。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Constants;

/// <summary>
/// 脚本类型字典。
/// </summary>
/// <remarks>
/// 库内编码：file=单个 SQL 文件，text=SQL 语句。
/// 单个 SQL 文件按 FileName 读取运行目录 scripts 中的原文。
/// SQL 语句按 SqlText 读取表内原文。
/// </remarks>
public static class TaktScriptTypes
{
    /// <summary>
    /// 单个 SQL 文件类型码。
    /// </summary>
    public const string File = "file";

    /// <summary>
    /// SQL 语句类型码。
    /// </summary>
    public const string Text = "text";

    /// <summary>
    /// 单个 SQL 文件显示名称。
    /// </summary>
    public const string FileName = "单个SQL文件";

    /// <summary>
    /// SQL 语句显示名称。
    /// </summary>
    public const string TextName = "SQL语句";

    /// <summary>
    /// 脚本类型字典名称。
    /// </summary>
    /// <remarks>
    /// 顺序：单个SQL文件、SQL语句。
    /// </remarks>
    public static readonly string[] Names = [FileName, TextName];

    /// <summary>
    /// 把脚本类型编码或名称转成字典编码。
    /// </summary>
    /// <param name="scriptType">
    /// 脚本类型编码或字典名称。
    /// </param>
    /// <returns>
    /// file 或 text。
    /// </returns>
    /// <remarks>
    /// 空值按 SQL 语句处理，对应仅保存 SqlText 的当前行。
    /// 无法识别时抛出异常。
    /// </remarks>
    public static string Normalize(string? scriptType)
    {
        var value = (scriptType ?? string.Empty).Trim();
        if (value.Length == 0)
            return Text;
        if (string.Equals(value, File, StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, FileName, StringComparison.OrdinalIgnoreCase))
            return File;
        if (string.Equals(value, Text, StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, TextName, StringComparison.OrdinalIgnoreCase))
            return Text;
        throw new InvalidOperationException("ui.text.scripttype.invalid");
    }

    /// <summary>
    /// 把脚本类型编码或名称转成字典名称。
    /// </summary>
    /// <param name="scriptType">
    /// 脚本类型编码或字典名称。
    /// </param>
    /// <returns>
    /// 单个SQL文件或 SQL语句；无法识别时返回原值。
    /// </returns>
    public static string DisplayName(string? scriptType)
    {
        var value = (scriptType ?? string.Empty).Trim();
        if (value.Length == 0)
            return TextName;
        if (string.Equals(value, File, StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, FileName, StringComparison.OrdinalIgnoreCase))
            return FileName;
        if (string.Equals(value, Text, StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, TextName, StringComparison.OrdinalIgnoreCase))
            return TextName;
        return value;
    }

    /// <summary>
    /// 是否单个 SQL 文件。
    /// </summary>
    /// <param name="scriptType">
    /// 脚本类型编码或字典名称。
    /// </param>
    /// <returns>
    /// 单个 SQL 文件时为 true。
    /// </returns>
    public static bool IsFile(string? scriptType)
        => string.Equals(DisplayName(scriptType), FileName, StringComparison.Ordinal);
}
