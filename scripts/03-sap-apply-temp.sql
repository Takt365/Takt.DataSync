-- ========================================
-- 项目名称：节拍·Takt.DataSync
-- 文件名称：03-sap-apply-temp.sql
-- 创建时间：2026-12-29
-- 创建人：Takt365(Cursor AI)
-- 脚本名称：Sap_Data 用 TEMP 回写正式表
-- 执行顺序：30
-- 功能说明：
--   源表去前导 0、去重复之后执行。先拼接机种，再写停用物料 ZQ。
--   再用 TEMP 回写工时、物料、订单，最后把指定成品物料的订单类型改成 ZDTA。
--   只更新字段值已变化的行。修改人写成 SQL任务。工时和订单用当前时间，物料用当天日期。
-- 涉及库表：
--   Sap_Data.dbo.PP_SapOrders / PP_SapOrders_TEMP
--   Sap_Data.dbo.PP_SapMaterial / PP_SapMaterial_Mstae / PP_SapMaterial_TEMP
--   Sap_Data.dbo.PP_SapManhour / PP_SapManhour_TEMP
-- 日志说明：每步 PRINT 影响行数。单独一行的 GO 拆成一批。
-- ========================================

SET XACT_ABORT ON;
GO

-- 03.01 订单类型 ZDTF/ZDTD/ZDTE 时机种写成 订单号||数量
UPDATE [Sap_Data].[dbo].[PP_SapOrders]
SET [D_SAP_COOIS_C004] = CONCAT([D_SAP_COOIS_C002], N'||', [D_SAP_COOIS_C005])
WHERE [D_SAP_COOIS_C009] IN (N'ZDTF', N'ZDTD', N'ZDTE')
  AND ISNULL([D_SAP_COOIS_C004], N'') <> CONCAT([D_SAP_COOIS_C002], N'||', [D_SAP_COOIS_C005]);
PRINT N'03.01 PP_SapOrders 拼接机种：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 03.02 停用物料状态写成 ZQ
UPDATE [Sap_Data].[dbo].[PP_SapMaterial]
SET [D_SAP_ZCA1D_Z034] = N'ZQ'
WHERE [D_SAP_ZCA1D_Z002] IN
(
    SELECT [D_SAP_ZCA1D_Z002]
    FROM [Sap_Data].[dbo].[PP_SapMaterial_Mstae]
)
  AND ISNULL([D_SAP_ZCA1D_Z034], N'') <> N'ZQ';
PRINT N'03.02 PP_SapMaterial 停用状态 ZQ：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 03.03 用 TEMP 更新工时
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
PRINT N'03.03 PP_SapManhour 按 TEMP 更新：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 03.04 用 TEMP 更新物料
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
PRINT N'03.04 PP_SapMaterial 按 TEMP 更新：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 03.05 用 TEMP 更新订单。源库订单只处理 PP_SapOrders。
UPDATE dest
SET dest.[D_SAP_COOIS_C005] = src.[D_SAP_COOIS_C005],
    dest.[D_SAP_COOIS_C006] = src.[D_SAP_COOIS_C006],
    dest.[Modifier] = N'SQL任务',
    dest.[ModifyTime] = GETDATE()
FROM [Sap_Data].[dbo].[PP_SapOrders] AS dest
INNER JOIN [Sap_Data].[dbo].[PP_SapOrders_TEMP] AS src
    ON dest.[D_SAP_COOIS_C002] = src.[D_SAP_COOIS_C002]
WHERE EXISTS
(
    SELECT dest.[D_SAP_COOIS_C005], dest.[D_SAP_COOIS_C006]
    EXCEPT
    SELECT src.[D_SAP_COOIS_C005], src.[D_SAP_COOIS_C006]
);
PRINT N'03.05 PP_SapOrders 按 TEMP 更新：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 03.06 指定成品物料的订单类型改成 ZDTA。原脚本在 TEMP 回写之后执行。
UPDATE [Sap_Data].[dbo].[PP_SapOrders]
SET [D_SAP_COOIS_C009] = N'ZDTA'
WHERE [D_SAP_COOIS_C003] IN (N'Y00971000A', N'Y00959300A')
  AND ISNULL([D_SAP_COOIS_C009], N'') <> N'ZDTA';
PRINT N'03.06 PP_SapOrders 指定物料改 ZDTA：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO
