// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Infrastructure.Db
// 文件名称：TaktDbContext.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：MSSQL SqlSugar 连接管理与 CodeFirst。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using Takt.Models.Common;
using Takt.Models.Helpers;
using Serilog;
using SqlSugar;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Security;

using Takt.Models.Repositories;

using Takt.Models.Options;
namespace Takt.Infrastructure.Db;

/// <summary>
/// MSSQL 上下文。
/// </summary>
/// <remarks>
/// CodeFirst 只建 Auth 目录中的 Takt_Wpf_DataSync 表，含脚本表 Takt_Wpf_DataSync_Script 与执行日志表 Takt_Wpf_DataSync_RunLog。
/// 用户脚本按原文执行，不改写业务库表结构。
/// </remarks>
public sealed class TaktDbContext : ITaktDbContext, IDisposable
{
    /// <summary>
    /// CodeFirst 允许建表的实体。
    /// </summary>
    /// <remarks>
    /// 由 Auth 目录自动扫描得到。
    /// </remarks>
    private static readonly Type[] CodeFirstEntityTypes = TaktAuthEntities.Types;

    private readonly TaktDbOptions _dbOptions;
    private readonly object _clientGate = new();
    private SqlSugarScope? _client;

    /// <summary>
    /// 延迟创建的 SqlSugar 客户端。
    /// </summary>
    private SqlSugarScope _db
    {
        get
        {
            if (_client is not null)
                return _client;
            lock (_clientGate)
            {
                if (_client is null)
                {
                    if (TaktStringHelper.IsNullOrWhiteSpace(_dbOptions.ConnectionString))
                        throw new InvalidOperationException("数据库连接字符串不能为空。");
                    _client = TaktSqlSugarFactory.Create(_dbOptions.ConnectionString, _dbOptions.DbType);
                }

                return _client;
            }
        }
    }

    /// <summary>
    /// 已完成表结构补齐的连接串。
    /// </summary>
    private static readonly HashSet<string> ReadySchemas = new(StringComparer.Ordinal);

    /// <summary>
    /// 表结构补齐缓存锁。
    /// </summary>
    private static readonly object SchemaGate = new();

    /// <summary>
    /// 当前连接串。
    /// </summary>
    public string ConnectionString => _dbOptions.ConnectionString;

    /// <summary>
    /// SqlSugar 客户端。
    /// </summary>
    public ISqlSugarClient Client => _db;

    /// <summary>
    /// 测试连接。
    /// </summary>
    /// <returns>
    /// 连接可用时为 true。
    /// </returns>
    public bool TestConnection()
    {
        return _db.Ado.Connection.State == System.Data.ConnectionState.Open
               || TryOpenQuiet();
    }

