-- ========================================
-- 项目名称：节拍·Takt.DataSync
-- 文件名称：03-sap-apply-temp.sql
-- 创建时间：2026-12-29
-- 创建人：Takt365(Cursor AI)
-- 脚本名称：Sap_Data 用 TEMP 回写正式表
-- 执行顺序：30
-- 功能说明：
--   按原脚本顺序：先用工时、物料、订单 TEMP 回写正式表，再把指定成品物料的订单类型改成 ZDTA。
--   只更新字段值已变化的行。修改人写成 SQL任务。工时和订单用当前时间，物料用当天日期。
-- 涉及库表：
--   Sap_Data.dbo.PP_SapManhour / PP_SapManhour_TEMP
--   Sap_Data.dbo.PP_SapMaterial / PP_SapMaterial_TEMP
--   Sap_Data.dbo.PP_SapOrder / PP_SapOrder_TEMP
--   Sap_Data.dbo.PP_SapOrders
-- 日志说明：每步 PRINT 影响行数。单独一行的 GO 拆成一批。
-- ========================================

SET XACT_ABORT ON;
GO

-- 03.01 用 TEMP 更新工时
UPDATE dest
SET dest.[D_SAP_ZPBLD_Z005] = src.[D_SAP_ZPBLD_Z005],
    dest.[D_SAP_ZPBLD_Z007] = src.[D_SAP_ZPBLD_Z007],
    dest.[Modifier] = N'SQL任务',
    dest.[ModifyTime] = GETDATE()
FROM [Sap_Data].[dbo].[PP_SapManhour] AS dest
INNER JOIN [Sap_Data].[dbo].[PP_SapManhour_TEMP] AS src
    ON dest.[D_SAP_ZPBLD_Z002] = src.[D_SAP_ZPBLD_Z002]
WHERE EXISTS
(
    SELECT dest.[D_SAP_ZPBLD_Z005], dest.[D_SAP_ZPBLD_Z007]
    EXCEPT
    SELECT src.[D_SAP_ZPBLD_Z005], src.[D_SAP_ZPBLD_Z007]
);
PRINT N'03.01 PP_SapManhour 按 TEMP 更新：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 03.02 用 TEMP 更新物料
UPDATE dest
SET dest.[D_SAP_ZCA1D_Z009] = src.[D_SAP_ZCA1D_Z009],
    dest.[D_SAP_ZCA1D_Z010] = src.[D_SAP_ZCA1D_Z010],
    dest.[D_SAP_ZCA1D_Z019] = src.[D_SAP_ZCA1D_Z019],
    dest.[D_SAP_ZCA1D_Z026] = src.[D_SAP_ZCA1D_Z026],
    dest.[D_SAP_ZCA1D_Z033] = src.[D_SAP_ZCA1D_Z033],
    dest.[D_SAP_ZCA1D_Z034] = src.[D_SAP_ZCA1D_Z034],
    dest.[Modifier] = N'SQL任务',
    dest.[ModifyTime] = CONVERT(date, GETDATE())
FROM [Sap_Data].[dbo].[PP_SapMaterial] AS dest
INNER JOIN [Sap_Data].[dbo].[PP_SapMaterial_TEMP] AS src
    ON dest.[D_SAP_ZCA1D_Z002] = src.[D_SAP_ZCA1D_Z002]
WHERE EXISTS
(
    SELECT dest.[D_SAP_ZCA1D_Z009], dest.[D_SAP_ZCA1D_Z010], dest.[D_SAP_ZCA1D_Z019],
           dest.[D_SAP_ZCA1D_Z026], dest.[D_SAP_ZCA1D_Z033], dest.[D_SAP_ZCA1D_Z034]
    EXCEPT
    SELECT src.[D_SAP_ZCA1D_Z009], src.[D_SAP_ZCA1D_Z010], src.[D_SAP_ZCA1D_Z019],
           src.[D_SAP_ZCA1D_Z026], src.[D_SAP_ZCA1D_Z033], src.[D_SAP_ZCA1D_Z034]
);
PRINT N'03.02 PP_SapMaterial 按 TEMP 更新：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 03.03 用 TEMP 更新订单。正式表名是 PP_SapOrder，不是 PP_SapOrders。
UPDATE dest
SET dest.[D_SAP_COOIS_C005] = src.[D_SAP_COOIS_C005],
    dest.[D_SAP_COOIS_C006] = src.[D_SAP_COOIS_C006],
    dest.[Modifier] = N'SQL任务',
    dest.[ModifyTime] = GETDATE()
FROM [Sap_Data].[dbo].[PP_SapOrder] AS dest
INNER JOIN [Sap_Data].[dbo].[PP_SapOrder_TEMP] AS src
    ON dest.[D_SAP_COOIS_C002] = src.[D_SAP_COOIS_C002]
WHERE EXISTS
(
    SELECT dest.[D_SAP_COOIS_C005], dest.[D_SAP_COOIS_C006]
    EXCEPT
    SELECT src.[D_SAP_COOIS_C005], src.[D_SAP_COOIS_C006]
);
PRINT N'03.03 PP_SapOrder 按 TEMP 更新：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 03.04 指定成品物料的订单类型改成 ZDTA。原脚本在 TEMP 回写之后执行。
UPDATE [Sap_Data].[dbo].[PP_SapOrders]
SET [D_SAP_COOIS_C009] = N'ZDTA'
WHERE [D_SAP_COOIS_C003] IN (N'Y00971000A', N'Y00959300A')
  AND ISNULL([D_SAP_COOIS_C009], N'') <> N'ZDTA';
PRINT N'03.04 PP_SapOrders 指定物料改 ZDTA：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO
