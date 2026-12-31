// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Models.Constants
// 文件名称：TaktEntityCatalog.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：实体表、字段与字典四语言种子目录。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Entities.Auth;

namespace Takt.Models.Constants;

/// <summary>
/// 实体翻译种子目录。
/// </summary>
/// <remarks>
/// 每条依次给出语言代码、翻译键、译文。
/// 同一翻译键按 en-US、ja-JP、zh-CN、zh-HK 连续四行。
/// TransKey 使用 entity.table.*、entity.field.*、entity.user.*、entity.role.*、dict.*、culture.name.*。
/// </remarks>
public static class TaktEntityCatalog
{
    /// <summary>
    /// 实体翻译种子行。
    /// </summary>
    private static readonly TaktEntityText[] Texts =
    [
        new("en-US", "entity.table.takt_wpf_datasync_loginlog", "Login log table", "Entity", "TaktDataSyncLoginLog"),
        new("ja-JP", "entity.table.takt_wpf_datasync_loginlog", "ログインログテーブル", "Entity", "TaktDataSyncLoginLog"),
        new("zh-CN", "entity.table.takt_wpf_datasync_loginlog", "登录日志表", "Entity", "TaktDataSyncLoginLog"),
        new("zh-HK", "entity.table.takt_wpf_datasync_loginlog", "登入日誌表", "Entity", "TaktDataSyncLoginLog"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.usercode", "Login user", "Entity", "TaktDataSyncLoginLog.UserCode"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.usercode", "ログインユーザー", "Entity", "TaktDataSyncLoginLog.UserCode"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.usercode", "登录用户", "Entity", "TaktDataSyncLoginLog.UserCode"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.usercode", "登入用戶", "Entity", "TaktDataSyncLoginLog.UserCode"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.systemuser", "System user", "Entity", "TaktDataSyncLoginLog.SystemUser"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.systemuser", "システムユーザー", "Entity", "TaktDataSyncLoginLog.SystemUser"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.systemuser", "系统用户", "Entity", "TaktDataSyncLoginLog.SystemUser"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.systemuser", "系統用戶", "Entity", "TaktDataSyncLoginLog.SystemUser"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.logintype", "Login type", "Entity", "TaktDataSyncLoginLog.LoginType"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.logintype", "ログイン種別", "Entity", "TaktDataSyncLoginLog.LoginType"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.logintype", "登录类型", "Entity", "TaktDataSyncLoginLog.LoginType"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.logintype", "登入類型", "Entity", "TaktDataSyncLoginLog.LoginType"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.loginstatus", "Login result", "Entity", "TaktDataSyncLoginLog.LoginStatus"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.loginstatus", "ログイン結果", "Entity", "TaktDataSyncLoginLog.LoginStatus"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.loginstatus", "登录结果", "Entity", "TaktDataSyncLoginLog.LoginStatus"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.loginstatus", "登入結果", "Entity", "TaktDataSyncLoginLog.LoginStatus"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.loginmessage", "Login message", "Entity", "TaktDataSyncLoginLog.LoginMessage"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.loginmessage", "ログインメッセージ", "Entity", "TaktDataSyncLoginLog.LoginMessage"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.loginmessage", "登录消息", "Entity", "TaktDataSyncLoginLog.LoginMessage"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.loginmessage", "登入訊息", "Entity", "TaktDataSyncLoginLog.LoginMessage"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.loginip", "Login IP", "Entity", "TaktDataSyncLoginLog.LoginIp"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.loginip", "ログインIP", "Entity", "TaktDataSyncLoginLog.LoginIp"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.loginip", "登录 IP", "Entity", "TaktDataSyncLoginLog.LoginIp"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.loginip", "登入 IP", "Entity", "TaktDataSyncLoginLog.LoginIp"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.loginat", "Login time", "Entity", "TaktDataSyncLoginLog.LoginAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.loginat", "ログイン日時", "Entity", "TaktDataSyncLoginLog.LoginAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.loginat", "登录时间", "Entity", "TaktDataSyncLoginLog.LoginAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.loginat", "登入時間", "Entity", "TaktDataSyncLoginLog.LoginAt"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.logoutat", "Logout time", "Entity", "TaktDataSyncLoginLog.LogoutAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.logoutat", "ログアウト日時", "Entity", "TaktDataSyncLoginLog.LogoutAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.logoutat", "退出时间", "Entity", "TaktDataSyncLoginLog.LogoutAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.logoutat", "登出時間", "Entity", "TaktDataSyncLoginLog.LogoutAt"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.sessionid", "Session ID", "Entity", "TaktDataSyncLoginLog.SessionId"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.sessionid", "セッションID", "Entity", "TaktDataSyncLoginLog.SessionId"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.sessionid", "会话标识", "Entity", "TaktDataSyncLoginLog.SessionId"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.sessionid", "會話標識", "Entity", "TaktDataSyncLoginLog.SessionId"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.elapsedms", "Elapsed milliseconds", "Entity", "TaktDataSyncLoginLog.ElapsedMs"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.elapsedms", "所要時間（ミリ秒）", "Entity", "TaktDataSyncLoginLog.ElapsedMs"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.elapsedms", "耗时毫秒", "Entity", "TaktDataSyncLoginLog.ElapsedMs"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.elapsedms", "耗時毫秒", "Entity", "TaktDataSyncLoginLog.ElapsedMs"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.hostname", "Host name", "Entity", "TaktDataSyncLoginLog.HostName"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.hostname", "ホスト名", "Entity", "TaktDataSyncLoginLog.HostName"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.hostname", "主机名", "Entity", "TaktDataSyncLoginLog.HostName"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.hostname", "主機名", "Entity", "TaktDataSyncLoginLog.HostName"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.macaddr", "MAC address", "Entity", "TaktDataSyncLoginLog.MacAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.macaddr", "MACアドレス", "Entity", "TaktDataSyncLoginLog.MacAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.macaddr", "MAC 地址", "Entity", "TaktDataSyncLoginLog.MacAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.macaddr", "MAC 地址", "Entity", "TaktDataSyncLoginLog.MacAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.cpuid", "CPUID", "Entity", "TaktDataSyncLoginLog.CpuId"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.cpuid", "CPUID", "Entity", "TaktDataSyncLoginLog.CpuId"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.cpuid", "CPUID", "Entity", "TaktDataSyncLoginLog.CpuId"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.cpuid", "CPUID", "Entity", "TaktDataSyncLoginLog.CpuId"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.machinename", "Machine name", "Entity", "TaktDataSyncLoginLog.MachineName"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.machinename", "マシン名", "Entity", "TaktDataSyncLoginLog.MachineName"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.machinename", "机器名", "Entity", "TaktDataSyncLoginLog.MachineName"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.machinename", "機器名", "Entity", "TaktDataSyncLoginLog.MachineName"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.systeminfo", "Operating system", "Entity", "TaktDataSyncLoginLog.SystemInfo"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.systeminfo", "オペレーティングシステム", "Entity", "TaktDataSyncLoginLog.SystemInfo"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.systeminfo", "操作系统", "Entity", "TaktDataSyncLoginLog.SystemInfo"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.systeminfo", "作業系統", "Entity", "TaktDataSyncLoginLog.SystemInfo"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.osuiculture", "System language", "Entity", "TaktDataSyncLoginLog.OsUiCulture"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.osuiculture", "システム言語", "Entity", "TaktDataSyncLoginLog.OsUiCulture"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.osuiculture", "系统语言", "Entity", "TaktDataSyncLoginLog.OsUiCulture"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.osuiculture", "系統語言", "Entity", "TaktDataSyncLoginLog.OsUiCulture"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.framework", "Framework", "Entity", "TaktDataSyncLoginLog.Framework"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.framework", "フレームワーク", "Entity", "TaktDataSyncLoginLog.Framework"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.framework", "运行框架", "Entity", "TaktDataSyncLoginLog.Framework"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.framework", "執行框架", "Entity", "TaktDataSyncLoginLog.Framework"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.appversion", "App version", "Entity", "TaktDataSyncLoginLog.AppVersion"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.appversion", "アプリバージョン", "Entity", "TaktDataSyncLoginLog.AppVersion"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.appversion", "程序版本", "Entity", "TaktDataSyncLoginLog.AppVersion"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.appversion", "程式版本", "Entity", "TaktDataSyncLoginLog.AppVersion"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.id", "Primary key ID", "Entity", "TaktDataSyncLoginLog.Id"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.id", "主キーID", "Entity", "TaktDataSyncLoginLog.Id"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.id", "主键 Id", "Entity", "TaktDataSyncLoginLog.Id"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.id", "主鍵 Id", "Entity", "TaktDataSyncLoginLog.Id"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.extfield", "Extra field", "Entity", "TaktDataSyncLoginLog.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.extfield", "拡張フィールド", "Entity", "TaktDataSyncLoginLog.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.extfield", "扩展字段", "Entity", "TaktDataSyncLoginLog.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.extfield", "擴展欄位", "Entity", "TaktDataSyncLoginLog.ExtField"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.remark", "Remark", "Entity", "TaktDataSyncLoginLog.Remark"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.remark", "備考", "Entity", "TaktDataSyncLoginLog.Remark"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.remark", "备注", "Entity", "TaktDataSyncLoginLog.Remark"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.remark", "備註", "Entity", "TaktDataSyncLoginLog.Remark"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.createdby", "Creator", "Entity", "TaktDataSyncLoginLog.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.createdby", "作成者", "Entity", "TaktDataSyncLoginLog.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.createdby", "创建人", "Entity", "TaktDataSyncLoginLog.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.createdby", "建立人", "Entity", "TaktDataSyncLoginLog.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.createdipaddr", "Created IP", "Entity", "TaktDataSyncLoginLog.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.createdipaddr", "作成IP", "Entity", "TaktDataSyncLoginLog.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.createdipaddr", "创建 IP", "Entity", "TaktDataSyncLoginLog.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.createdipaddr", "建立 IP", "Entity", "TaktDataSyncLoginLog.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.createdat", "Creation Time", "Entity", "TaktDataSyncLoginLog.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.createdat", "作成時間", "Entity", "TaktDataSyncLoginLog.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.createdat", "创建时间", "Entity", "TaktDataSyncLoginLog.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.createdat", "建立時間", "Entity", "TaktDataSyncLoginLog.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.updatedby", "Updater", "Entity", "TaktDataSyncLoginLog.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.updatedby", "更新者", "Entity", "TaktDataSyncLoginLog.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.updatedby", "更新人", "Entity", "TaktDataSyncLoginLog.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.updatedby", "更新人", "Entity", "TaktDataSyncLoginLog.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.updatedipaddr", "Update IP", "Entity", "TaktDataSyncLoginLog.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.updatedipaddr", "IPの更新", "Entity", "TaktDataSyncLoginLog.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.updatedipaddr", "更新IP", "Entity", "TaktDataSyncLoginLog.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.updatedipaddr", "更新IP", "Entity", "TaktDataSyncLoginLog.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.updatedat", "Update time", "Entity", "TaktDataSyncLoginLog.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.updatedat", "更新時間", "Entity", "TaktDataSyncLoginLog.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.updatedat", "更新时间", "Entity", "TaktDataSyncLoginLog.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.updatedat", "更新時間", "Entity", "TaktDataSyncLoginLog.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.isdeleted", "Deleted", "Entity", "TaktDataSyncLoginLog.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.isdeleted", "削除済み", "Entity", "TaktDataSyncLoginLog.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.isdeleted", "是否删除", "Entity", "TaktDataSyncLoginLog.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.isdeleted", "是否刪除", "Entity", "TaktDataSyncLoginLog.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.deletedby", "Deleted by", "Entity", "TaktDataSyncLoginLog.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.deletedby", "削除者", "Entity", "TaktDataSyncLoginLog.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.deletedby", "删除人", "Entity", "TaktDataSyncLoginLog.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.deletedby", "刪除人", "Entity", "TaktDataSyncLoginLog.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.deletedipaddr", "Delete IP", "Entity", "TaktDataSyncLoginLog.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.deletedipaddr", "IPを削除する", "Entity", "TaktDataSyncLoginLog.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.deletedipaddr", "删除IP", "Entity", "TaktDataSyncLoginLog.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.deletedipaddr", "刪除IP", "Entity", "TaktDataSyncLoginLog.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_loginlog.deletedat", "Delete time", "Entity", "TaktDataSyncLoginLog.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_loginlog.deletedat", "削除日時", "Entity", "TaktDataSyncLoginLog.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_loginlog.deletedat", "删除时间", "Entity", "TaktDataSyncLoginLog.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_loginlog.deletedat", "刪除時間", "Entity", "TaktDataSyncLoginLog.DeletedAt"),

        new("en-US", "entity.table.takt_wpf_datasync_runlog", "Run log table", "Entity", "TaktDataSyncRunLog"),
        new("ja-JP", "entity.table.takt_wpf_datasync_runlog", "実行ログテーブル", "Entity", "TaktDataSyncRunLog"),
        new("zh-CN", "entity.table.takt_wpf_datasync_runlog", "执行日志表", "Entity", "TaktDataSyncRunLog"),
        new("zh-HK", "entity.table.takt_wpf_datasync_runlog", "執行日誌表", "Entity", "TaktDataSyncRunLog"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.loggedat", "Log time", "Entity", "TaktDataSyncRunLog.LoggedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.loggedat", "ログ日時", "Entity", "TaktDataSyncRunLog.LoggedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.loggedat", "日志时间", "Entity", "TaktDataSyncRunLog.LoggedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.loggedat", "日誌時間", "Entity", "TaktDataSyncRunLog.LoggedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.loglevel", "Log level", "Entity", "TaktDataSyncRunLog.LogLevel"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.loglevel", "ログレベル", "Entity", "TaktDataSyncRunLog.LogLevel"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.loglevel", "日志级别", "Entity", "TaktDataSyncRunLog.LogLevel"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.loglevel", "日誌級別", "Entity", "TaktDataSyncRunLog.LogLevel"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.logsource", "Log source", "Entity", "TaktDataSyncRunLog.LogSource"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.logsource", "ログ出力元", "Entity", "TaktDataSyncRunLog.LogSource"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.logsource", "日志来源", "Entity", "TaktDataSyncRunLog.LogSource"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.logsource", "日誌來源", "Entity", "TaktDataSyncRunLog.LogSource"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.logmessage", "Log content", "Entity", "TaktDataSyncRunLog.LogMessage"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.logmessage", "ログ内容", "Entity", "TaktDataSyncRunLog.LogMessage"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.logmessage", "日志内容", "Entity", "TaktDataSyncRunLog.LogMessage"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.logmessage", "日誌內容", "Entity", "TaktDataSyncRunLog.LogMessage"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.exceptiontext", "Exception", "Entity", "TaktDataSyncRunLog.ExceptionText"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.exceptiontext", "例外情報", "Entity", "TaktDataSyncRunLog.ExceptionText"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.exceptiontext", "异常信息", "Entity", "TaktDataSyncRunLog.ExceptionText"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.exceptiontext", "異常資訊", "Entity", "TaktDataSyncRunLog.ExceptionText"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.usercode", "Login user", "Entity", "TaktDataSyncRunLog.UserCode"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.usercode", "ログインユーザー", "Entity", "TaktDataSyncRunLog.UserCode"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.usercode", "登录用户", "Entity", "TaktDataSyncRunLog.UserCode"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.usercode", "登入用戶", "Entity", "TaktDataSyncRunLog.UserCode"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.sessionid", "Session ID", "Entity", "TaktDataSyncRunLog.SessionId"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.sessionid", "セッションID", "Entity", "TaktDataSyncRunLog.SessionId"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.sessionid", "会话标识", "Entity", "TaktDataSyncRunLog.SessionId"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.sessionid", "會話標識", "Entity", "TaktDataSyncRunLog.SessionId"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.processid", "Process ID", "Entity", "TaktDataSyncRunLog.ProcessId"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.processid", "プロセスID", "Entity", "TaktDataSyncRunLog.ProcessId"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.processid", "进程 ID", "Entity", "TaktDataSyncRunLog.ProcessId"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.processid", "處理程序 ID", "Entity", "TaktDataSyncRunLog.ProcessId"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.threadid", "Thread ID", "Entity", "TaktDataSyncRunLog.ThreadId"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.threadid", "スレッドID", "Entity", "TaktDataSyncRunLog.ThreadId"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.threadid", "线程 ID", "Entity", "TaktDataSyncRunLog.ThreadId"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.threadid", "執行緒 ID", "Entity", "TaktDataSyncRunLog.ThreadId"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.logip", "Local IP", "Entity", "TaktDataSyncRunLog.LogIp"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.logip", "ローカルIP", "Entity", "TaktDataSyncRunLog.LogIp"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.logip", "本机 IP", "Entity", "TaktDataSyncRunLog.LogIp"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.logip", "本機 IP", "Entity", "TaktDataSyncRunLog.LogIp"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.machinename", "Machine name", "Entity", "TaktDataSyncRunLog.MachineName"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.machinename", "マシン名", "Entity", "TaktDataSyncRunLog.MachineName"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.machinename", "机器名", "Entity", "TaktDataSyncRunLog.MachineName"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.machinename", "機器名", "Entity", "TaktDataSyncRunLog.MachineName"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.appversion", "App version", "Entity", "TaktDataSyncRunLog.AppVersion"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.appversion", "アプリバージョン", "Entity", "TaktDataSyncRunLog.AppVersion"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.appversion", "程序版本", "Entity", "TaktDataSyncRunLog.AppVersion"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.appversion", "程式版本", "Entity", "TaktDataSyncRunLog.AppVersion"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.id", "Primary key ID", "Entity", "TaktDataSyncRunLog.Id"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.id", "主キーID", "Entity", "TaktDataSyncRunLog.Id"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.id", "主键 Id", "Entity", "TaktDataSyncRunLog.Id"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.id", "主鍵 Id", "Entity", "TaktDataSyncRunLog.Id"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.extfield", "Extra field", "Entity", "TaktDataSyncRunLog.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.extfield", "拡張フィールド", "Entity", "TaktDataSyncRunLog.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.extfield", "扩展字段", "Entity", "TaktDataSyncRunLog.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.extfield", "擴展欄位", "Entity", "TaktDataSyncRunLog.ExtField"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.remark", "Remark", "Entity", "TaktDataSyncRunLog.Remark"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.remark", "備考", "Entity", "TaktDataSyncRunLog.Remark"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.remark", "备注", "Entity", "TaktDataSyncRunLog.Remark"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.remark", "備註", "Entity", "TaktDataSyncRunLog.Remark"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.createdby", "Creator", "Entity", "TaktDataSyncRunLog.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.createdby", "作成者", "Entity", "TaktDataSyncRunLog.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.createdby", "创建人", "Entity", "TaktDataSyncRunLog.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.createdby", "建立人", "Entity", "TaktDataSyncRunLog.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.createdipaddr", "Created IP", "Entity", "TaktDataSyncRunLog.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.createdipaddr", "作成IP", "Entity", "TaktDataSyncRunLog.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.createdipaddr", "创建 IP", "Entity", "TaktDataSyncRunLog.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.createdipaddr", "建立 IP", "Entity", "TaktDataSyncRunLog.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.createdat", "Creation Time", "Entity", "TaktDataSyncRunLog.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.createdat", "作成時間", "Entity", "TaktDataSyncRunLog.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.createdat", "创建时间", "Entity", "TaktDataSyncRunLog.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.createdat", "建立時間", "Entity", "TaktDataSyncRunLog.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.updatedby", "Updater", "Entity", "TaktDataSyncRunLog.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.updatedby", "更新者", "Entity", "TaktDataSyncRunLog.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.updatedby", "更新人", "Entity", "TaktDataSyncRunLog.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.updatedby", "更新人", "Entity", "TaktDataSyncRunLog.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.updatedipaddr", "Update IP", "Entity", "TaktDataSyncRunLog.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.updatedipaddr", "IPの更新", "Entity", "TaktDataSyncRunLog.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.updatedipaddr", "更新IP", "Entity", "TaktDataSyncRunLog.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.updatedipaddr", "更新IP", "Entity", "TaktDataSyncRunLog.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.updatedat", "Update time", "Entity", "TaktDataSyncRunLog.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.updatedat", "更新時間", "Entity", "TaktDataSyncRunLog.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.updatedat", "更新时间", "Entity", "TaktDataSyncRunLog.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.updatedat", "更新時間", "Entity", "TaktDataSyncRunLog.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.isdeleted", "Deleted", "Entity", "TaktDataSyncRunLog.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.isdeleted", "削除済み", "Entity", "TaktDataSyncRunLog.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.isdeleted", "是否删除", "Entity", "TaktDataSyncRunLog.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.isdeleted", "是否刪除", "Entity", "TaktDataSyncRunLog.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.deletedby", "Deleted by", "Entity", "TaktDataSyncRunLog.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.deletedby", "削除者", "Entity", "TaktDataSyncRunLog.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.deletedby", "删除人", "Entity", "TaktDataSyncRunLog.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.deletedby", "刪除人", "Entity", "TaktDataSyncRunLog.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.deletedipaddr", "Delete IP", "Entity", "TaktDataSyncRunLog.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.deletedipaddr", "IPを削除する", "Entity", "TaktDataSyncRunLog.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.deletedipaddr", "删除IP", "Entity", "TaktDataSyncRunLog.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.deletedipaddr", "刪除IP", "Entity", "TaktDataSyncRunLog.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_runlog.deletedat", "Delete time", "Entity", "TaktDataSyncRunLog.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_runlog.deletedat", "削除日時", "Entity", "TaktDataSyncRunLog.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_runlog.deletedat", "删除时间", "Entity", "TaktDataSyncRunLog.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_runlog.deletedat", "刪除時間", "Entity", "TaktDataSyncRunLog.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.opermodule", "Operation module", "Entity", "TaktDataSyncOperLog.OperModule"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.opermodule", "操作モジュール", "Entity", "TaktDataSyncOperLog.OperModule"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.opermodule", "操作模块", "Entity", "TaktDataSyncOperLog.OperModule"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.opermodule", "操作模組", "Entity", "TaktDataSyncOperLog.OperModule"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.operuser", "Operator", "Entity", "TaktDataSyncOperLog.OperUser"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.operuser", "操作ユーザー", "Entity", "TaktDataSyncOperLog.OperUser"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.operuser", "操作用户", "Entity", "TaktDataSyncOperLog.OperUser"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.operuser", "操作用戶", "Entity", "TaktDataSyncOperLog.OperUser"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.operip", "Operation IP", "Entity", "TaktDataSyncOperLog.OperIp"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.operip", "操作IP", "Entity", "TaktDataSyncOperLog.OperIp"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.operip", "操作 IP", "Entity", "TaktDataSyncOperLog.OperIp"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.operip", "操作 IP", "Entity", "TaktDataSyncOperLog.OperIp"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.opertime", "Operation time", "Entity", "TaktDataSyncOperLog.OperTime"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.opertime", "操作日時", "Entity", "TaktDataSyncOperLog.OperTime"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.opertime", "操作时间", "Entity", "TaktDataSyncOperLog.OperTime"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.opertime", "操作時間", "Entity", "TaktDataSyncOperLog.OperTime"),

        new("en-US", "dict.menutype.dir", "Directory", "Dict", "菜单类型"),
        new("ja-JP", "dict.menutype.dir", "ディレクトリ", "Dict", "菜单类型"),
        new("zh-CN", "dict.menutype.dir", "目录", "Dict", "菜单类型"),
        new("zh-HK", "dict.menutype.dir", "目錄", "Dict", "菜单类型"),

        new("en-US", "dict.menutype.btn", "Button", "Dict", "菜单类型"),
        new("ja-JP", "dict.menutype.btn", "ボタン", "Dict", "菜单类型"),
        new("zh-CN", "dict.menutype.btn", "按钮", "Dict", "菜单类型"),
        new("zh-HK", "dict.menutype.btn", "按鈕", "Dict", "菜单类型"),

        new("en-US", "dict.menutype.menu", "Menu", "Dict", "菜单类型"),
        new("ja-JP", "dict.menutype.menu", "メニュー", "Dict", "菜单类型"),
        new("zh-CN", "dict.menutype.menu", "菜单", "Dict", "菜单类型"),
        new("zh-HK", "dict.menutype.menu", "選單", "Dict", "菜单类型"),

        new("en-US", "dict.scripttype.file", "SQL file", "Dict", "脚本类型"),
        new("ja-JP", "dict.scripttype.file", "単一 SQL ファイル", "Dict", "脚本类型"),
        new("zh-CN", "dict.scripttype.file", "单个SQL文件", "Dict", "脚本类型"),
        new("zh-HK", "dict.scripttype.file", "單個SQL檔案", "Dict", "脚本类型"),

        new("en-US", "dict.scripttype.text", "SQL statement", "Dict", "脚本类型"),
        new("ja-JP", "dict.scripttype.text", "SQL 文", "Dict", "脚本类型"),
        new("zh-CN", "dict.scripttype.text", "SQL语句", "Dict", "脚本类型"),
        new("zh-HK", "dict.scripttype.text", "SQL語句", "Dict", "脚本类型"),

        new("en-US", "dict.usertype.enduser", "End user", "Dict", "用户类型"),
        new("ja-JP", "dict.usertype.enduser", "エンドユーザー", "Dict", "用户类型"),
        new("zh-CN", "dict.usertype.enduser", "终端用户", "Dict", "用户类型"),
        new("zh-HK", "dict.usertype.enduser", "終端用戶", "Dict", "用户类型"),

        new("en-US", "dict.usertype.guest", "Guest user", "Dict", "用户类型"),
        new("ja-JP", "dict.usertype.guest", "ゲストユーザー", "Dict", "用户类型"),
        new("zh-CN", "dict.usertype.guest", "来宾用户", "Dict", "用户类型"),
        new("zh-HK", "dict.usertype.guest", "來賓用戶", "Dict", "用户类型"),

        new("en-US", "dict.usertype.super", "Super user", "Dict", "用户类型"),
        new("ja-JP", "dict.usertype.super", "スーパーユーザー", "Dict", "用户类型"),
        new("zh-CN", "dict.usertype.super", "超级用户", "Dict", "用户类型"),
        new("zh-HK", "dict.usertype.super", "超級用戶", "Dict", "用户类型"),


























































        new("en-US", "entity.field.takt_wpf_datasync_culture.createdat", "Creation Time", "Entity", "TaktDataSyncCulture.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.createdat", "作成時間", "Entity", "TaktDataSyncCulture.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.createdat", "创建时间", "Entity", "TaktDataSyncCulture.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.createdat", "建立時間", "Entity", "TaktDataSyncCulture.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.createdby", "Creator", "Entity", "TaktDataSyncCulture.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.createdby", "作成者", "Entity", "TaktDataSyncCulture.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.createdby", "创建人", "Entity", "TaktDataSyncCulture.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.createdby", "建立人", "Entity", "TaktDataSyncCulture.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.createdipaddr", "Created IP", "Entity", "TaktDataSyncCulture.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.createdipaddr", "作成IP", "Entity", "TaktDataSyncCulture.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.createdipaddr", "创建 IP", "Entity", "TaktDataSyncCulture.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.createdipaddr", "建立 IP", "Entity", "TaktDataSyncCulture.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.deletedat", "Delete time", "Entity", "TaktDataSyncCulture.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.deletedat", "削除日時", "Entity", "TaktDataSyncCulture.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.deletedat", "删除时间", "Entity", "TaktDataSyncCulture.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.deletedat", "刪除時間", "Entity", "TaktDataSyncCulture.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.deletedby", "Deleted by", "Entity", "TaktDataSyncCulture.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.deletedby", "削除者", "Entity", "TaktDataSyncCulture.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.deletedby", "删除人", "Entity", "TaktDataSyncCulture.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.deletedby", "刪除人", "Entity", "TaktDataSyncCulture.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.deletedipaddr", "Delete IP", "Entity", "TaktDataSyncCulture.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.deletedipaddr", "IPを削除する", "Entity", "TaktDataSyncCulture.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.deletedipaddr", "删除IP", "Entity", "TaktDataSyncCulture.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.deletedipaddr", "刪除IP", "Entity", "TaktDataSyncCulture.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.extfield", "Extra field", "Entity", "TaktDataSyncCulture.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.extfield", "拡張フィールド", "Entity", "TaktDataSyncCulture.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.extfield", "扩展字段", "Entity", "TaktDataSyncCulture.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.extfield", "擴展欄位", "Entity", "TaktDataSyncCulture.ExtField"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.id", "Primary key ID", "Entity", "TaktDataSyncCulture.Id"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.id", "主キーID", "Entity", "TaktDataSyncCulture.Id"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.id", "主键 Id", "Entity", "TaktDataSyncCulture.Id"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.id", "主鍵 Id", "Entity", "TaktDataSyncCulture.Id"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.isbuiltin", "Built-in", "Entity", "TaktDataSyncCulture.IsBuiltin"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.isbuiltin", "組み込みかどうか", "Entity", "TaktDataSyncCulture.IsBuiltin"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.isbuiltin", "是否内置", "Entity", "TaktDataSyncCulture.IsBuiltin"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.isbuiltin", "是否內置", "Entity", "TaktDataSyncCulture.IsBuiltin"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.isdefault", "Default", "Entity", "TaktDataSyncCulture.IsDefault"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.isdefault", "既定かどうか", "Entity", "TaktDataSyncCulture.IsDefault"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.isdefault", "是否默认", "Entity", "TaktDataSyncCulture.IsDefault"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.isdefault", "是否預設", "Entity", "TaktDataSyncCulture.IsDefault"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.isdeleted", "Deleted", "Entity", "TaktDataSyncCulture.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.isdeleted", "削除済み", "Entity", "TaktDataSyncCulture.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.isdeleted", "是否删除", "Entity", "TaktDataSyncCulture.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.isdeleted", "是否刪除", "Entity", "TaktDataSyncCulture.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.isenabled", "Enabled", "Entity", "TaktDataSyncCulture.IsEnabled"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.isenabled", "有効かどうか", "Entity", "TaktDataSyncCulture.IsEnabled"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.isenabled", "是否启用", "Entity", "TaktDataSyncCulture.IsEnabled"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.isenabled", "是否啟用", "Entity", "TaktDataSyncCulture.IsEnabled"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.culturecode", "Culture Code", "Entity", "TaktDataSyncCulture.CultureCode"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.culturecode", "言語コード", "Entity", "TaktDataSyncCulture.CultureCode"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.culturecode", "语言代码", "Entity", "TaktDataSyncCulture.CultureCode"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.culturecode", "語言代碼", "Entity", "TaktDataSyncCulture.CultureCode"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.cultureicon", "Culture Icon", "Entity", "TaktDataSyncCulture.CultureIcon"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.cultureicon", "言語アイコン", "Entity", "TaktDataSyncCulture.CultureIcon"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.cultureicon", "语言图标", "Entity", "TaktDataSyncCulture.CultureIcon"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.cultureicon", "語言圖示", "Entity", "TaktDataSyncCulture.CultureIcon"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.dateformat", "Date format", "Entity", "TaktDataSyncCulture.DateFormat"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.dateformat", "日付形式", "Entity", "TaktDataSyncCulture.DateFormat"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.dateformat", "日期格式", "Entity", "TaktDataSyncCulture.DateFormat"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.dateformat", "日期格式", "Entity", "TaktDataSyncCulture.DateFormat"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.currencycode", "Currency", "Entity", "TaktDataSyncCulture.CurrencyCode"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.currencycode", "通貨", "Entity", "TaktDataSyncCulture.CurrencyCode"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.currencycode", "货币", "Entity", "TaktDataSyncCulture.CurrencyCode"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.currencycode", "貨幣", "Entity", "TaktDataSyncCulture.CurrencyCode"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.calendar", "Calendar", "Entity", "TaktDataSyncCulture.Calendar"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.calendar", "暦法", "Entity", "TaktDataSyncCulture.Calendar"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.calendar", "历法", "Entity", "TaktDataSyncCulture.Calendar"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.calendar", "曆法", "Entity", "TaktDataSyncCulture.Calendar"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.culturename", "Culture name", "Entity", "TaktDataSyncCulture.CultureName"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.culturename", "言語名", "Entity", "TaktDataSyncCulture.CultureName"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.culturename", "语言名称", "Entity", "TaktDataSyncCulture.CultureName"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.culturename", "語言名稱", "Entity", "TaktDataSyncCulture.CultureName"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.nativename", "Local name", "Entity", "TaktDataSyncCulture.NativeName"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.nativename", "ローカル名", "Entity", "TaktDataSyncCulture.NativeName"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.nativename", "本地名称", "Entity", "TaktDataSyncCulture.NativeName"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.nativename", "本地名稱", "Entity", "TaktDataSyncCulture.NativeName"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.remark", "Remark", "Entity", "TaktDataSyncCulture.Remark"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.remark", "備考", "Entity", "TaktDataSyncCulture.Remark"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.remark", "备注", "Entity", "TaktDataSyncCulture.Remark"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.remark", "備註", "Entity", "TaktDataSyncCulture.Remark"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.sortorder", "Sort order", "Entity", "TaktDataSyncCulture.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.sortorder", "並び順", "Entity", "TaktDataSyncCulture.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.sortorder", "排序号", "Entity", "TaktDataSyncCulture.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.sortorder", "排序號", "Entity", "TaktDataSyncCulture.SortOrder"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.updatedat", "Update time", "Entity", "TaktDataSyncCulture.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.updatedat", "更新時間", "Entity", "TaktDataSyncCulture.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.updatedat", "更新时间", "Entity", "TaktDataSyncCulture.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.updatedat", "更新時間", "Entity", "TaktDataSyncCulture.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.updatedby", "Updater", "Entity", "TaktDataSyncCulture.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.updatedby", "更新者", "Entity", "TaktDataSyncCulture.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.updatedby", "更新人", "Entity", "TaktDataSyncCulture.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.updatedby", "更新人", "Entity", "TaktDataSyncCulture.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_culture.updatedipaddr", "Update IP", "Entity", "TaktDataSyncCulture.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_culture.updatedipaddr", "IPの更新", "Entity", "TaktDataSyncCulture.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_culture.updatedipaddr", "更新IP", "Entity", "TaktDataSyncCulture.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_culture.updatedipaddr", "更新IP", "Entity", "TaktDataSyncCulture.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.cpuid", "CPUID", "Entity", "TaktDataSyncOperLog.CpuId"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.cpuid", "CPUID", "Entity", "TaktDataSyncOperLog.CpuId"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.cpuid", "CPUID", "Entity", "TaktDataSyncOperLog.CpuId"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.cpuid", "CPUID", "Entity", "TaktDataSyncOperLog.CpuId"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.createdat", "Creation Time", "Entity", "TaktDataSyncOperLog.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.createdat", "作成時間", "Entity", "TaktDataSyncOperLog.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.createdat", "创建时间", "Entity", "TaktDataSyncOperLog.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.createdat", "建立時間", "Entity", "TaktDataSyncOperLog.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.createdby", "Creator", "Entity", "TaktDataSyncOperLog.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.createdby", "作成者", "Entity", "TaktDataSyncOperLog.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.createdby", "创建人", "Entity", "TaktDataSyncOperLog.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.createdby", "建立人", "Entity", "TaktDataSyncOperLog.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.createdipaddr", "Created IP", "Entity", "TaktDataSyncOperLog.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.createdipaddr", "作成IP", "Entity", "TaktDataSyncOperLog.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.createdipaddr", "创建 IP", "Entity", "TaktDataSyncOperLog.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.createdipaddr", "建立 IP", "Entity", "TaktDataSyncOperLog.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.deletedat", "Delete time", "Entity", "TaktDataSyncOperLog.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.deletedat", "削除日時", "Entity", "TaktDataSyncOperLog.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.deletedat", "删除时间", "Entity", "TaktDataSyncOperLog.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.deletedat", "刪除時間", "Entity", "TaktDataSyncOperLog.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.deletedby", "Deleted by", "Entity", "TaktDataSyncOperLog.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.deletedby", "削除者", "Entity", "TaktDataSyncOperLog.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.deletedby", "删除人", "Entity", "TaktDataSyncOperLog.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.deletedby", "刪除人", "Entity", "TaktDataSyncOperLog.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.deletedipaddr", "Delete IP", "Entity", "TaktDataSyncOperLog.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.deletedipaddr", "IPを削除する", "Entity", "TaktDataSyncOperLog.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.deletedipaddr", "删除IP", "Entity", "TaktDataSyncOperLog.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.deletedipaddr", "刪除IP", "Entity", "TaktDataSyncOperLog.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.elapsedms", "Elapsed milliseconds", "Entity", "TaktDataSyncOperLog.ElapsedMs"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.elapsedms", "所要時間（ミリ秒）", "Entity", "TaktDataSyncOperLog.ElapsedMs"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.elapsedms", "耗时毫秒", "Entity", "TaktDataSyncOperLog.ElapsedMs"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.elapsedms", "耗時毫秒", "Entity", "TaktDataSyncOperLog.ElapsedMs"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.errormsg", "Error Message", "Entity", "TaktDataSyncOperLog.ErrorMsg"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.errormsg", "エラーメッセージ", "Entity", "TaktDataSyncOperLog.ErrorMsg"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.errormsg", "错误消息", "Entity", "TaktDataSyncOperLog.ErrorMsg"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.errormsg", "錯誤消息", "Entity", "TaktDataSyncOperLog.ErrorMsg"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.extfield", "Extra field", "Entity", "TaktDataSyncOperLog.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.extfield", "拡張フィールド", "Entity", "TaktDataSyncOperLog.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.extfield", "扩展字段", "Entity", "TaktDataSyncOperLog.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.extfield", "擴展欄位", "Entity", "TaktDataSyncOperLog.ExtField"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.id", "Primary key ID", "Entity", "TaktDataSyncOperLog.Id"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.id", "主キーID", "Entity", "TaktDataSyncOperLog.Id"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.id", "主键 Id", "Entity", "TaktDataSyncOperLog.Id"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.id", "主鍵 Id", "Entity", "TaktDataSyncOperLog.Id"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.isdeleted", "Deleted", "Entity", "TaktDataSyncOperLog.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.isdeleted", "削除済み", "Entity", "TaktDataSyncOperLog.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.isdeleted", "是否删除", "Entity", "TaktDataSyncOperLog.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.isdeleted", "是否刪除", "Entity", "TaktDataSyncOperLog.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.jsonresult", "Return results", "Entity", "TaktDataSyncOperLog.JsonResult"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.jsonresult", "結果を返す", "Entity", "TaktDataSyncOperLog.JsonResult"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.jsonresult", "返回结果", "Entity", "TaktDataSyncOperLog.JsonResult"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.jsonresult", "返回結果", "Entity", "TaktDataSyncOperLog.JsonResult"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.machinename", "Machine name", "Entity", "TaktDataSyncOperLog.MachineName"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.machinename", "マシン名", "Entity", "TaktDataSyncOperLog.MachineName"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.machinename", "机器名", "Entity", "TaktDataSyncOperLog.MachineName"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.machinename", "機器名", "Entity", "TaktDataSyncOperLog.MachineName"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.opermethod", "How to operate", "Entity", "TaktDataSyncOperLog.OperMethod"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.opermethod", "操作方法", "Entity", "TaktDataSyncOperLog.OperMethod"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.opermethod", "操作方法", "Entity", "TaktDataSyncOperLog.OperMethod"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.opermethod", "操作方法", "Entity", "TaktDataSyncOperLog.OperMethod"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.operstatus", "Operating Status", "Entity", "TaktDataSyncOperLog.OperStatus"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.operstatus", "操作状態", "Entity", "TaktDataSyncOperLog.OperStatus"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.operstatus", "操作状态", "Entity", "TaktDataSyncOperLog.OperStatus"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.operstatus", "操作狀態", "Entity", "TaktDataSyncOperLog.OperStatus"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.opertype", "Operation type", "Entity", "TaktDataSyncOperLog.OperType"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.opertype", "操作タイプ", "Entity", "TaktDataSyncOperLog.OperType"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.opertype", "操作类型", "Entity", "TaktDataSyncOperLog.OperType"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.opertype", "操作類型", "Entity", "TaktDataSyncOperLog.OperType"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.osuiculture", "Culture", "Entity", "TaktDataSyncOperLog.OsUiCulture"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.osuiculture", "言語", "Entity", "TaktDataSyncOperLog.OsUiCulture"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.osuiculture", "语言", "Entity", "TaktDataSyncOperLog.OsUiCulture"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.osuiculture", "語言", "Entity", "TaktDataSyncOperLog.OsUiCulture"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.remark", "Remark", "Entity", "TaktDataSyncOperLog.Remark"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.remark", "備考", "Entity", "TaktDataSyncOperLog.Remark"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.remark", "备注", "Entity", "TaktDataSyncOperLog.Remark"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.remark", "備註", "Entity", "TaktDataSyncOperLog.Remark"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.requestparam", "Request parameters", "Entity", "TaktDataSyncOperLog.RequestParam"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.requestparam", "リクエストパラメータ", "Entity", "TaktDataSyncOperLog.RequestParam"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.requestparam", "请求参数", "Entity", "TaktDataSyncOperLog.RequestParam"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.requestparam", "請求參數", "Entity", "TaktDataSyncOperLog.RequestParam"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.systeminfo", "System", "Entity", "TaktDataSyncOperLog.SystemInfo"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.systeminfo", "システム", "Entity", "TaktDataSyncOperLog.SystemInfo"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.systeminfo", "系统", "Entity", "TaktDataSyncOperLog.SystemInfo"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.systeminfo", "系統", "Entity", "TaktDataSyncOperLog.SystemInfo"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.updatedat", "Update time", "Entity", "TaktDataSyncOperLog.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.updatedat", "更新時間", "Entity", "TaktDataSyncOperLog.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.updatedat", "更新时间", "Entity", "TaktDataSyncOperLog.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.updatedat", "更新時間", "Entity", "TaktDataSyncOperLog.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.updatedby", "Updater", "Entity", "TaktDataSyncOperLog.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.updatedby", "更新者", "Entity", "TaktDataSyncOperLog.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.updatedby", "更新人", "Entity", "TaktDataSyncOperLog.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.updatedby", "更新人", "Entity", "TaktDataSyncOperLog.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_operlog.updatedipaddr", "Update IP", "Entity", "TaktDataSyncOperLog.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_operlog.updatedipaddr", "IPの更新", "Entity", "TaktDataSyncOperLog.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_operlog.updatedipaddr", "更新IP", "Entity", "TaktDataSyncOperLog.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_operlog.updatedipaddr", "更新IP", "Entity", "TaktDataSyncOperLog.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.createdat", "Creation Time", "Entity", "TaktDataSyncMenu.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.createdat", "作成時間", "Entity", "TaktDataSyncMenu.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.createdat", "创建时间", "Entity", "TaktDataSyncMenu.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.createdat", "建立時間", "Entity", "TaktDataSyncMenu.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.createdby", "Creator", "Entity", "TaktDataSyncMenu.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.createdby", "作成者", "Entity", "TaktDataSyncMenu.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.createdby", "创建人", "Entity", "TaktDataSyncMenu.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.createdby", "建立人", "Entity", "TaktDataSyncMenu.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.createdipaddr", "Created IP", "Entity", "TaktDataSyncMenu.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.createdipaddr", "作成IP", "Entity", "TaktDataSyncMenu.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.createdipaddr", "创建 IP", "Entity", "TaktDataSyncMenu.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.createdipaddr", "建立 IP", "Entity", "TaktDataSyncMenu.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.deletedat", "Delete time", "Entity", "TaktDataSyncMenu.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.deletedat", "削除日時", "Entity", "TaktDataSyncMenu.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.deletedat", "删除时间", "Entity", "TaktDataSyncMenu.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.deletedat", "刪除時間", "Entity", "TaktDataSyncMenu.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.deletedby", "Deleted by", "Entity", "TaktDataSyncMenu.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.deletedby", "削除者", "Entity", "TaktDataSyncMenu.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.deletedby", "删除人", "Entity", "TaktDataSyncMenu.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.deletedby", "刪除人", "Entity", "TaktDataSyncMenu.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.deletedipaddr", "Delete IP", "Entity", "TaktDataSyncMenu.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.deletedipaddr", "IPを削除する", "Entity", "TaktDataSyncMenu.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.deletedipaddr", "删除IP", "Entity", "TaktDataSyncMenu.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.deletedipaddr", "刪除IP", "Entity", "TaktDataSyncMenu.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.extfield", "Extra field", "Entity", "TaktDataSyncMenu.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.extfield", "拡張フィールド", "Entity", "TaktDataSyncMenu.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.extfield", "扩展字段", "Entity", "TaktDataSyncMenu.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.extfield", "擴展欄位", "Entity", "TaktDataSyncMenu.ExtField"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.id", "Primary key ID", "Entity", "TaktDataSyncMenu.Id"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.id", "主キーID", "Entity", "TaktDataSyncMenu.Id"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.id", "主键 Id", "Entity", "TaktDataSyncMenu.Id"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.id", "主鍵 Id", "Entity", "TaktDataSyncMenu.Id"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.isdeleted", "Deleted", "Entity", "TaktDataSyncMenu.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.isdeleted", "削除済み", "Entity", "TaktDataSyncMenu.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.isdeleted", "是否删除", "Entity", "TaktDataSyncMenu.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.isdeleted", "是否刪除", "Entity", "TaktDataSyncMenu.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.isenabled", "Enabled", "Entity", "TaktDataSyncMenu.IsEnabled"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.isenabled", "有効かどうか", "Entity", "TaktDataSyncMenu.IsEnabled"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.isenabled", "是否启用", "Entity", "TaktDataSyncMenu.IsEnabled"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.isenabled", "是否啟用", "Entity", "TaktDataSyncMenu.IsEnabled"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.parentid", "Parent menu Id", "Entity", "TaktDataSyncMenu.ParentId"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.parentid", "親メニュー Id", "Entity", "TaktDataSyncMenu.ParentId"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.parentid", "父菜单 Id", "Entity", "TaktDataSyncMenu.ParentId"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.parentid", "父選單 Id", "Entity", "TaktDataSyncMenu.ParentId"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.menucode", "Menu code", "Entity", "TaktDataSyncMenu.MenuCode"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.menucode", "メニューコード", "Entity", "TaktDataSyncMenu.MenuCode"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.menucode", "菜单编码", "Entity", "TaktDataSyncMenu.MenuCode"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.menucode", "選單編碼", "Entity", "TaktDataSyncMenu.MenuCode"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.menuname", "Menu name", "Entity", "TaktDataSyncMenu.MenuName"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.menuname", "メニュー名", "Entity", "TaktDataSyncMenu.MenuName"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.menuname", "菜单名称", "Entity", "TaktDataSyncMenu.MenuName"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.menuname", "選單名稱", "Entity", "TaktDataSyncMenu.MenuName"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.menutype", "Menu type", "Entity", "TaktDataSyncMenu.MenuType"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.menutype", "メニュータイプ", "Entity", "TaktDataSyncMenu.MenuType"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.menutype", "菜单类型", "Entity", "TaktDataSyncMenu.MenuType"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.menutype", "選單類型", "Entity", "TaktDataSyncMenu.MenuType"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.permission", "Permission code", "Entity", "TaktDataSyncMenu.Permission"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.permission", "権限コード", "Entity", "TaktDataSyncMenu.Permission"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.permission", "权限编码", "Entity", "TaktDataSyncMenu.Permission"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.permission", "權限編碼", "Entity", "TaktDataSyncMenu.Permission"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.i18nkey", "Translation key", "Entity", "TaktDataSyncMenu.I18nKey"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.i18nkey", "多言語キー", "Entity", "TaktDataSyncMenu.I18nKey"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.i18nkey", "多语言键", "Entity", "TaktDataSyncMenu.I18nKey"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.i18nkey", "多語言鍵", "Entity", "TaktDataSyncMenu.I18nKey"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.icon", "Icon", "Entity", "TaktDataSyncMenu.Icon"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.icon", "アイコン", "Entity", "TaktDataSyncMenu.Icon"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.icon", "图标", "Entity", "TaktDataSyncMenu.Icon"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.icon", "圖示", "Entity", "TaktDataSyncMenu.Icon"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.menulevel", "Menu level", "Entity", "TaktDataSyncMenu.MenuLevel"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.menulevel", "メニュー階層", "Entity", "TaktDataSyncMenu.MenuLevel"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.menulevel", "菜单层级", "Entity", "TaktDataSyncMenu.MenuLevel"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.menulevel", "選單層級", "Entity", "TaktDataSyncMenu.MenuLevel"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.menupath", "Menu path", "Entity", "TaktDataSyncMenu.MenuPath"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.menupath", "メニューパス", "Entity", "TaktDataSyncMenu.MenuPath"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.menupath", "菜单路径", "Entity", "TaktDataSyncMenu.MenuPath"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.menupath", "選單路徑", "Entity", "TaktDataSyncMenu.MenuPath"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.isleaf", "Is leaf", "Entity", "TaktDataSyncMenu.IsLeaf"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.isleaf", "葉ノード", "Entity", "TaktDataSyncMenu.IsLeaf"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.isleaf", "是否叶子", "Entity", "TaktDataSyncMenu.IsLeaf"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.isleaf", "是否葉子", "Entity", "TaktDataSyncMenu.IsLeaf"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.routepath", "Route path", "Entity", "TaktDataSyncMenu.RoutePath"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.routepath", "ルートパス", "Entity", "TaktDataSyncMenu.RoutePath"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.routepath", "路由路径", "Entity", "TaktDataSyncMenu.RoutePath"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.routepath", "路由路徑", "Entity", "TaktDataSyncMenu.RoutePath"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.isvisible", "Visible", "Entity", "TaktDataSyncMenu.IsVisible"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.isvisible", "表示", "Entity", "TaktDataSyncMenu.IsVisible"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.isvisible", "是否可见", "Entity", "TaktDataSyncMenu.IsVisible"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.isvisible", "是否可見", "Entity", "TaktDataSyncMenu.IsVisible"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.isbuiltin", "Built-in", "Entity", "TaktDataSyncMenu.IsBuiltin"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.isbuiltin", "組み込み", "Entity", "TaktDataSyncMenu.IsBuiltin"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.isbuiltin", "是否内置", "Entity", "TaktDataSyncMenu.IsBuiltin"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.isbuiltin", "是否內置", "Entity", "TaktDataSyncMenu.IsBuiltin"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.remark", "Remark", "Entity", "TaktDataSyncMenu.Remark"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.remark", "備考", "Entity", "TaktDataSyncMenu.Remark"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.remark", "备注", "Entity", "TaktDataSyncMenu.Remark"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.remark", "備註", "Entity", "TaktDataSyncMenu.Remark"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.sortorder", "Sort order", "Entity", "TaktDataSyncMenu.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.sortorder", "並び順", "Entity", "TaktDataSyncMenu.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.sortorder", "排序号", "Entity", "TaktDataSyncMenu.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.sortorder", "排序號", "Entity", "TaktDataSyncMenu.SortOrder"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.updatedat", "Update time", "Entity", "TaktDataSyncMenu.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.updatedat", "更新時間", "Entity", "TaktDataSyncMenu.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.updatedat", "更新时间", "Entity", "TaktDataSyncMenu.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.updatedat", "更新時間", "Entity", "TaktDataSyncMenu.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.updatedby", "Updater", "Entity", "TaktDataSyncMenu.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.updatedby", "更新者", "Entity", "TaktDataSyncMenu.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.updatedby", "更新人", "Entity", "TaktDataSyncMenu.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.updatedby", "更新人", "Entity", "TaktDataSyncMenu.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_menu.updatedipaddr", "Update IP", "Entity", "TaktDataSyncMenu.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_menu.updatedipaddr", "IPの更新", "Entity", "TaktDataSyncMenu.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_menu.updatedipaddr", "更新IP", "Entity", "TaktDataSyncMenu.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_menu.updatedipaddr", "更新IP", "Entity", "TaktDataSyncMenu.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_role.createdat", "Creation Time", "Entity", "TaktDataSyncRole.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_role.createdat", "作成時間", "Entity", "TaktDataSyncRole.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_role.createdat", "创建时间", "Entity", "TaktDataSyncRole.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_role.createdat", "建立時間", "Entity", "TaktDataSyncRole.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_role.createdby", "Creator", "Entity", "TaktDataSyncRole.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_role.createdby", "作成者", "Entity", "TaktDataSyncRole.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_role.createdby", "创建人", "Entity", "TaktDataSyncRole.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_role.createdby", "建立人", "Entity", "TaktDataSyncRole.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_role.createdipaddr", "Created IP", "Entity", "TaktDataSyncRole.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_role.createdipaddr", "作成IP", "Entity", "TaktDataSyncRole.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_role.createdipaddr", "创建 IP", "Entity", "TaktDataSyncRole.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_role.createdipaddr", "建立 IP", "Entity", "TaktDataSyncRole.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_role.deletedat", "Delete time", "Entity", "TaktDataSyncRole.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_role.deletedat", "削除日時", "Entity", "TaktDataSyncRole.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_role.deletedat", "删除时间", "Entity", "TaktDataSyncRole.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_role.deletedat", "刪除時間", "Entity", "TaktDataSyncRole.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_role.deletedby", "Deleted by", "Entity", "TaktDataSyncRole.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_role.deletedby", "削除者", "Entity", "TaktDataSyncRole.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_role.deletedby", "删除人", "Entity", "TaktDataSyncRole.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_role.deletedby", "刪除人", "Entity", "TaktDataSyncRole.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_role.deletedipaddr", "Delete IP", "Entity", "TaktDataSyncRole.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_role.deletedipaddr", "IPを削除する", "Entity", "TaktDataSyncRole.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_role.deletedipaddr", "删除IP", "Entity", "TaktDataSyncRole.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_role.deletedipaddr", "刪除IP", "Entity", "TaktDataSyncRole.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_role.extfield", "Extra field", "Entity", "TaktDataSyncRole.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_datasync_role.extfield", "拡張フィールド", "Entity", "TaktDataSyncRole.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_datasync_role.extfield", "扩展字段", "Entity", "TaktDataSyncRole.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_datasync_role.extfield", "擴展欄位", "Entity", "TaktDataSyncRole.ExtField"),

        new("en-US", "entity.field.takt_wpf_datasync_role.id", "Primary key ID", "Entity", "TaktDataSyncRole.Id"),
        new("ja-JP", "entity.field.takt_wpf_datasync_role.id", "主キーID", "Entity", "TaktDataSyncRole.Id"),
        new("zh-CN", "entity.field.takt_wpf_datasync_role.id", "主键 Id", "Entity", "TaktDataSyncRole.Id"),
        new("zh-HK", "entity.field.takt_wpf_datasync_role.id", "主鍵 Id", "Entity", "TaktDataSyncRole.Id"),

        new("en-US", "entity.field.takt_wpf_datasync_role.isbuiltin", "Built-in", "Entity", "TaktDataSyncRole.IsBuiltin"),
        new("ja-JP", "entity.field.takt_wpf_datasync_role.isbuiltin", "組み込みかどうか", "Entity", "TaktDataSyncRole.IsBuiltin"),
        new("zh-CN", "entity.field.takt_wpf_datasync_role.isbuiltin", "是否内置", "Entity", "TaktDataSyncRole.IsBuiltin"),
        new("zh-HK", "entity.field.takt_wpf_datasync_role.isbuiltin", "是否內置", "Entity", "TaktDataSyncRole.IsBuiltin"),

        new("en-US", "entity.field.takt_wpf_datasync_role.isdeleted", "Deleted", "Entity", "TaktDataSyncRole.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_datasync_role.isdeleted", "削除済み", "Entity", "TaktDataSyncRole.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_datasync_role.isdeleted", "是否删除", "Entity", "TaktDataSyncRole.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_datasync_role.isdeleted", "是否刪除", "Entity", "TaktDataSyncRole.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_datasync_role.isenabled", "Enabled", "Entity", "TaktDataSyncRole.IsEnabled"),
        new("ja-JP", "entity.field.takt_wpf_datasync_role.isenabled", "有効かどうか", "Entity", "TaktDataSyncRole.IsEnabled"),
        new("zh-CN", "entity.field.takt_wpf_datasync_role.isenabled", "是否启用", "Entity", "TaktDataSyncRole.IsEnabled"),
        new("zh-HK", "entity.field.takt_wpf_datasync_role.isenabled", "是否啟用", "Entity", "TaktDataSyncRole.IsEnabled"),

        new("en-US", "entity.field.takt_wpf_datasync_role.remark", "Remark", "Entity", "TaktDataSyncRole.Remark"),
        new("ja-JP", "entity.field.takt_wpf_datasync_role.remark", "備考", "Entity", "TaktDataSyncRole.Remark"),
        new("zh-CN", "entity.field.takt_wpf_datasync_role.remark", "备注", "Entity", "TaktDataSyncRole.Remark"),
        new("zh-HK", "entity.field.takt_wpf_datasync_role.remark", "備註", "Entity", "TaktDataSyncRole.Remark"),

        new("en-US", "entity.field.takt_wpf_datasync_role.rolecode", "Role Code", "Entity", "TaktDataSyncRole.RoleCode"),
        new("ja-JP", "entity.field.takt_wpf_datasync_role.rolecode", "ロールコード", "Entity", "TaktDataSyncRole.RoleCode"),
        new("zh-CN", "entity.field.takt_wpf_datasync_role.rolecode", "角色编码", "Entity", "TaktDataSyncRole.RoleCode"),
        new("zh-HK", "entity.field.takt_wpf_datasync_role.rolecode", "角色編碼", "Entity", "TaktDataSyncRole.RoleCode"),

        new("en-US", "entity.field.takt_wpf_datasync_role.rolename", "Role name", "Entity", "TaktDataSyncRole.RoleName"),
        new("ja-JP", "entity.field.takt_wpf_datasync_role.rolename", "ロール名", "Entity", "TaktDataSyncRole.RoleName"),
        new("zh-CN", "entity.field.takt_wpf_datasync_role.rolename", "角色名称", "Entity", "TaktDataSyncRole.RoleName"),
        new("zh-HK", "entity.field.takt_wpf_datasync_role.rolename", "角色名稱", "Entity", "TaktDataSyncRole.RoleName"),

        new("en-US", "entity.field.takt_wpf_datasync_role.sortorder", "Sort order", "Entity", "TaktDataSyncRole.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_datasync_role.sortorder", "並び順", "Entity", "TaktDataSyncRole.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_datasync_role.sortorder", "排序号", "Entity", "TaktDataSyncRole.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_datasync_role.sortorder", "排序號", "Entity", "TaktDataSyncRole.SortOrder"),

        new("en-US", "entity.field.takt_wpf_datasync_role.updatedat", "Update time", "Entity", "TaktDataSyncRole.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_role.updatedat", "更新時間", "Entity", "TaktDataSyncRole.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_role.updatedat", "更新时间", "Entity", "TaktDataSyncRole.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_role.updatedat", "更新時間", "Entity", "TaktDataSyncRole.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_role.updatedby", "Updater", "Entity", "TaktDataSyncRole.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_role.updatedby", "更新者", "Entity", "TaktDataSyncRole.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_role.updatedby", "更新人", "Entity", "TaktDataSyncRole.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_role.updatedby", "更新人", "Entity", "TaktDataSyncRole.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_role.updatedipaddr", "Update IP", "Entity", "TaktDataSyncRole.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_role.updatedipaddr", "IPの更新", "Entity", "TaktDataSyncRole.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_role.updatedipaddr", "更新IP", "Entity", "TaktDataSyncRole.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_role.updatedipaddr", "更新IP", "Entity", "TaktDataSyncRole.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_rolemenu.createdat", "Creation Time", "Entity", "TaktDataSyncRoleMenu.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_rolemenu.createdat", "作成時間", "Entity", "TaktDataSyncRoleMenu.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_rolemenu.createdat", "创建时间", "Entity", "TaktDataSyncRoleMenu.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_rolemenu.createdat", "建立時間", "Entity", "TaktDataSyncRoleMenu.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_rolemenu.createdby", "Creator", "Entity", "TaktDataSyncRoleMenu.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_rolemenu.createdby", "作成者", "Entity", "TaktDataSyncRoleMenu.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_rolemenu.createdby", "创建人", "Entity", "TaktDataSyncRoleMenu.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_rolemenu.createdby", "建立人", "Entity", "TaktDataSyncRoleMenu.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_rolemenu.createdipaddr", "Created IP", "Entity", "TaktDataSyncRoleMenu.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_rolemenu.createdipaddr", "作成IP", "Entity", "TaktDataSyncRoleMenu.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_rolemenu.createdipaddr", "创建 IP", "Entity", "TaktDataSyncRoleMenu.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_rolemenu.createdipaddr", "建立 IP", "Entity", "TaktDataSyncRoleMenu.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_rolemenu.deletedat", "Delete time", "Entity", "TaktDataSyncRoleMenu.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_rolemenu.deletedat", "削除日時", "Entity", "TaktDataSyncRoleMenu.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_rolemenu.deletedat", "删除时间", "Entity", "TaktDataSyncRoleMenu.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_rolemenu.deletedat", "刪除時間", "Entity", "TaktDataSyncRoleMenu.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_rolemenu.deletedby", "Deleted by", "Entity", "TaktDataSyncRoleMenu.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_rolemenu.deletedby", "削除者", "Entity", "TaktDataSyncRoleMenu.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_rolemenu.deletedby", "删除人", "Entity", "TaktDataSyncRoleMenu.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_rolemenu.deletedby", "刪除人", "Entity", "TaktDataSyncRoleMenu.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_rolemenu.deletedipaddr", "Delete IP", "Entity", "TaktDataSyncRoleMenu.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_rolemenu.deletedipaddr", "IPを削除する", "Entity", "TaktDataSyncRoleMenu.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_rolemenu.deletedipaddr", "删除IP", "Entity", "TaktDataSyncRoleMenu.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_rolemenu.deletedipaddr", "刪除IP", "Entity", "TaktDataSyncRoleMenu.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_rolemenu.extfield", "Extra field", "Entity", "TaktDataSyncRoleMenu.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_datasync_rolemenu.extfield", "拡張フィールド", "Entity", "TaktDataSyncRoleMenu.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_datasync_rolemenu.extfield", "扩展字段", "Entity", "TaktDataSyncRoleMenu.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_datasync_rolemenu.extfield", "擴展欄位", "Entity", "TaktDataSyncRoleMenu.ExtField"),

        new("en-US", "entity.field.takt_wpf_datasync_rolemenu.id", "Primary key ID", "Entity", "TaktDataSyncRoleMenu.Id"),
        new("ja-JP", "entity.field.takt_wpf_datasync_rolemenu.id", "主キーID", "Entity", "TaktDataSyncRoleMenu.Id"),
        new("zh-CN", "entity.field.takt_wpf_datasync_rolemenu.id", "主键 Id", "Entity", "TaktDataSyncRoleMenu.Id"),
        new("zh-HK", "entity.field.takt_wpf_datasync_rolemenu.id", "主鍵 Id", "Entity", "TaktDataSyncRoleMenu.Id"),

        new("en-US", "entity.field.takt_wpf_datasync_rolemenu.isdeleted", "Deleted", "Entity", "TaktDataSyncRoleMenu.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_datasync_rolemenu.isdeleted", "削除済み", "Entity", "TaktDataSyncRoleMenu.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_datasync_rolemenu.isdeleted", "是否删除", "Entity", "TaktDataSyncRoleMenu.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_datasync_rolemenu.isdeleted", "是否刪除", "Entity", "TaktDataSyncRoleMenu.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_datasync_rolemenu.isgranted", "Granted", "Entity", "TaktDataSyncRoleMenu.IsGranted"),
        new("ja-JP", "entity.field.takt_wpf_datasync_rolemenu.isgranted", "付与済みかどうか", "Entity", "TaktDataSyncRoleMenu.IsGranted"),
        new("zh-CN", "entity.field.takt_wpf_datasync_rolemenu.isgranted", "是否授予", "Entity", "TaktDataSyncRoleMenu.IsGranted"),
        new("zh-HK", "entity.field.takt_wpf_datasync_rolemenu.isgranted", "是否授予", "Entity", "TaktDataSyncRoleMenu.IsGranted"),

        new("en-US", "entity.field.takt_wpf_datasync_rolemenu.menucode", "Menu code", "Entity", "TaktDataSyncRoleMenu.MenuCode"),
        new("ja-JP", "entity.field.takt_wpf_datasync_rolemenu.menucode", "メニューコード", "Entity", "TaktDataSyncRoleMenu.MenuCode"),
        new("zh-CN", "entity.field.takt_wpf_datasync_rolemenu.menucode", "菜单编码", "Entity", "TaktDataSyncRoleMenu.MenuCode"),
        new("zh-HK", "entity.field.takt_wpf_datasync_rolemenu.menucode", "選單編碼", "Entity", "TaktDataSyncRoleMenu.MenuCode"),

        new("en-US", "entity.field.takt_wpf_datasync_rolemenu.remark", "Remark", "Entity", "TaktDataSyncRoleMenu.Remark"),
        new("ja-JP", "entity.field.takt_wpf_datasync_rolemenu.remark", "備考", "Entity", "TaktDataSyncRoleMenu.Remark"),
        new("zh-CN", "entity.field.takt_wpf_datasync_rolemenu.remark", "备注", "Entity", "TaktDataSyncRoleMenu.Remark"),
        new("zh-HK", "entity.field.takt_wpf_datasync_rolemenu.remark", "備註", "Entity", "TaktDataSyncRoleMenu.Remark"),

        new("en-US", "entity.field.takt_wpf_datasync_rolemenu.rolecode", "Role Code", "Entity", "TaktDataSyncRoleMenu.RoleCode"),
        new("ja-JP", "entity.field.takt_wpf_datasync_rolemenu.rolecode", "ロールコード", "Entity", "TaktDataSyncRoleMenu.RoleCode"),
        new("zh-CN", "entity.field.takt_wpf_datasync_rolemenu.rolecode", "角色编码", "Entity", "TaktDataSyncRoleMenu.RoleCode"),
        new("zh-HK", "entity.field.takt_wpf_datasync_rolemenu.rolecode", "角色編碼", "Entity", "TaktDataSyncRoleMenu.RoleCode"),

        new("en-US", "entity.field.takt_wpf_datasync_rolemenu.updatedat", "Update time", "Entity", "TaktDataSyncRoleMenu.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_rolemenu.updatedat", "更新時間", "Entity", "TaktDataSyncRoleMenu.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_rolemenu.updatedat", "更新时间", "Entity", "TaktDataSyncRoleMenu.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_rolemenu.updatedat", "更新時間", "Entity", "TaktDataSyncRoleMenu.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_rolemenu.updatedby", "Updater", "Entity", "TaktDataSyncRoleMenu.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_rolemenu.updatedby", "更新者", "Entity", "TaktDataSyncRoleMenu.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_rolemenu.updatedby", "更新人", "Entity", "TaktDataSyncRoleMenu.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_rolemenu.updatedby", "更新人", "Entity", "TaktDataSyncRoleMenu.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_rolemenu.updatedipaddr", "Update IP", "Entity", "TaktDataSyncRoleMenu.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_rolemenu.updatedipaddr", "IPの更新", "Entity", "TaktDataSyncRoleMenu.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_rolemenu.updatedipaddr", "更新IP", "Entity", "TaktDataSyncRoleMenu.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_rolemenu.updatedipaddr", "更新IP", "Entity", "TaktDataSyncRoleMenu.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_translation.createdat", "Creation Time", "Entity", "TaktDataSyncTranslation.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_translation.createdat", "作成時間", "Entity", "TaktDataSyncTranslation.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_translation.createdat", "创建时间", "Entity", "TaktDataSyncTranslation.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_translation.createdat", "建立時間", "Entity", "TaktDataSyncTranslation.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_translation.createdby", "Creator", "Entity", "TaktDataSyncTranslation.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_translation.createdby", "作成者", "Entity", "TaktDataSyncTranslation.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_translation.createdby", "创建人", "Entity", "TaktDataSyncTranslation.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_translation.createdby", "建立人", "Entity", "TaktDataSyncTranslation.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_translation.createdipaddr", "Created IP", "Entity", "TaktDataSyncTranslation.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_translation.createdipaddr", "作成IP", "Entity", "TaktDataSyncTranslation.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_translation.createdipaddr", "创建 IP", "Entity", "TaktDataSyncTranslation.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_translation.createdipaddr", "建立 IP", "Entity", "TaktDataSyncTranslation.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_translation.deletedat", "Delete time", "Entity", "TaktDataSyncTranslation.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_translation.deletedat", "削除日時", "Entity", "TaktDataSyncTranslation.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_translation.deletedat", "删除时间", "Entity", "TaktDataSyncTranslation.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_translation.deletedat", "刪除時間", "Entity", "TaktDataSyncTranslation.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_translation.deletedby", "Deleted by", "Entity", "TaktDataSyncTranslation.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_translation.deletedby", "削除者", "Entity", "TaktDataSyncTranslation.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_translation.deletedby", "删除人", "Entity", "TaktDataSyncTranslation.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_translation.deletedby", "刪除人", "Entity", "TaktDataSyncTranslation.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_translation.deletedipaddr", "Delete IP", "Entity", "TaktDataSyncTranslation.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_translation.deletedipaddr", "IPを削除する", "Entity", "TaktDataSyncTranslation.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_translation.deletedipaddr", "删除IP", "Entity", "TaktDataSyncTranslation.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_translation.deletedipaddr", "刪除IP", "Entity", "TaktDataSyncTranslation.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_translation.description", "Description", "Entity", "TaktDataSyncTranslation.Description"),
        new("ja-JP", "entity.field.takt_wpf_datasync_translation.description", "説明", "Entity", "TaktDataSyncTranslation.Description"),
        new("zh-CN", "entity.field.takt_wpf_datasync_translation.description", "说明", "Entity", "TaktDataSyncTranslation.Description"),
        new("zh-HK", "entity.field.takt_wpf_datasync_translation.description", "說明", "Entity", "TaktDataSyncTranslation.Description"),

        new("en-US", "entity.field.takt_wpf_datasync_translation.extfield", "Extra field", "Entity", "TaktDataSyncTranslation.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_datasync_translation.extfield", "拡張フィールド", "Entity", "TaktDataSyncTranslation.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_datasync_translation.extfield", "扩展字段", "Entity", "TaktDataSyncTranslation.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_datasync_translation.extfield", "擴展欄位", "Entity", "TaktDataSyncTranslation.ExtField"),

        new("en-US", "entity.field.takt_wpf_datasync_translation.id", "Primary key ID", "Entity", "TaktDataSyncTranslation.Id"),
        new("ja-JP", "entity.field.takt_wpf_datasync_translation.id", "主キーID", "Entity", "TaktDataSyncTranslation.Id"),
        new("zh-CN", "entity.field.takt_wpf_datasync_translation.id", "主键 Id", "Entity", "TaktDataSyncTranslation.Id"),
        new("zh-HK", "entity.field.takt_wpf_datasync_translation.id", "主鍵 Id", "Entity", "TaktDataSyncTranslation.Id"),

        new("en-US", "entity.field.takt_wpf_datasync_translation.isdeleted", "Deleted", "Entity", "TaktDataSyncTranslation.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_datasync_translation.isdeleted", "削除済み", "Entity", "TaktDataSyncTranslation.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_datasync_translation.isdeleted", "是否删除", "Entity", "TaktDataSyncTranslation.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_datasync_translation.isdeleted", "是否刪除", "Entity", "TaktDataSyncTranslation.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_datasync_translation.culturecode", "Culture Code", "Entity", "TaktDataSyncTranslation.CultureCode"),
        new("ja-JP", "entity.field.takt_wpf_datasync_translation.culturecode", "言語コード", "Entity", "TaktDataSyncTranslation.CultureCode"),
        new("zh-CN", "entity.field.takt_wpf_datasync_translation.culturecode", "语言代码", "Entity", "TaktDataSyncTranslation.CultureCode"),
        new("zh-HK", "entity.field.takt_wpf_datasync_translation.culturecode", "語言代碼", "Entity", "TaktDataSyncTranslation.CultureCode"),

        new("en-US", "entity.field.takt_wpf_datasync_translation.module", "Module", "Entity", "TaktDataSyncTranslation.Module"),
        new("ja-JP", "entity.field.takt_wpf_datasync_translation.module", "モジュール", "Entity", "TaktDataSyncTranslation.Module"),
        new("zh-CN", "entity.field.takt_wpf_datasync_translation.module", "模块", "Entity", "TaktDataSyncTranslation.Module"),
        new("zh-HK", "entity.field.takt_wpf_datasync_translation.module", "模組", "Entity", "TaktDataSyncTranslation.Module"),

        new("en-US", "entity.field.takt_wpf_datasync_translation.remark", "Remark", "Entity", "TaktDataSyncTranslation.Remark"),
        new("ja-JP", "entity.field.takt_wpf_datasync_translation.remark", "備考", "Entity", "TaktDataSyncTranslation.Remark"),
        new("zh-CN", "entity.field.takt_wpf_datasync_translation.remark", "备注", "Entity", "TaktDataSyncTranslation.Remark"),
        new("zh-HK", "entity.field.takt_wpf_datasync_translation.remark", "備註", "Entity", "TaktDataSyncTranslation.Remark"),

        new("en-US", "entity.field.takt_wpf_datasync_translation.sortorder", "Sort order", "Entity", "TaktDataSyncTranslation.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_datasync_translation.sortorder", "並び順", "Entity", "TaktDataSyncTranslation.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_datasync_translation.sortorder", "排序号", "Entity", "TaktDataSyncTranslation.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_datasync_translation.sortorder", "排序號", "Entity", "TaktDataSyncTranslation.SortOrder"),

        new("en-US", "entity.field.takt_wpf_datasync_translation.transkey", "Translation Key", "Entity", "TaktDataSyncTranslation.TransKey"),
        new("ja-JP", "entity.field.takt_wpf_datasync_translation.transkey", "翻訳キー", "Entity", "TaktDataSyncTranslation.TransKey"),
        new("zh-CN", "entity.field.takt_wpf_datasync_translation.transkey", "翻译键", "Entity", "TaktDataSyncTranslation.TransKey"),
        new("zh-HK", "entity.field.takt_wpf_datasync_translation.transkey", "翻譯鍵", "Entity", "TaktDataSyncTranslation.TransKey"),

        new("en-US", "entity.field.takt_wpf_datasync_translation.transvalue", "Translation Value", "Entity", "TaktDataSyncTranslation.TransValue"),
        new("ja-JP", "entity.field.takt_wpf_datasync_translation.transvalue", "翻訳値", "Entity", "TaktDataSyncTranslation.TransValue"),
        new("zh-CN", "entity.field.takt_wpf_datasync_translation.transvalue", "翻译值", "Entity", "TaktDataSyncTranslation.TransValue"),
        new("zh-HK", "entity.field.takt_wpf_datasync_translation.transvalue", "翻譯值", "Entity", "TaktDataSyncTranslation.TransValue"),

        new("en-US", "entity.field.takt_wpf_datasync_translation.updatedat", "Update time", "Entity", "TaktDataSyncTranslation.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_translation.updatedat", "更新時間", "Entity", "TaktDataSyncTranslation.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_translation.updatedat", "更新时间", "Entity", "TaktDataSyncTranslation.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_translation.updatedat", "更新時間", "Entity", "TaktDataSyncTranslation.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_translation.updatedby", "Updater", "Entity", "TaktDataSyncTranslation.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_translation.updatedby", "更新者", "Entity", "TaktDataSyncTranslation.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_translation.updatedby", "更新人", "Entity", "TaktDataSyncTranslation.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_translation.updatedby", "更新人", "Entity", "TaktDataSyncTranslation.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_translation.updatedipaddr", "Update IP", "Entity", "TaktDataSyncTranslation.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_translation.updatedipaddr", "IPの更新", "Entity", "TaktDataSyncTranslation.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_translation.updatedipaddr", "更新IP", "Entity", "TaktDataSyncTranslation.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_translation.updatedipaddr", "更新IP", "Entity", "TaktDataSyncTranslation.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_user.avatar", "Avatar", "Entity", "TaktDataSyncUser.Avatar"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.avatar", "アバター", "Entity", "TaktDataSyncUser.Avatar"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.avatar", "头像", "Entity", "TaktDataSyncUser.Avatar"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.avatar", "頭像", "Entity", "TaktDataSyncUser.Avatar"),

        new("en-US", "entity.field.takt_wpf_datasync_user.createdat", "Creation Time", "Entity", "TaktDataSyncUser.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.createdat", "作成時間", "Entity", "TaktDataSyncUser.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.createdat", "创建时间", "Entity", "TaktDataSyncUser.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.createdat", "建立時間", "Entity", "TaktDataSyncUser.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_user.createdby", "Creator", "Entity", "TaktDataSyncUser.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.createdby", "作成者", "Entity", "TaktDataSyncUser.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.createdby", "创建人", "Entity", "TaktDataSyncUser.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.createdby", "建立人", "Entity", "TaktDataSyncUser.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_user.createdipaddr", "Created IP", "Entity", "TaktDataSyncUser.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.createdipaddr", "作成IP", "Entity", "TaktDataSyncUser.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.createdipaddr", "创建 IP", "Entity", "TaktDataSyncUser.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.createdipaddr", "建立 IP", "Entity", "TaktDataSyncUser.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_user.deletedat", "Delete time", "Entity", "TaktDataSyncUser.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.deletedat", "削除日時", "Entity", "TaktDataSyncUser.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.deletedat", "删除时间", "Entity", "TaktDataSyncUser.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.deletedat", "刪除時間", "Entity", "TaktDataSyncUser.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_user.deletedby", "Deleted by", "Entity", "TaktDataSyncUser.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.deletedby", "削除者", "Entity", "TaktDataSyncUser.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.deletedby", "删除人", "Entity", "TaktDataSyncUser.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.deletedby", "刪除人", "Entity", "TaktDataSyncUser.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_user.deletedipaddr", "Delete IP", "Entity", "TaktDataSyncUser.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.deletedipaddr", "IPを削除する", "Entity", "TaktDataSyncUser.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.deletedipaddr", "删除IP", "Entity", "TaktDataSyncUser.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.deletedipaddr", "刪除IP", "Entity", "TaktDataSyncUser.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_user.email", "Email address", "Entity", "TaktDataSyncUser.Email"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.email", "メールアドレス", "Entity", "TaktDataSyncUser.Email"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.email", "邮件地址", "Entity", "TaktDataSyncUser.Email"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.email", "郵件地址", "Entity", "TaktDataSyncUser.Email"),

        new("en-US", "entity.field.takt_wpf_datasync_user.displayname", "Display name", "Entity", "TaktDataSyncUser.DisplayName"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.displayname", "表示名", "Entity", "TaktDataSyncUser.DisplayName"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.displayname", "显示名称", "Entity", "TaktDataSyncUser.DisplayName"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.displayname", "顯示名稱", "Entity", "TaktDataSyncUser.DisplayName"),

        new("en-US", "entity.field.takt_wpf_datasync_user.extfield", "Extra field", "Entity", "TaktDataSyncUser.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.extfield", "拡張フィールド", "Entity", "TaktDataSyncUser.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.extfield", "扩展字段", "Entity", "TaktDataSyncUser.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.extfield", "擴展欄位", "Entity", "TaktDataSyncUser.ExtField"),

        new("en-US", "entity.field.takt_wpf_datasync_user.id", "Primary key ID", "Entity", "TaktDataSyncUser.Id"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.id", "主キーID", "Entity", "TaktDataSyncUser.Id"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.id", "主键 Id", "Entity", "TaktDataSyncUser.Id"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.id", "主鍵 Id", "Entity", "TaktDataSyncUser.Id"),

        new("en-US", "entity.field.takt_wpf_datasync_user.isbuiltin", "Built-in", "Entity", "TaktDataSyncUser.IsBuiltin"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.isbuiltin", "組み込みかどうか", "Entity", "TaktDataSyncUser.IsBuiltin"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.isbuiltin", "是否内置", "Entity", "TaktDataSyncUser.IsBuiltin"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.isbuiltin", "是否內置", "Entity", "TaktDataSyncUser.IsBuiltin"),

        new("en-US", "entity.field.takt_wpf_datasync_user.isdeleted", "Deleted", "Entity", "TaktDataSyncUser.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.isdeleted", "削除済み", "Entity", "TaktDataSyncUser.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.isdeleted", "是否删除", "Entity", "TaktDataSyncUser.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.isdeleted", "是否刪除", "Entity", "TaktDataSyncUser.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_datasync_user.isenabled", "Enabled", "Entity", "TaktDataSyncUser.IsEnabled"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.isenabled", "有効かどうか", "Entity", "TaktDataSyncUser.IsEnabled"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.isenabled", "是否启用", "Entity", "TaktDataSyncUser.IsEnabled"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.isenabled", "是否啟用", "Entity", "TaktDataSyncUser.IsEnabled"),

        new("en-US", "entity.field.takt_wpf_datasync_user.passwordhash", "Password hash", "Entity", "TaktDataSyncUser.PasswordHash"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.passwordhash", "パスワードハッシュ", "Entity", "TaktDataSyncUser.PasswordHash"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.passwordhash", "密码哈希", "Entity", "TaktDataSyncUser.PasswordHash"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.passwordhash", "密碼雜湊", "Entity", "TaktDataSyncUser.PasswordHash"),

        new("en-US", "entity.field.takt_wpf_datasync_user.remark", "Remark", "Entity", "TaktDataSyncUser.Remark"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.remark", "備考", "Entity", "TaktDataSyncUser.Remark"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.remark", "备注", "Entity", "TaktDataSyncUser.Remark"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.remark", "備註", "Entity", "TaktDataSyncUser.Remark"),

        new("en-US", "entity.field.takt_wpf_datasync_user.sortorder", "Sort order", "Entity", "TaktDataSyncUser.SortOrder"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.sortorder", "並び順", "Entity", "TaktDataSyncUser.SortOrder"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.sortorder", "排序号", "Entity", "TaktDataSyncUser.SortOrder"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.sortorder", "排序號", "Entity", "TaktDataSyncUser.SortOrder"),

        new("en-US", "entity.field.takt_wpf_datasync_user.updatedat", "Update time", "Entity", "TaktDataSyncUser.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.updatedat", "更新時間", "Entity", "TaktDataSyncUser.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.updatedat", "更新时间", "Entity", "TaktDataSyncUser.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.updatedat", "更新時間", "Entity", "TaktDataSyncUser.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_user.updatedby", "Updater", "Entity", "TaktDataSyncUser.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.updatedby", "更新者", "Entity", "TaktDataSyncUser.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.updatedby", "更新人", "Entity", "TaktDataSyncUser.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.updatedby", "更新人", "Entity", "TaktDataSyncUser.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_user.updatedipaddr", "Update IP", "Entity", "TaktDataSyncUser.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.updatedipaddr", "IPの更新", "Entity", "TaktDataSyncUser.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.updatedipaddr", "更新IP", "Entity", "TaktDataSyncUser.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.updatedipaddr", "更新IP", "Entity", "TaktDataSyncUser.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_user.username", "User name", "Entity", "TaktDataSyncUser.UserName"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.username", "ユーザー名", "Entity", "TaktDataSyncUser.UserName"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.username", "用户名", "Entity", "TaktDataSyncUser.UserName"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.username", "用戶名稱", "Entity", "TaktDataSyncUser.UserName"),

        new("en-US", "entity.field.takt_wpf_datasync_user.usertype", "User type", "Entity", "TaktDataSyncUser.UserType"),
        new("ja-JP", "entity.field.takt_wpf_datasync_user.usertype", "ユーザータイプ", "Entity", "TaktDataSyncUser.UserType"),
        new("zh-CN", "entity.field.takt_wpf_datasync_user.usertype", "用户类型", "Entity", "TaktDataSyncUser.UserType"),
        new("zh-HK", "entity.field.takt_wpf_datasync_user.usertype", "用戶類型", "Entity", "TaktDataSyncUser.UserType"),

        new("en-US", "entity.field.takt_wpf_datasync_userrole.createdat", "Creation Time", "Entity", "TaktDataSyncUserRole.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_userrole.createdat", "作成時間", "Entity", "TaktDataSyncUserRole.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_userrole.createdat", "创建时间", "Entity", "TaktDataSyncUserRole.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_userrole.createdat", "建立時間", "Entity", "TaktDataSyncUserRole.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_userrole.createdby", "Creator", "Entity", "TaktDataSyncUserRole.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_userrole.createdby", "作成者", "Entity", "TaktDataSyncUserRole.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_userrole.createdby", "创建人", "Entity", "TaktDataSyncUserRole.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_userrole.createdby", "建立人", "Entity", "TaktDataSyncUserRole.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_userrole.createdipaddr", "Created IP", "Entity", "TaktDataSyncUserRole.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_userrole.createdipaddr", "作成IP", "Entity", "TaktDataSyncUserRole.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_userrole.createdipaddr", "创建 IP", "Entity", "TaktDataSyncUserRole.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_userrole.createdipaddr", "建立 IP", "Entity", "TaktDataSyncUserRole.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_userrole.deletedat", "Delete time", "Entity", "TaktDataSyncUserRole.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_userrole.deletedat", "削除日時", "Entity", "TaktDataSyncUserRole.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_userrole.deletedat", "删除时间", "Entity", "TaktDataSyncUserRole.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_userrole.deletedat", "刪除時間", "Entity", "TaktDataSyncUserRole.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_userrole.deletedby", "Deleted by", "Entity", "TaktDataSyncUserRole.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_userrole.deletedby", "削除者", "Entity", "TaktDataSyncUserRole.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_userrole.deletedby", "删除人", "Entity", "TaktDataSyncUserRole.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_userrole.deletedby", "刪除人", "Entity", "TaktDataSyncUserRole.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_userrole.deletedipaddr", "Delete IP", "Entity", "TaktDataSyncUserRole.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_userrole.deletedipaddr", "IPを削除する", "Entity", "TaktDataSyncUserRole.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_userrole.deletedipaddr", "删除IP", "Entity", "TaktDataSyncUserRole.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_userrole.deletedipaddr", "刪除IP", "Entity", "TaktDataSyncUserRole.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_userrole.extfield", "Extra field", "Entity", "TaktDataSyncUserRole.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_datasync_userrole.extfield", "拡張フィールド", "Entity", "TaktDataSyncUserRole.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_datasync_userrole.extfield", "扩展字段", "Entity", "TaktDataSyncUserRole.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_datasync_userrole.extfield", "擴展欄位", "Entity", "TaktDataSyncUserRole.ExtField"),

        new("en-US", "entity.field.takt_wpf_datasync_userrole.id", "Primary key ID", "Entity", "TaktDataSyncUserRole.Id"),
        new("ja-JP", "entity.field.takt_wpf_datasync_userrole.id", "主キーID", "Entity", "TaktDataSyncUserRole.Id"),
        new("zh-CN", "entity.field.takt_wpf_datasync_userrole.id", "主键 Id", "Entity", "TaktDataSyncUserRole.Id"),
        new("zh-HK", "entity.field.takt_wpf_datasync_userrole.id", "主鍵 Id", "Entity", "TaktDataSyncUserRole.Id"),

        new("en-US", "entity.field.takt_wpf_datasync_userrole.isdeleted", "Deleted", "Entity", "TaktDataSyncUserRole.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_datasync_userrole.isdeleted", "削除済み", "Entity", "TaktDataSyncUserRole.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_datasync_userrole.isdeleted", "是否删除", "Entity", "TaktDataSyncUserRole.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_datasync_userrole.isdeleted", "是否刪除", "Entity", "TaktDataSyncUserRole.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_datasync_userrole.remark", "Remark", "Entity", "TaktDataSyncUserRole.Remark"),
        new("ja-JP", "entity.field.takt_wpf_datasync_userrole.remark", "備考", "Entity", "TaktDataSyncUserRole.Remark"),
        new("zh-CN", "entity.field.takt_wpf_datasync_userrole.remark", "备注", "Entity", "TaktDataSyncUserRole.Remark"),
        new("zh-HK", "entity.field.takt_wpf_datasync_userrole.remark", "備註", "Entity", "TaktDataSyncUserRole.Remark"),

        new("en-US", "entity.field.takt_wpf_datasync_userrole.rolecode", "Role Code", "Entity", "TaktDataSyncUserRole.RoleCode"),
        new("ja-JP", "entity.field.takt_wpf_datasync_userrole.rolecode", "ロールコード", "Entity", "TaktDataSyncUserRole.RoleCode"),
        new("zh-CN", "entity.field.takt_wpf_datasync_userrole.rolecode", "角色编码", "Entity", "TaktDataSyncUserRole.RoleCode"),
        new("zh-HK", "entity.field.takt_wpf_datasync_userrole.rolecode", "角色編碼", "Entity", "TaktDataSyncUserRole.RoleCode"),

        new("en-US", "entity.field.takt_wpf_datasync_userrole.updatedat", "Update time", "Entity", "TaktDataSyncUserRole.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_userrole.updatedat", "更新時間", "Entity", "TaktDataSyncUserRole.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_userrole.updatedat", "更新时间", "Entity", "TaktDataSyncUserRole.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_userrole.updatedat", "更新時間", "Entity", "TaktDataSyncUserRole.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_userrole.updatedby", "Updater", "Entity", "TaktDataSyncUserRole.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_userrole.updatedby", "更新者", "Entity", "TaktDataSyncUserRole.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_userrole.updatedby", "更新人", "Entity", "TaktDataSyncUserRole.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_userrole.updatedby", "更新人", "Entity", "TaktDataSyncUserRole.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_userrole.updatedipaddr", "Update IP", "Entity", "TaktDataSyncUserRole.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_userrole.updatedipaddr", "IPの更新", "Entity", "TaktDataSyncUserRole.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_userrole.updatedipaddr", "更新IP", "Entity", "TaktDataSyncUserRole.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_userrole.updatedipaddr", "更新IP", "Entity", "TaktDataSyncUserRole.UpdatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_userrole.username", "User name", "Entity", "TaktDataSyncUserRole.UserName"),
        new("ja-JP", "entity.field.takt_wpf_datasync_userrole.username", "ユーザー名", "Entity", "TaktDataSyncUserRole.UserName"),
        new("zh-CN", "entity.field.takt_wpf_datasync_userrole.username", "用户名", "Entity", "TaktDataSyncUserRole.UserName"),
        new("zh-HK", "entity.field.takt_wpf_datasync_userrole.username", "用戶名稱", "Entity", "TaktDataSyncUserRole.UserName"),

        new("en-US", "entity.role.enduser", "End user", "User", "角色用户"),
        new("ja-JP", "entity.role.enduser", "エンドユーザー", "User", "角色用户"),
        new("zh-CN", "entity.role.enduser", "终端用户", "User", "角色用户"),
        new("zh-HK", "entity.role.enduser", "終端用戶", "User", "角色用户"),

        new("en-US", "entity.role.guest", "Guest user", "User", "角色用户"),
        new("ja-JP", "entity.role.guest", "ゲストユーザー", "User", "角色用户"),
        new("zh-CN", "entity.role.guest", "来宾用户", "User", "角色用户"),
        new("zh-HK", "entity.role.guest", "來賓用戶", "User", "角色用户"),

        new("en-US", "entity.role.super", "Super user", "User", "角色用户"),
        new("ja-JP", "entity.role.super", "スーパーユーザー", "User", "角色用户"),
        new("zh-CN", "entity.role.super", "超级用户", "User", "角色用户"),
        new("zh-HK", "entity.role.super", "超級用戶", "User", "角色用户"),




        new("en-US", "entity.table.takt_wpf_datasync_culture", "Culture Information Table", "Entity", "TaktDataSyncCulture"),
        new("ja-JP", "entity.table.takt_wpf_datasync_culture", "言語情報表", "Entity", "TaktDataSyncCulture"),
        new("zh-CN", "entity.table.takt_wpf_datasync_culture", "语言信息表", "Entity", "TaktDataSyncCulture"),
        new("zh-HK", "entity.table.takt_wpf_datasync_culture", "語言資訊表", "Entity", "TaktDataSyncCulture"),

        new("en-US", "entity.table.takt_wpf_datasync_operlog", "Operation log table", "Entity", "TaktDataSyncOperLog"),
        new("ja-JP", "entity.table.takt_wpf_datasync_operlog", "操作ログテーブル", "Entity", "TaktDataSyncOperLog"),
        new("zh-CN", "entity.table.takt_wpf_datasync_operlog", "操作日志表", "Entity", "TaktDataSyncOperLog"),
        new("zh-HK", "entity.table.takt_wpf_datasync_operlog", "操作日誌表", "Entity", "TaktDataSyncOperLog"),

        new("en-US", "entity.table.takt_wpf_datasync_menu", "Menu information table", "Entity", "TaktDataSyncMenu"),
        new("ja-JP", "entity.table.takt_wpf_datasync_menu", "メニュー情報表", "Entity", "TaktDataSyncMenu"),
        new("zh-CN", "entity.table.takt_wpf_datasync_menu", "系统菜单表", "Entity", "TaktDataSyncMenu"),
        new("zh-HK", "entity.table.takt_wpf_datasync_menu", "系統選單表", "Entity", "TaktDataSyncMenu"),

        new("en-US", "entity.table.takt_wpf_datasync_role", "Role information table", "Entity", "TaktDataSyncRole"),
        new("ja-JP", "entity.table.takt_wpf_datasync_role", "ロール情報テーブル", "Entity", "TaktDataSyncRole"),
        new("zh-CN", "entity.table.takt_wpf_datasync_role", "系统角色表", "Entity", "TaktDataSyncRole"),
        new("zh-HK", "entity.table.takt_wpf_datasync_role", "系統角色表", "Entity", "TaktDataSyncRole"),

        new("en-US", "entity.table.takt_wpf_datasync_rolemenu", "Role Menus table", "Entity", "TaktDataSyncRoleMenu"),
        new("ja-JP", "entity.table.takt_wpf_datasync_rolemenu", "ロールメニュー表", "Entity", "TaktDataSyncRoleMenu"),
        new("zh-CN", "entity.table.takt_wpf_datasync_rolemenu", "角色菜单表", "Entity", "TaktDataSyncRoleMenu"),
        new("zh-HK", "entity.table.takt_wpf_datasync_rolemenu", "角色選單表", "Entity", "TaktDataSyncRoleMenu"),

        new("en-US", "entity.table.takt_wpf_datasync_translation", "Translation information table", "Entity", "TaktDataSyncTranslation"),
        new("ja-JP", "entity.table.takt_wpf_datasync_translation", "翻訳情報テーブル", "Entity", "TaktDataSyncTranslation"),
        new("zh-CN", "entity.table.takt_wpf_datasync_translation", "翻译信息表", "Entity", "TaktDataSyncTranslation"),
        new("zh-HK", "entity.table.takt_wpf_datasync_translation", "翻譯資訊表", "Entity", "TaktDataSyncTranslation"),

        new("en-US", "entity.table.takt_wpf_datasync_user", "User information table", "Entity", "TaktDataSyncUser"),
        new("ja-JP", "entity.table.takt_wpf_datasync_user", "ユーザー情報表", "Entity", "TaktDataSyncUser"),
        new("zh-CN", "entity.table.takt_wpf_datasync_user", "系统用户表", "Entity", "TaktDataSyncUser"),
        new("zh-HK", "entity.table.takt_wpf_datasync_user", "系統用戶表", "Entity", "TaktDataSyncUser"),

        new("en-US", "entity.table.takt_wpf_datasync_userrole", "User Roles table", "Entity", "TaktDataSyncUserRole"),
        new("ja-JP", "entity.table.takt_wpf_datasync_userrole", "ユーザーロールテーブル", "Entity", "TaktDataSyncUserRole"),
        new("zh-CN", "entity.table.takt_wpf_datasync_userrole", "用户角色表", "Entity", "TaktDataSyncUserRole"),
        new("zh-HK", "entity.table.takt_wpf_datasync_userrole", "用戶角色表", "Entity", "TaktDataSyncUserRole"),

        new("en-US", "entity.user.100313", "100313", "User", "用户显示名称"),
        new("ja-JP", "entity.user.100313", "100313", "User", "用户显示名称"),
        new("zh-CN", "entity.user.100313", "100313", "User", "用户显示名称"),
        new("zh-HK", "entity.user.100313", "100313", "User", "用户显示名称"),

        new("en-US", "entity.user.100315", "100315", "User", "用户显示名称"),
        new("ja-JP", "entity.user.100315", "100315", "User", "用户显示名称"),
        new("zh-CN", "entity.user.100315", "100315", "User", "用户显示名称"),
        new("zh-HK", "entity.user.100315", "100315", "User", "用户显示名称"),

        new("en-US", "entity.user.admin", "Administrator", "User", "用户显示名称"),
        new("ja-JP", "entity.user.admin", "管理者", "User", "用户显示名称"),
        new("zh-CN", "entity.user.admin", "管理员", "User", "用户显示名称"),
        new("zh-HK", "entity.user.admin", "管理員", "User", "用户显示名称"),

        new("en-US", "entity.user.guest", "Guest user", "User", "用户显示名称"),
        new("ja-JP", "entity.user.guest", "ゲストユーザー", "User", "用户显示名称"),
        new("zh-CN", "entity.user.guest", "来宾用户", "User", "用户显示名称"),
        new("zh-HK", "entity.user.guest", "來賓用戶", "User", "用户显示名称"),

        new("en-US", "culture.name.en_us", "English", "Culture", "语言名称"),
        new("ja-JP", "culture.name.en_us", "英語", "Culture", "语言名称"),
        new("zh-CN", "culture.name.en_us", "英语", "Culture", "语言名称"),
        new("zh-HK", "culture.name.en_us", "英語", "Culture", "语言名称"),

        new("en-US", "culture.name.ja_jp", "Japanese", "Culture", "语言名称"),
        new("ja-JP", "culture.name.ja_jp", "日本語", "Culture", "语言名称"),
        new("zh-CN", "culture.name.ja_jp", "日语", "Culture", "语言名称"),
        new("zh-HK", "culture.name.ja_jp", "日語", "Culture", "语言名称"),

        new("en-US", "culture.name.zh_cn", "Simplified Chinese", "Culture", "语言名称"),
        new("ja-JP", "culture.name.zh_cn", "簡体字中国語", "Culture", "语言名称"),
        new("zh-CN", "culture.name.zh_cn", "简体中文", "Culture", "语言名称"),
        new("zh-HK", "culture.name.zh_cn", "簡體中文", "Culture", "语言名称"),

        new("en-US", "culture.name.zh_hk", "Traditional Chinese", "Culture", "语言名称"),
        new("ja-JP", "culture.name.zh_hk", "繁体字中国語", "Culture", "语言名称"),
        new("zh-CN", "culture.name.zh_hk", "繁体中文", "Culture", "语言名称"),
        new("zh-HK", "culture.name.zh_hk", "繁體中文", "Culture", "语言名称"),

        new("en-US", "entity.table.takt_wpf_datasync_script", "SQL script", "Entity", "TaktDataSyncScript"),
        new("ja-JP", "entity.table.takt_wpf_datasync_script", "SQL スクリプト", "Entity", "TaktDataSyncScript"),
        new("zh-CN", "entity.table.takt_wpf_datasync_script", "SQL 脚本", "Entity", "TaktDataSyncScript"),
        new("zh-HK", "entity.table.takt_wpf_datasync_script", "SQL 腳本", "Entity", "TaktDataSyncScript"),

        new("en-US", "entity.table.takt_wpf_datasync_scriptlog", "Script log table", "Entity", "TaktDataSyncScriptLog"),
        new("ja-JP", "entity.table.takt_wpf_datasync_scriptlog", "スクリプトログテーブル", "Entity", "TaktDataSyncScriptLog"),
        new("zh-CN", "entity.table.takt_wpf_datasync_scriptlog", "脚本日志表", "Entity", "TaktDataSyncScriptLog"),
        new("zh-HK", "entity.table.takt_wpf_datasync_scriptlog", "腳本日誌表", "Entity", "TaktDataSyncScriptLog"),

        new("en-US", "dict.currency.usd", "USD - US dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.usd", "USD - 米ドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.usd", "USD - 美元", "Dict", "货币"),
        new("zh-HK", "dict.currency.usd", "USD - 美元", "Dict", "货币"),

        new("en-US", "dict.currency.cny", "CNY - Chinese yuan", "Dict", "货币"),
        new("ja-JP", "dict.currency.cny", "CNY - 人民元", "Dict", "货币"),
        new("zh-CN", "dict.currency.cny", "CNY - 人民币", "Dict", "货币"),
        new("zh-HK", "dict.currency.cny", "CNY - 人民幣", "Dict", "货币"),

        new("en-US", "dict.currency.jpy", "JPY - Japanese yen", "Dict", "货币"),
        new("ja-JP", "dict.currency.jpy", "JPY - 日本円", "Dict", "货币"),
        new("zh-CN", "dict.currency.jpy", "JPY - 日元", "Dict", "货币"),
        new("zh-HK", "dict.currency.jpy", "JPY - 日圓", "Dict", "货币"),

        new("en-US", "dict.currency.hkd", "HKD - Hong Kong dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.hkd", "HKD - 香港ドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.hkd", "HKD - 港元", "Dict", "货币"),
        new("zh-HK", "dict.currency.hkd", "HKD - 港元", "Dict", "货币"),

        new("en-US", "dict.currency.eur", "EUR - Euro", "Dict", "货币"),
        new("ja-JP", "dict.currency.eur", "EUR - ユーロ", "Dict", "货币"),
        new("zh-CN", "dict.currency.eur", "EUR - 欧元", "Dict", "货币"),
        new("zh-HK", "dict.currency.eur", "EUR - 歐元", "Dict", "货币"),

        new("en-US", "dict.currency.gbp", "GBP - British pound", "Dict", "货币"),
        new("ja-JP", "dict.currency.gbp", "GBP - 英ポンド", "Dict", "货币"),
        new("zh-CN", "dict.currency.gbp", "GBP - 英镑", "Dict", "货币"),
        new("zh-HK", "dict.currency.gbp", "GBP - 英鎊", "Dict", "货币"),

        new("en-US", "dict.currency.twd", "TWD - New Taiwan dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.twd", "TWD - 新台湾ドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.twd", "TWD - 新台币", "Dict", "货币"),
        new("zh-HK", "dict.currency.twd", "TWD - 新台幣", "Dict", "货币"),

        new("en-US", "dict.currency.mop", "MOP - Macanese pataca", "Dict", "货币"),
        new("ja-JP", "dict.currency.mop", "MOP - マカオ・パタカ", "Dict", "货币"),
        new("zh-CN", "dict.currency.mop", "MOP - 澳门元", "Dict", "货币"),
        new("zh-HK", "dict.currency.mop", "MOP - 澳門元", "Dict", "货币"),

        new("en-US", "dict.currency.krw", "KRW - South Korean won", "Dict", "货币"),
        new("ja-JP", "dict.currency.krw", "KRW - 韓国ウォン", "Dict", "货币"),
        new("zh-CN", "dict.currency.krw", "KRW - 韩元", "Dict", "货币"),
        new("zh-HK", "dict.currency.krw", "KRW - 韓圜", "Dict", "货币"),

        new("en-US", "dict.currency.sgd", "SGD - Singapore dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.sgd", "SGD - シンガポールドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.sgd", "SGD - 新加坡元", "Dict", "货币"),
        new("zh-HK", "dict.currency.sgd", "SGD - 新加坡元", "Dict", "货币"),

        new("en-US", "dict.currency.thb", "THB - Thai baht", "Dict", "货币"),
        new("ja-JP", "dict.currency.thb", "THB - タイバーツ", "Dict", "货币"),
        new("zh-CN", "dict.currency.thb", "THB - 泰铢", "Dict", "货币"),
        new("zh-HK", "dict.currency.thb", "THB - 泰銖", "Dict", "货币"),

        new("en-US", "dict.currency.myr", "MYR - Malaysian ringgit", "Dict", "货币"),
        new("ja-JP", "dict.currency.myr", "MYR - マレーシアリンギット", "Dict", "货币"),
        new("zh-CN", "dict.currency.myr", "MYR - 马来西亚林吉特", "Dict", "货币"),
        new("zh-HK", "dict.currency.myr", "MYR - 馬來西亞令吉", "Dict", "货币"),

        new("en-US", "dict.currency.vnd", "VND - Vietnamese dong", "Dict", "货币"),
        new("ja-JP", "dict.currency.vnd", "VND - ベトナムドン", "Dict", "货币"),
        new("zh-CN", "dict.currency.vnd", "VND - 越南盾", "Dict", "货币"),
        new("zh-HK", "dict.currency.vnd", "VND - 越南盾", "Dict", "货币"),

        new("en-US", "dict.currency.idr", "IDR - Indonesian rupiah", "Dict", "货币"),
        new("ja-JP", "dict.currency.idr", "IDR - インドネシアルピア", "Dict", "货币"),
        new("zh-CN", "dict.currency.idr", "IDR - 印尼盾", "Dict", "货币"),
        new("zh-HK", "dict.currency.idr", "IDR - 印尼盾", "Dict", "货币"),

        new("en-US", "dict.currency.php", "PHP - Philippine peso", "Dict", "货币"),
        new("ja-JP", "dict.currency.php", "PHP - フィリピンペソ", "Dict", "货币"),
        new("zh-CN", "dict.currency.php", "PHP - 菲律宾比索", "Dict", "货币"),
        new("zh-HK", "dict.currency.php", "PHP - 菲律賓披索", "Dict", "货币"),

        new("en-US", "dict.currency.inr", "INR - Indian rupee", "Dict", "货币"),
        new("ja-JP", "dict.currency.inr", "INR - インドルピー", "Dict", "货币"),
        new("zh-CN", "dict.currency.inr", "INR - 印度卢比", "Dict", "货币"),
        new("zh-HK", "dict.currency.inr", "INR - 印度盧比", "Dict", "货币"),

        new("en-US", "dict.currency.aud", "AUD - Australian dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.aud", "AUD - 豪ドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.aud", "AUD - 澳元", "Dict", "货币"),
        new("zh-HK", "dict.currency.aud", "AUD - 澳元", "Dict", "货币"),

        new("en-US", "dict.currency.cad", "CAD - Canadian dollar", "Dict", "货币"),
        new("ja-JP", "dict.currency.cad", "CAD - カナダドル", "Dict", "货币"),
        new("zh-CN", "dict.currency.cad", "CAD - 加元", "Dict", "货币"),
        new("zh-HK", "dict.currency.cad", "CAD - 加元", "Dict", "货币"),

        new("en-US", "dict.currency.chf", "CHF - Swiss franc", "Dict", "货币"),
        new("ja-JP", "dict.currency.chf", "CHF - スイスフラン", "Dict", "货币"),
        new("zh-CN", "dict.currency.chf", "CHF - 瑞士法郎", "Dict", "货币"),
        new("zh-HK", "dict.currency.chf", "CHF - 瑞士法郎", "Dict", "货币"),

        new("en-US", "dict.calendar.gregorian", "Gregorian calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.gregorian", "グレゴリオ暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.gregorian", "公历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.gregorian", "公曆", "Dict", "历法"),

        new("en-US", "dict.calendar.japanese", "Japanese calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.japanese", "和暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.japanese", "日本和历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.japanese", "日本和曆", "Dict", "历法"),

        new("en-US", "dict.calendar.korean", "Korean calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.korean", "檀君紀元", "Dict", "历法"),
        new("zh-CN", "dict.calendar.korean", "韩国檀君纪年", "Dict", "历法"),
        new("zh-HK", "dict.calendar.korean", "韓國檀君紀年", "Dict", "历法"),

        new("en-US", "dict.calendar.thaibuddhist", "Thai Buddhist calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.thaibuddhist", "タイ仏暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.thaibuddhist", "泰国佛历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.thaibuddhist", "泰國佛曆", "Dict", "历法"),

        new("en-US", "dict.calendar.hijri", "Hijri calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.hijri", "ヒジュラ暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.hijri", "伊斯兰历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.hijri", "伊斯蘭曆", "Dict", "历法"),

        new("en-US", "dict.calendar.umalqura", "Umm al-Qura calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.umalqura", "ウンム・アル＝クラー暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.umalqura", "乌姆库拉历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.umalqura", "烏姆庫拉曆", "Dict", "历法"),

        new("en-US", "dict.calendar.persian", "Persian calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.persian", "ペルシャ暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.persian", "波斯历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.persian", "波斯曆", "Dict", "历法"),

        new("en-US", "dict.calendar.hebrew", "Hebrew calendar", "Dict", "历法"),
        new("ja-JP", "dict.calendar.hebrew", "ヘブライ暦", "Dict", "历法"),
        new("zh-CN", "dict.calendar.hebrew", "希伯来历", "Dict", "历法"),
        new("zh-HK", "dict.calendar.hebrew", "希伯來曆", "Dict", "历法"),

        new("en-US", "dict.transmodule.frontend", "Frontend - Frontend", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.frontend", "Frontend - フロントエンド", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.frontend", "Frontend - 前端", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.frontend", "Frontend - 前端", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.ui", "Ui - UI text", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.ui", "Ui - 画面文言", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.ui", "Ui - 界面文案", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.ui", "Ui - 介面文案", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.entity", "Entity - Entities and fields", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.entity", "Entity - エンティティと項目", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.entity", "Entity - 实体与字段", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.entity", "Entity - 實體與欄位", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.dict", "Dict - Dictionary data", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.dict", "Dict - 辞書データ", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.dict", "Dict - 字典数据", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.dict", "Dict - 字典資料", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.user", "User - Roles and users", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.user", "User - ロールとユーザー", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.user", "User - 角色与用户", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.user", "User - 角色與用戶", "Dict", "翻译模块"),

        new("en-US", "dict.transmodule.culture", "Culture - Culture names", "Dict", "翻译模块"),
        new("ja-JP", "dict.transmodule.culture", "Culture - 言語名", "Dict", "翻译模块"),
        new("zh-CN", "dict.transmodule.culture", "Culture - 语言名称", "Dict", "翻译模块"),
        new("zh-HK", "dict.transmodule.culture", "Culture - 語言名稱", "Dict", "翻译模块"),

    ];

    /// <summary>
    /// 生成实体翻译种子。
    /// </summary>
    /// <param name="startSort">
    /// 起始排序号。
    /// </param>
    /// <returns>
    /// 四语言翻译行。
    /// </returns>
    public static IReadOnlyList<TaktDataSyncTranslation> Rows(int startSort)
    {
        var rows = new List<TaktDataSyncTranslation>();
        var sort = startSort;
        foreach (var item in Texts)
            rows.Add(Row(item.CultureCode, item.Key, item.Value, item.Module, item.Description, sort++));

        return rows;
    }

    /// <summary>
    /// 构造一条翻译种子。
    /// </summary>
    /// <param name="cultureCode">
    /// 语言代码。
    /// </param>
    /// <param name="transKey">
    /// 翻译键。
    /// </param>
    /// <param name="transValue">
    /// 翻译值。
    /// </param>
    /// <param name="module">
    /// 模块。
    /// </param>
    /// <param name="description">
    /// 说明。
    /// </param>
    /// <param name="sortOrder">
    /// 排序号。
    /// </param>
    /// <returns>
    /// 翻译实体行。
    /// </returns>
    private static TaktDataSyncTranslation Row(
        string cultureCode,
        string transKey,
        string transValue,
        string module,
        string description,
        int sortOrder) =>
        new()
        {
            CultureCode = cultureCode,
            TransKey = transKey,
            TransValue = transValue,
            Module = module,
            Description = description,
            SortOrder = sortOrder
        };
}

/// <summary>
/// 一条实体翻译种子。
/// </summary>
/// <param name="CultureCode">
/// 语言代码。
/// </param>
/// <param name="Key">
/// 翻译键。
/// </param>
/// <param name="Value">
/// 译文。
/// </param>
/// <param name="Module">
/// 模块。
/// </param>
/// <param name="Description">
/// 说明。
/// </param>
internal readonly record struct TaktEntityText(string CultureCode, string Key, string Value, string Module, string Description);