    /// <summary>
    /// 尝试打开连接并立即关闭，用于连通性探测。
    /// </summary>
    /// <returns>
    /// 是否可连通。
    /// </returns>
    private bool TryOpenQuiet()
    {
        try
        {
            _db.Ado.Open();
            return true;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "数据库连通性探测失败");
            return false;
        }
        finally
        {
            try
            {
                _db.Ado.Close();
            }
            catch (Exception ex)
            {
                Log.Debug(ex, "关闭探测连接时忽略");
            }
        }
    }

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="dbOptions">
    /// 数据库配置，含当前连接串与 Database:DbType。
    /// </param>
    public TaktDbContext(TaktDbOptions dbOptions)
    {
        _dbOptions = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
    }

    /// <summary>
    /// InitDb 为 true 时创建数据库（若不存在），并初始化 Takt_Wpf_DataSync 与两张日志表。
    /// </summary>
    /// <param name="enabled">
    /// 是否执行 InitDb。
    /// </param>
    public void InitDb(bool enabled)
    {
        if (IsSchemaReady("init"))
            return;

        Log.Information("InitDb 开始 Enabled={Enabled}", enabled);
        EnsureCodeFirstWhitelist(CodeFirstEntityTypes);
        if (!enabled)
        {
            Log.Information("InitDb 已关闭，跳过建库建表");
            MarkSchemaReady("init");
            return;
        }

        try
        {
            Log.Information("开始创建数据库");
            _db.DbMaintenance.CreateDatabase();
            Log.Information("创建数据库完成");
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "CreateDatabase 未完成，继续创建 Takt_Wpf_DataSync 与日志表");
        }

        Log.Information("开始初始化表 Tables={Tables}", string.Join(", ", CodeFirstEntityTypes.Select(type => type.Name)));
        _db.CodeFirst.SetStringDefaultLength(200).InitTables(CodeFirstEntityTypes);
        Log.Information("初始化表完成");
        EnsureCodeFirstColumnDefaults();
        EnsureCurrentMenuColumns();
        MarkSchemaReady("log");
        MarkSchemaReady("init");
    }

    /// <summary>
    /// 补 Takt_Wpf_DataSync 与两张日志表。不建库，不建、不改 DTASSET_*。
    /// </summary>
    public void EnsureLogTables()
    {
        if (IsSchemaReady("log"))
            return;

        EnsureCodeFirstWhitelist(CodeFirstEntityTypes);
        Log.Information("开始初始化表 Tables={Tables}", string.Join(", ", CodeFirstEntityTypes.Select(type => type.Name)));
        _db.CodeFirst.SetStringDefaultLength(200).InitTables(CodeFirstEntityTypes);
        Log.Information("初始化表完成");
        EnsureCodeFirstColumnDefaults();
        EnsureCurrentMenuColumns();
        MarkSchemaReady("log");
    }

    /// <summary>
    /// 按 SeedData 开关写入或更新角色、用户、角色用户、权限、角色菜单、语言、翻译与 SQL 脚本。
    /// </summary>
    /// <param name="enabled">
    /// 是否写入种子；对应 Database:SeedData。
    /// </param>
    /// <param name="userName">
    /// 写入 CreatedBy 的用户名。
    /// </param>
    /// <remarks>
    /// 与 <see cref="InitDb"/> 平级。
    /// 先补齐应用表，enabled 为 false 时不写种子行。
    /// </remarks>
    public void Seed(bool enabled, string userName)
    {
        if (IsSchemaReady("seed"))
            return;

        Log.Information("Seed 开始 Enabled={Enabled}", enabled);
        EnsureLogTables();
        if (!enabled)
        {
            Log.Information("Seed 已关闭，跳过种子写入");
            MarkSchemaReady("seed");
            return;
        }
        TaktDbSeed.Apply(this, userName);
        MarkSchemaReady("seed");
        Log.Information("Seed 完成");
    }

    /// <summary>
    /// 校验 CodeFirst 类型都来自 Auth 目录。
    /// </summary>
    /// <param name="types">
    /// 待 InitTables 的类型。
    /// </param>
    private static void EnsureCodeFirstWhitelist(IReadOnlyList<Type> types)
    {
        foreach (var type in types)
        {
            if (!TaktAuthEntities.Types.Contains(type))
                throw new InvalidOperationException(type.Name + " 不在 Auth 目录中，禁止 InitDb / CodeFirst 建表。");
        }
    }

    /// <summary>
    /// 菜单表只保留当前 ParentId 列。
    /// </summary>
    /// <remarks>
    /// 表名：Takt_Wpf_DataSync_Menu。存在 ParentCode 列时删除该列。
    /// </remarks>
    private void EnsureCurrentMenuColumns()
    {
        const string table = "Takt_Wpf_DataSync_Menu";
        if (!_db.DbMaintenance.IsAnyTable(table, false))
            return;
        if (_db.DbMaintenance.IsAnyColumn(table, "ParentCode", false))
            _db.DbMaintenance.DropColumn(table, "ParentCode");
    }

    /// <summary>
    /// 按实体 DefaultValue 补齐 CodeFirst 表的 SQL DEFAULT 约束。
    /// </summary>
    /// <remarks>
    /// 仅处理 CodeFirst 白名单表，不改 DTASSET_*。
    /// 自增 Id 不写 DefaultValue。
    /// 列上已有 DEFAULT 时不再重复添加。
    /// </remarks>
    private void EnsureCodeFirstColumnDefaults()
    {
        foreach (var type in CodeFirstEntityTypes)
        {
            var entityInfo = _db.EntityMaintenance.GetEntityInfo(type);
            if (!_db.DbMaintenance.IsAnyTable(entityInfo.DbTableName, false))
                continue;
            _db.DbMaintenance.AddDefaultValue(entityInfo);
        }
    }

    /// <summary>
    /// 同一连接串的表结构补齐是否已完成。
    /// </summary>
    /// <param name="kind">
    /// 补齐类别。
    /// </param>
    /// <returns>
    /// 已完成时为 true。
    /// </returns>
    /// <remarks>
    /// 本应用类别为 log。
    /// </remarks>
    private bool IsSchemaReady(string kind)
    {
        lock (SchemaGate)
            return ReadySchemas.Contains(kind + "\n" + ConnectionString);
    }

    /// <summary>
    /// 记录同一连接串的表结构补齐已完成。
    /// </summary>
    /// <param name="kind">
    /// 补齐类别。
    /// </param>
    /// <remarks>
    /// 本应用类别为 log。
    /// </remarks>
    private void MarkSchemaReady(string kind)
    {
        lock (SchemaGate)
            ReadySchemas.Add(kind + "\n" + ConnectionString);
    }

    /// <summary>
    /// 按原文执行 SQL 脚本。
    /// </summary>
    /// <param name="sqlText">
    /// 脚本原文。不改写。
    /// </param>
    /// <returns>
    /// 受影响行数合计与分批日志。
    /// </returns>
    /// <remarks>
    /// 按单独一行的 GO 拆成多批，每批仍按原文交给 SqlSugar。
    /// SELECT 或 WITH 返回结果行数；其余语句返回受影响行数。
    /// 同时收集各批 PRINT 与步骤说明。
    /// 不对用户脚本套用只读校验。
    /// </remarks>
    public TaktScriptExecuteResult ExecuteScript(string sqlText)
    {
        if (string.IsNullOrWhiteSpace(sqlText))
            throw new InvalidOperationException("ui.text.sqltext.required");

        var total = 0;
        var batchNo = 0;
        var log = new StringBuilder();
        foreach (var batch in SplitGoBatches(sqlText))
        {
            if (string.IsNullOrWhiteSpace(batch))
                continue;

            batchNo++;
            var step = ReadBatchStep(batch, batchNo);
            var prints = new List<string>();
            try
            {
                var rows = ExecuteBatch(batch, prints);
                total += rows;
                AppendBatchLog(log, batchNo, step, rows, prints, error: null);
                Log.Information("脚本批次完成 Batch={Batch} Step={Step} Rows={Rows}", batchNo, step, rows);
            }
            catch (Exception ex)
            {
                AppendBatchLog(log, batchNo, step, rows: 0, prints, ex.Message);
                Log.Error(ex, "脚本批次失败 Batch={Batch} Step={Step}", batchNo, step);
                throw new InvalidOperationException(
                    "批次 " + batchNo + " 失败：" + step + Environment.NewLine + log + Environment.NewLine + ex.Message,
                    ex);
            }
        }

        log.Append("合计受影响 ").Append(total).Append(" 行");
        return new TaktScriptExecuteResult
        {
            AffectedRows = total,
            LogText = log.ToString()
        };
    }

    /// <summary>
    /// 执行一批脚本并收集 PRINT。
    /// </summary>
    /// <param name="batch">
    /// 一批脚本原文。
    /// </param>
    /// <param name="prints">
    /// 本批 PRINT 原文。
    /// </param>
    /// <returns>
    /// 本批行数。
    /// </returns>
    private int ExecuteBatch(string batch, List<string> prints)
    {
        _db.Ado.Open();
        Action? detach = null;
        try
        {
            detach = AttachPrintCapture(_db.Ado.Connection, prints);
            if (IsQueryBatch(batch))
            {
                var table = _db.Ado.GetDataTable(batch);
                return table.Rows.Count;
            }

            return _db.Ado.ExecuteCommand(batch);
        }
        finally
        {
            detach?.Invoke();
        }
    }

    /// <summary>
    /// 订阅 SQL Server PRINT / 信息消息。
    /// </summary>
    /// <param name="connection">
    /// 当前连接。
    /// </param>
    /// <param name="prints">
    /// 收集到的消息。
    /// </param>
    /// <returns>
    /// 取消订阅动作。非 SQL Server 连接时为空。
    /// </returns>
    private static Action? AttachPrintCapture(IDbConnection connection, List<string> prints)
    {
        if (connection is not SqlConnection sql)
            return null;

        SqlInfoMessageEventHandler handler = (_, args) =>
        {
            foreach (SqlError error in args.Errors)
            {
                if (!string.IsNullOrWhiteSpace(error.Message))
                    prints.Add(error.Message.Trim());
            }
        };
        sql.InfoMessage += handler;
        return () => sql.InfoMessage -= handler;
    }

    /// <summary>
    /// 读取一批脚本的步骤说明。
    /// </summary>
    /// <param name="batch">
    /// 一批脚本原文。
    /// </param>
    /// <param name="batchNo">
    /// 批次号，从 1 起。
    /// </param>
    /// <returns>
    /// 脚本名称或步骤注释；没有可用注释时返回批次号。
    /// </returns>
    private static string ReadBatchStep(string batch, int batchNo)
    {
        foreach (var raw in batch.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0)
                continue;
            if (line.StartsWith("--", StringComparison.Ordinal) || line.StartsWith("/*", StringComparison.Ordinal))
            {
                var text = line.TrimStart('-', '/', '*').Trim();
                if (text.Length == 0 || text.Trim('=', '-', '*').Length == 0)
                    continue;
                if (text.StartsWith("脚本名称", StringComparison.Ordinal))
                    return text;
                if (IsHeaderMeta(text))
                    continue;
                return text;
            }

            break;
        }

        return "批次 " + batchNo;
    }

    /// <summary>
    /// 判断注释是否为脚本文件头字段。
    /// </summary>
    /// <param name="text">
    /// 去掉注释符后的文本。
    /// </param>
    /// <returns>
    /// 文件头字段时为 true。
    /// </returns>
    private static bool IsHeaderMeta(string text)
    {
        return text.StartsWith("项目名称", StringComparison.Ordinal)
            || text.StartsWith("文件名称", StringComparison.Ordinal)
            || text.StartsWith("创建时间", StringComparison.Ordinal)
            || text.StartsWith("创建人", StringComparison.Ordinal)
            || text.StartsWith("执行顺序", StringComparison.Ordinal)
            || text.StartsWith("功能说明", StringComparison.Ordinal)
            || text.StartsWith("涉及库表", StringComparison.Ordinal)
            || text.StartsWith("日志说明", StringComparison.Ordinal)
            || text.StartsWith(">>>", StringComparison.Ordinal);
    }

    /// <summary>
    /// 追加一批执行日志。
    /// </summary>
    /// <param name="log">
    /// 日志缓冲。
    /// </param>
    /// <param name="batchNo">
    /// 批次号。
    /// </param>
    /// <param name="step">
    /// 步骤说明。
    /// </param>
    /// <param name="rows">
    /// 本批行数。
    /// </param>
    /// <param name="prints">
    /// 本批 PRINT。
    /// </param>
    /// <param name="error">
    /// 失败原因。成功时为空。
    /// </param>
    private static void AppendBatchLog(
        StringBuilder log,
        int batchNo,
        string step,
        int rows,
        IReadOnlyList<string> prints,
        string? error)
    {
        log.Append("批次 ").Append(batchNo).Append("：").Append(step);
        if (string.IsNullOrWhiteSpace(error))
            log.Append(" · 受影响 ").Append(rows).Append(" 行");
        else
            log.Append(" · 失败：").Append(error);
        log.AppendLine();
        foreach (var print in prints)
            log.Append("  ").AppendLine(print);
    }

    /// <summary>
    /// 按单独一行的 GO 拆分脚本。
    /// </summary>
    /// <param name="sqlText">
    /// 脚本原文。
    /// </param>
    /// <returns>
    /// 各批原文。
    /// </returns>
    private static IEnumerable<string> SplitGoBatches(string sqlText)
    {
        var lines = sqlText.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
        var current = new System.Text.StringBuilder();
        foreach (var line in lines)
        {
            if (string.Equals(line.Trim(), "GO", StringComparison.OrdinalIgnoreCase))
            {
                yield return current.ToString();
                current.Clear();
                continue;
            }

            if (current.Length > 0)
                current.Append('\n');
            current.Append(line);
        }

        yield return current.ToString();
    }

    /// <summary>
    /// 判断一批脚本是否为查询。
    /// </summary>
    /// <param name="sqlText">
    /// 一批脚本原文。
    /// </param>
    /// <returns>
    /// 首个关键字为 SELECT 或 WITH 时为 true。
    /// </returns>
    private static bool IsQueryBatch(string sqlText)
    {
        var text = sqlText.TrimStart();
        while (text.StartsWith("--", StringComparison.Ordinal) || text.StartsWith("/*", StringComparison.Ordinal))
        {
            if (text.StartsWith("--", StringComparison.Ordinal))
            {
                var end = text.IndexOf('\n');
                text = end < 0 ? string.Empty : text[(end + 1)..].TrimStart();
                continue;
            }

            var close = text.IndexOf("*/", StringComparison.Ordinal);
            text = close < 0 ? string.Empty : text[(close + 2)..].TrimStart();
        }

        return text.StartsWith("SELECT", StringComparison.OrdinalIgnoreCase)
            || text.StartsWith("WITH", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 释放 SqlSugar 客户端。
    /// </summary>
    public void Dispose()
    {
        lock (_clientGate)
        {
            _client?.Dispose();
            _client = null;
        }
    }
}
