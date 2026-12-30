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

        new("en-US", "entity.field.dtasset_scanner_up.id", "Primary key", "Entity", "TaktDtassetScannerUp.Id"),
        new("ja-JP", "entity.field.dtasset_scanner_up.id", "主キー", "Entity", "TaktDtassetScannerUp.Id"),
        new("zh-CN", "entity.field.dtasset_scanner_up.id", "主键", "Entity", "TaktDtassetScannerUp.Id"),
        new("zh-HK", "entity.field.dtasset_scanner_up.id", "主鍵", "Entity", "TaktDtassetScannerUp.Id"),

        new("en-US", "entity.field.dtasset_scanner_up.outdtime", "Delivery time", "Entity", "TaktDtassetScannerUp.OutDateTime"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outdtime", "出庫時刻", "Entity", "TaktDtassetScannerUp.OutDateTime"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outdtime", "出库时间", "Entity", "TaktDtassetScannerUp.OutDateTime"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outdtime", "出庫時間", "Entity", "TaktDtassetScannerUp.OutDateTime"),

        new("en-US", "entity.field.dtasset_scanner_up.outhip", "Outbound host IP", "Entity", "TaktDtassetScannerUp.OutHostIp"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outhip", "出庫ホスト IP", "Entity", "TaktDtassetScannerUp.OutHostIp"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outhip", "出库主机 IP", "Entity", "TaktDtassetScannerUp.OutHostIp"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outhip", "出庫主機 IP", "Entity", "TaktDtassetScannerUp.OutHostIp"),

        new("en-US", "entity.field.dtasset_scanner_up.outhmac", "Outbound host MAC", "Entity", "TaktDtassetScannerUp.OutHostMac"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outhmac", "出庫ホスト MAC", "Entity", "TaktDtassetScannerUp.OutHostMac"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outhmac", "出库主机 MAC", "Entity", "TaktDtassetScannerUp.OutHostMac"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outhmac", "出庫主機 MAC", "Entity", "TaktDtassetScannerUp.OutHostMac"),

        new("en-US", "entity.field.dtasset_scanner_up.outhname", "Outbound host name", "Entity", "TaktDtassetScannerUp.OutHostName"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outhname", "出庫ホスト名", "Entity", "TaktDtassetScannerUp.OutHostName"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outhname", "出库主机名", "Entity", "TaktDtassetScannerUp.OutHostName"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outhname", "出庫主機名", "Entity", "TaktDtassetScannerUp.OutHostName"),

        new("en-US", "entity.field.dtasset_scanner_up.outs001", "Shipping date", "Entity", "TaktDtassetScannerUp.Outs001"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outs001", "出庫日", "Entity", "TaktDtassetScannerUp.Outs001"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outs001", "出库日期", "Entity", "TaktDtassetScannerUp.Outs001"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outs001", "出庫日期", "Entity", "TaktDtassetScannerUp.Outs001"),

        new("en-US", "entity.field.dtasset_scanner_up.outs002", "Shipping order number", "Entity", "TaktDtassetScannerUp.Outs002"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outs002", "出荷伝票番号", "Entity", "TaktDtassetScannerUp.Outs002"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outs002", "出货单号", "Entity", "TaktDtassetScannerUp.Outs002"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outs002", "出貨單號", "Entity", "TaktDtassetScannerUp.Outs002"),

        new("en-US", "entity.field.dtasset_scanner_up.outs003", "Destination", "Entity", "TaktDtassetScannerUp.Outs003"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outs003", "仕向地", "Entity", "TaktDtassetScannerUp.Outs003"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outs003", "仕向地", "Entity", "TaktDtassetScannerUp.Outs003"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outs003", "仕向地", "Entity", "TaktDtassetScannerUp.Outs003"),

        new("en-US", "entity.field.dtasset_scanner_up.outs004", "Outbound serial number", "Entity", "TaktDtassetScannerUp.Outs004"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outs004", "出庫番号", "Entity", "TaktDtassetScannerUp.Outs004"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outs004", "出库序号", "Entity", "TaktDtassetScannerUp.Outs004"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outs004", "出庫序號", "Entity", "TaktDtassetScannerUp.Outs004"),

        new("en-US", "entity.field.dtasset_scanner_up.outs005", "Product number", "Entity", "TaktDtassetScannerUp.Outs005"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outs005", "品番", "Entity", "TaktDtassetScannerUp.Outs005"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outs005", "品号", "Entity", "TaktDtassetScannerUp.Outs005"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outs005", "品號", "Entity", "TaktDtassetScannerUp.Outs005"),

        new("en-US", "entity.field.dtasset_scanner_up.outs006", "Expanded middle sequence number", "Entity", "TaktDtassetScannerUp.Outs006"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outs006", "展開後の中間番号", "Entity", "TaktDtassetScannerUp.Outs006"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outs006", "展开后的中间序号", "Entity", "TaktDtassetScannerUp.Outs006"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outs006", "展開後的中間序號", "Entity", "TaktDtassetScannerUp.Outs006"),

        new("en-US", "entity.field.dtasset_scanner_up.outs007", "Outbound destination code", "Entity", "TaktDtassetScannerUp.Outs007"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outs007", "出庫先コード", "Entity", "TaktDtassetScannerUp.Outs007"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outs007", "出库目的地代码", "Entity", "TaktDtassetScannerUp.Outs007"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outs007", "出庫目的地代碼", "Entity", "TaktDtassetScannerUp.Outs007"),

        new("en-US", "entity.field.dtasset_scanner_up.outs008", "Outbound quantity", "Entity", "TaktDtassetScannerUp.Outs008"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outs008", "出庫数量", "Entity", "TaktDtassetScannerUp.Outs008"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outs008", "出库数量", "Entity", "TaktDtassetScannerUp.Outs008"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outs008", "出庫數量", "Entity", "TaktDtassetScannerUp.Outs008"),

        new("en-US", "entity.field.dtasset_scanner_up.outsysuid", "Outbound system identification", "Entity", "TaktDtassetScannerUp.OutSysUid"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outsysuid", "出庫システム識別", "Entity", "TaktDtassetScannerUp.OutSysUid"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outsysuid", "出库系统标识", "Entity", "TaktDtassetScannerUp.OutSysUid"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outsysuid", "出庫系統標識", "Entity", "TaktDtassetScannerUp.OutSysUid"),

        new("en-US", "entity.field.dtasset_scanner_up.outuser", "Outbound user", "Entity", "TaktDtassetScannerUp.OutUser"),
        new("ja-JP", "entity.field.dtasset_scanner_up.outuser", "出庫ユーザー", "Entity", "TaktDtassetScannerUp.OutUser"),
        new("zh-CN", "entity.field.dtasset_scanner_up.outuser", "出库用户", "Entity", "TaktDtassetScannerUp.OutUser"),
        new("zh-HK", "entity.field.dtasset_scanner_up.outuser", "出庫用戶", "Entity", "TaktDtassetScannerUp.OutUser"),

        new("en-US", "entity.field.dtasset_scanner_up.studfchar1", "Extended Character 1", "Entity", "TaktDtassetScannerUp.StudfChar1"),
        new("ja-JP", "entity.field.dtasset_scanner_up.studfchar1", "拡張文字1", "Entity", "TaktDtassetScannerUp.StudfChar1"),
        new("zh-CN", "entity.field.dtasset_scanner_up.studfchar1", "扩展字符1", "Entity", "TaktDtassetScannerUp.StudfChar1"),
        new("zh-HK", "entity.field.dtasset_scanner_up.studfchar1", "擴展字元1", "Entity", "TaktDtassetScannerUp.StudfChar1"),

        new("en-US", "entity.field.dtasset_scanner_up.studfchar2", "Extended Character 2", "Entity", "TaktDtassetScannerUp.StudfChar2"),
        new("ja-JP", "entity.field.dtasset_scanner_up.studfchar2", "拡張文字2", "Entity", "TaktDtassetScannerUp.StudfChar2"),
        new("zh-CN", "entity.field.dtasset_scanner_up.studfchar2", "扩展字符2", "Entity", "TaktDtassetScannerUp.StudfChar2"),
        new("zh-HK", "entity.field.dtasset_scanner_up.studfchar2", "擴展字元2", "Entity", "TaktDtassetScannerUp.StudfChar2"),

        new("en-US", "entity.field.dtasset_scanner_up.studfchar3", "Extended Character 3", "Entity", "TaktDtassetScannerUp.StudfChar3"),
        new("ja-JP", "entity.field.dtasset_scanner_up.studfchar3", "拡張文字3", "Entity", "TaktDtassetScannerUp.StudfChar3"),
        new("zh-CN", "entity.field.dtasset_scanner_up.studfchar3", "扩展字符3", "Entity", "TaktDtassetScannerUp.StudfChar3"),
        new("zh-HK", "entity.field.dtasset_scanner_up.studfchar3", "擴展字元3", "Entity", "TaktDtassetScannerUp.StudfChar3"),

        new("en-US", "entity.field.dtasset_scanner_up.studfchar4", "Extended Character 4", "Entity", "TaktDtassetScannerUp.StudfChar4"),
        new("ja-JP", "entity.field.dtasset_scanner_up.studfchar4", "拡張文字4", "Entity", "TaktDtassetScannerUp.StudfChar4"),
        new("zh-CN", "entity.field.dtasset_scanner_up.studfchar4", "扩展字符4", "Entity", "TaktDtassetScannerUp.StudfChar4"),
        new("zh-HK", "entity.field.dtasset_scanner_up.studfchar4", "擴展字元4", "Entity", "TaktDtassetScannerUp.StudfChar4"),

        new("en-US", "entity.field.dtasset_scanner_up.studfint1", "Extended integer 1", "Entity", "TaktDtassetScannerUp.StudfInt1"),
        new("ja-JP", "entity.field.dtasset_scanner_up.studfint1", "拡張整数1", "Entity", "TaktDtassetScannerUp.StudfInt1"),
        new("zh-CN", "entity.field.dtasset_scanner_up.studfint1", "扩展整数1", "Entity", "TaktDtassetScannerUp.StudfInt1"),
        new("zh-HK", "entity.field.dtasset_scanner_up.studfint1", "擴展整數1", "Entity", "TaktDtassetScannerUp.StudfInt1"),

        new("en-US", "entity.field.dtasset_scanner_up.studfint2", "Extended integer 2", "Entity", "TaktDtassetScannerUp.StudfInt2"),
        new("ja-JP", "entity.field.dtasset_scanner_up.studfint2", "拡張整数2", "Entity", "TaktDtassetScannerUp.StudfInt2"),
        new("zh-CN", "entity.field.dtasset_scanner_up.studfint2", "扩展整数2", "Entity", "TaktDtassetScannerUp.StudfInt2"),
        new("zh-HK", "entity.field.dtasset_scanner_up.studfint2", "擴展整數2", "Entity", "TaktDtassetScannerUp.StudfInt2"),

        new("en-US", "entity.field.dtasset_scanner_up.studfint3", "Extended integer 3", "Entity", "TaktDtassetScannerUp.StudfInt3"),
        new("ja-JP", "entity.field.dtasset_scanner_up.studfint3", "拡張整数3", "Entity", "TaktDtassetScannerUp.StudfInt3"),
        new("zh-CN", "entity.field.dtasset_scanner_up.studfint3", "扩展整数3", "Entity", "TaktDtassetScannerUp.StudfInt3"),
        new("zh-HK", "entity.field.dtasset_scanner_up.studfint3", "擴展整數3", "Entity", "TaktDtassetScannerUp.StudfInt3"),

        new("en-US", "entity.field.dtasset_scanner_up.studfint4", "Extended integer 4", "Entity", "TaktDtassetScannerUp.StudfInt4"),
        new("ja-JP", "entity.field.dtasset_scanner_up.studfint4", "拡張整数4", "Entity", "TaktDtassetScannerUp.StudfInt4"),
        new("zh-CN", "entity.field.dtasset_scanner_up.studfint4", "扩展整数4", "Entity", "TaktDtassetScannerUp.StudfInt4"),
        new("zh-HK", "entity.field.dtasset_scanner_up.studfint4", "擴展整數4", "Entity", "TaktDtassetScannerUp.StudfInt4"),

        new("en-US", "entity.field.takt_wpf_datasync.deliveryno", "Shipping order number", "Entity", "TaktDataSync.DeliveryNo"),
        new("ja-JP", "entity.field.takt_wpf_datasync.deliveryno", "出荷伝票番号", "Entity", "TaktDataSync.DeliveryNo"),
        new("zh-CN", "entity.field.takt_wpf_datasync.deliveryno", "出货单号", "Entity", "TaktDataSync.DeliveryNo"),
        new("zh-HK", "entity.field.takt_wpf_datasync.deliveryno", "出貨單號", "Entity", "TaktDataSync.DeliveryNo"),

        new("en-US", "entity.field.takt_wpf_datasync.extfield", "Extra field", "Entity", "TaktDataSync.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_datasync.extfield", "拡張フィールド", "Entity", "TaktDataSync.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_datasync.extfield", "扩展字段", "Entity", "TaktDataSync.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_datasync.extfield", "擴展欄位", "Entity", "TaktDataSync.ExtField"),

        new("en-US", "entity.field.takt_wpf_datasync.linenumber", "Line #", "Entity", "TaktDataSync.LineNumber"),
        new("ja-JP", "entity.field.takt_wpf_datasync.linenumber", "行番号", "Entity", "TaktDataSync.LineNumber"),
        new("zh-CN", "entity.field.takt_wpf_datasync.linenumber", "行号", "Entity", "TaktDataSync.LineNumber"),
        new("zh-HK", "entity.field.takt_wpf_datasync.linenumber", "行號", "Entity", "TaktDataSync.LineNumber"),

        new("en-US", "entity.field.takt_wpf_datasync.materialcode", "Material code", "Entity", "TaktDataSync.MaterialCode"),
        new("ja-JP", "entity.field.takt_wpf_datasync.materialcode", "品目コード", "Entity", "TaktDataSync.MaterialCode"),
        new("zh-CN", "entity.field.takt_wpf_datasync.materialcode", "物料编码", "Entity", "TaktDataSync.MaterialCode"),
        new("zh-HK", "entity.field.takt_wpf_datasync.materialcode", "物料編碼", "Entity", "TaktDataSync.MaterialCode"),

        new("en-US", "entity.field.takt_wpf_datasync.materialdescription", "Material description", "Entity", "TaktDataSync.MaterialDescription"),
        new("ja-JP", "entity.field.takt_wpf_datasync.materialdescription", "品目テキスト", "Entity", "TaktDataSync.MaterialDescription"),
        new("zh-CN", "entity.field.takt_wpf_datasync.materialdescription", "物料描述", "Entity", "TaktDataSync.MaterialDescription"),
        new("zh-HK", "entity.field.takt_wpf_datasync.materialdescription", "物料描述", "Entity", "TaktDataSync.MaterialDescription"),

        new("en-US", "entity.field.takt_wpf_datasync.outbounddate", "Shipping date", "Entity", "TaktDataSync.OutboundDate"),
        new("ja-JP", "entity.field.takt_wpf_datasync.outbounddate", "出庫日", "Entity", "TaktDataSync.OutboundDate"),
        new("zh-CN", "entity.field.takt_wpf_datasync.outbounddate", "出库日期", "Entity", "TaktDataSync.OutboundDate"),
        new("zh-HK", "entity.field.takt_wpf_datasync.outbounddate", "出庫日期", "Entity", "TaktDataSync.OutboundDate"),

        new("en-US", "entity.field.takt_wpf_datasync.packingquantity", "Packing quantity", "Entity", "TaktDataSync.PackingQuantity"),
        new("ja-JP", "entity.field.takt_wpf_datasync.packingquantity", "梱包数量", "Entity", "TaktDataSync.PackingQuantity"),
        new("zh-CN", "entity.field.takt_wpf_datasync.packingquantity", "装箱数量", "Entity", "TaktDataSync.PackingQuantity"),
        new("zh-HK", "entity.field.takt_wpf_datasync.packingquantity", "裝箱數量", "Entity", "TaktDataSync.PackingQuantity"),

        new("en-US", "entity.field.takt_wpf_datasync.remark", "Remark", "Entity", "TaktDataSync.Remark"),
        new("ja-JP", "entity.field.takt_wpf_datasync.remark", "備考", "Entity", "TaktDataSync.Remark"),
        new("zh-CN", "entity.field.takt_wpf_datasync.remark", "备注", "Entity", "TaktDataSync.Remark"),
        new("zh-HK", "entity.field.takt_wpf_datasync.remark", "備註", "Entity", "TaktDataSync.Remark"),

        new("en-US", "entity.field.takt_wpf_datasync.serialcode", "Serial Number", "Entity", "TaktDataSync.SerialCode"),
        new("ja-JP", "entity.field.takt_wpf_datasync.serialcode", "シリアル番号", "Entity", "TaktDataSync.SerialCode"),
        new("zh-CN", "entity.field.takt_wpf_datasync.serialcode", "序列号", "Entity", "TaktDataSync.SerialCode"),
        new("zh-HK", "entity.field.takt_wpf_datasync.serialcode", "序列號", "Entity", "TaktDataSync.SerialCode"),

        new("en-US", "entity.field.takt_wpf_datasync.totalquantity", "Total quantity", "Entity", "TaktDataSync.TotalQuantity"),
        new("ja-JP", "entity.field.takt_wpf_datasync.totalquantity", "合計数量", "Entity", "TaktDataSync.TotalQuantity"),
        new("zh-CN", "entity.field.takt_wpf_datasync.totalquantity", "合计数量", "Entity", "TaktDataSync.TotalQuantity"),
        new("zh-HK", "entity.field.takt_wpf_datasync.totalquantity", "合計數量", "Entity", "TaktDataSync.TotalQuantity"),

        new("en-US", "entity.field.takt_wpf_datasync.transportmode", "Transportation method", "Entity", "TaktDataSync.TransportMode"),
        new("ja-JP", "entity.field.takt_wpf_datasync.transportmode", "輸送方法", "Entity", "TaktDataSync.TransportMode"),
        new("zh-CN", "entity.field.takt_wpf_datasync.transportmode", "运输方式", "Entity", "TaktDataSync.TransportMode"),
        new("zh-HK", "entity.field.takt_wpf_datasync.transportmode", "運輸方式", "Entity", "TaktDataSync.TransportMode"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.backupfilename", "Backup file name", "Entity", "TaktDataSyncFileLog.BackupFileName"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.backupfilename", "バックアップファイル名", "Entity", "TaktDataSyncFileLog.BackupFileName"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.backupfilename", "备份文件名", "Entity", "TaktDataSyncFileLog.BackupFileName"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.backupfilename", "備份檔案名", "Entity", "TaktDataSyncFileLog.BackupFileName"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.backuppath", "Backup path", "Entity", "TaktDataSyncFileLog.BackupPath"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.backuppath", "バックアップパス", "Entity", "TaktDataSyncFileLog.BackupPath"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.backuppath", "备份路径", "Entity", "TaktDataSyncFileLog.BackupPath"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.backuppath", "備份路徑", "Entity", "TaktDataSyncFileLog.BackupPath"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.createdat", "Creation Time", "Entity", "TaktDataSyncFileLog.CreatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.createdat", "作成時間", "Entity", "TaktDataSyncFileLog.CreatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.createdat", "创建时间", "Entity", "TaktDataSyncFileLog.CreatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.createdat", "建立時間", "Entity", "TaktDataSyncFileLog.CreatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.createdby", "Creator", "Entity", "TaktDataSyncFileLog.CreatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.createdby", "作成者", "Entity", "TaktDataSyncFileLog.CreatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.createdby", "创建人", "Entity", "TaktDataSyncFileLog.CreatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.createdby", "建立人", "Entity", "TaktDataSyncFileLog.CreatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.createdipaddr", "Created IP", "Entity", "TaktDataSyncFileLog.CreatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.createdipaddr", "作成IP", "Entity", "TaktDataSyncFileLog.CreatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.createdipaddr", "创建 IP", "Entity", "TaktDataSyncFileLog.CreatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.createdipaddr", "建立 IP", "Entity", "TaktDataSyncFileLog.CreatedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.deletedat", "Delete time", "Entity", "TaktDataSyncFileLog.DeletedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.deletedat", "削除日時", "Entity", "TaktDataSyncFileLog.DeletedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.deletedat", "删除时间", "Entity", "TaktDataSyncFileLog.DeletedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.deletedat", "刪除時間", "Entity", "TaktDataSyncFileLog.DeletedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.deletedby", "Deleted by", "Entity", "TaktDataSyncFileLog.DeletedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.deletedby", "削除者", "Entity", "TaktDataSyncFileLog.DeletedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.deletedby", "删除人", "Entity", "TaktDataSyncFileLog.DeletedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.deletedby", "刪除人", "Entity", "TaktDataSyncFileLog.DeletedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.deletedipaddr", "Delete IP", "Entity", "TaktDataSyncFileLog.DeletedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.deletedipaddr", "IPを削除する", "Entity", "TaktDataSyncFileLog.DeletedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.deletedipaddr", "删除IP", "Entity", "TaktDataSyncFileLog.DeletedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.deletedipaddr", "刪除IP", "Entity", "TaktDataSyncFileLog.DeletedIpAddr"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.elapsedms", "Elapsed milliseconds", "Entity", "TaktDataSyncFileLog.ElapsedMs"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.elapsedms", "所要時間（ミリ秒）", "Entity", "TaktDataSyncFileLog.ElapsedMs"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.elapsedms", "耗时毫秒", "Entity", "TaktDataSyncFileLog.ElapsedMs"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.elapsedms", "耗時毫秒", "Entity", "TaktDataSyncFileLog.ElapsedMs"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.extfield", "Extra field", "Entity", "TaktDataSyncFileLog.ExtField"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.extfield", "拡張フィールド", "Entity", "TaktDataSyncFileLog.ExtField"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.extfield", "扩展字段", "Entity", "TaktDataSyncFileLog.ExtField"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.extfield", "擴展欄位", "Entity", "TaktDataSyncFileLog.ExtField"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.id", "Primary key ID", "Entity", "TaktDataSyncFileLog.Id"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.id", "主キーID", "Entity", "TaktDataSyncFileLog.Id"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.id", "主键 Id", "Entity", "TaktDataSyncFileLog.Id"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.id", "主鍵 Id", "Entity", "TaktDataSyncFileLog.Id"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.inserted", "Number of new rows", "Entity", "TaktDataSyncFileLog.Inserted"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.inserted", "行数を追加", "Entity", "TaktDataSyncFileLog.Inserted"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.inserted", "新增行数", "Entity", "TaktDataSyncFileLog.Inserted"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.inserted", "新增行數", "Entity", "TaktDataSyncFileLog.Inserted"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.isdeleted", "Deleted", "Entity", "TaktDataSyncFileLog.IsDeleted"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.isdeleted", "削除済み", "Entity", "TaktDataSyncFileLog.IsDeleted"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.isdeleted", "是否删除", "Entity", "TaktDataSyncFileLog.IsDeleted"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.isdeleted", "是否刪除", "Entity", "TaktDataSyncFileLog.IsDeleted"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.message", "Process messages", "Entity", "TaktDataSyncFileLog.Message"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.message", "プロセスメッセージ", "Entity", "TaktDataSyncFileLog.Message"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.message", "处理消息", "Entity", "TaktDataSyncFileLog.Message"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.message", "處理消息", "Entity", "TaktDataSyncFileLog.Message"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.operstatus", "Operating Status", "Entity", "TaktDataSyncFileLog.OperStatus"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.operstatus", "操作状態", "Entity", "TaktDataSyncFileLog.OperStatus"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.operstatus", "操作状态", "Entity", "TaktDataSyncFileLog.OperStatus"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.operstatus", "操作狀態", "Entity", "TaktDataSyncFileLog.OperStatus"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.remark", "Remark", "Entity", "TaktDataSyncFileLog.Remark"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.remark", "備考", "Entity", "TaktDataSyncFileLog.Remark"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.remark", "备注", "Entity", "TaktDataSyncFileLog.Remark"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.remark", "備註", "Entity", "TaktDataSyncFileLog.Remark"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.remotefilename", "Remote File Name", "Entity", "TaktDataSyncFileLog.RemoteFileName"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.remotefilename", "リモートファイル名", "Entity", "TaktDataSyncFileLog.RemoteFileName"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.remotefilename", "远程文件名", "Entity", "TaktDataSyncFileLog.RemoteFileName"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.remotefilename", "遠端檔案名", "Entity", "TaktDataSyncFileLog.RemoteFileName"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.rowcount", "Number of lines", "Entity", "TaktDataSyncFileLog.RowCount"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.rowcount", "行数", "Entity", "TaktDataSyncFileLog.RowCount"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.rowcount", "行数", "Entity", "TaktDataSyncFileLog.RowCount"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.rowcount", "行數", "Entity", "TaktDataSyncFileLog.RowCount"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.targettable", "Target Table", "Entity", "TaktDataSyncFileLog.TargetTable"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.targettable", "対象テーブル", "Entity", "TaktDataSyncFileLog.TargetTable"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.targettable", "目标表", "Entity", "TaktDataSyncFileLog.TargetTable"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.targettable", "目標表", "Entity", "TaktDataSyncFileLog.TargetTable"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.updated", "Update row count", "Entity", "TaktDataSyncFileLog.Updated"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.updated", "行数を更新する", "Entity", "TaktDataSyncFileLog.Updated"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.updated", "更新行数", "Entity", "TaktDataSyncFileLog.Updated"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.updated", "更新行數", "Entity", "TaktDataSyncFileLog.Updated"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.updatedat", "Update time", "Entity", "TaktDataSyncFileLog.UpdatedAt"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.updatedat", "更新時間", "Entity", "TaktDataSyncFileLog.UpdatedAt"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.updatedat", "更新时间", "Entity", "TaktDataSyncFileLog.UpdatedAt"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.updatedat", "更新時間", "Entity", "TaktDataSyncFileLog.UpdatedAt"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.updatedby", "Updater", "Entity", "TaktDataSyncFileLog.UpdatedBy"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.updatedby", "更新者", "Entity", "TaktDataSyncFileLog.UpdatedBy"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.updatedby", "更新人", "Entity", "TaktDataSyncFileLog.UpdatedBy"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.updatedby", "更新人", "Entity", "TaktDataSyncFileLog.UpdatedBy"),

        new("en-US", "entity.field.takt_wpf_datasync_filelog.updatedipaddr", "Update IP", "Entity", "TaktDataSyncFileLog.UpdatedIpAddr"),
        new("ja-JP", "entity.field.takt_wpf_datasync_filelog.updatedipaddr", "IPの更新", "Entity", "TaktDataSyncFileLog.UpdatedIpAddr"),
        new("zh-CN", "entity.field.takt_wpf_datasync_filelog.updatedipaddr", "更新IP", "Entity", "TaktDataSyncFileLog.UpdatedIpAddr"),
        new("zh-HK", "entity.field.takt_wpf_datasync_filelog.updatedipaddr", "更新IP", "Entity", "TaktDataSyncFileLog.UpdatedIpAddr"),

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

        new("en-US", "entity.table.dtasset_scanner_up", "Outbound upload table", "Entity", "TaktDtassetScannerUp"),
        new("ja-JP", "entity.table.dtasset_scanner_up", "出庫アップロード表", "Entity", "TaktDtassetScannerUp"),
        new("zh-CN", "entity.table.dtasset_scanner_up", "出库上传表", "Entity", "TaktDtassetScannerUp"),
        new("zh-HK", "entity.table.dtasset_scanner_up", "出庫上傳表", "Entity", "TaktDtassetScannerUp"),

        new("en-US", "entity.table.takt_wpf_datasync", "Finished product serial number", "Entity", "TaktDataSync"),
        new("ja-JP", "entity.table.takt_wpf_datasync", "完成品のシリアルナンバー", "Entity", "TaktDataSync"),
        new("zh-CN", "entity.table.takt_wpf_datasync", "成品序号", "Entity", "TaktDataSync"),
        new("zh-HK", "entity.table.takt_wpf_datasync", "成品序號", "Entity", "TaktDataSync"),

        new("en-US", "entity.table.takt_wpf_datasync_filelog", "Finished product serial number file log", "Entity", "TaktDataSyncFileLog"),
        new("ja-JP", "entity.table.takt_wpf_datasync_filelog", "完成品シリアルナンバーファイルログ", "Entity", "TaktDataSyncFileLog"),
        new("zh-CN", "entity.table.takt_wpf_datasync_filelog", "成品序号文件日志", "Entity", "TaktDataSyncFileLog"),
        new("zh-HK", "entity.table.takt_wpf_datasync_filelog", "成品序號檔案日誌", "Entity", "TaktDataSyncFileLog"),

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

        new("en-US", "entity.table.takt_wpf_datasync_runlog", "Script execution log", "Entity", "TaktDataSyncRunLog"),
        new("ja-JP", "entity.table.takt_wpf_datasync_runlog", "スクリプト実行ログ", "Entity", "TaktDataSyncRunLog"),
        new("zh-CN", "entity.table.takt_wpf_datasync_runlog", "脚本执行日志", "Entity", "TaktDataSyncRunLog"),
        new("zh-HK", "entity.table.takt_wpf_datasync_runlog", "腳本執行日誌", "Entity", "TaktDataSyncRunLog"),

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

