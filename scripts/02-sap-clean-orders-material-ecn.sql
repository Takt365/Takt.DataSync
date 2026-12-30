-- ========================================
-- 项目名称：节拍·Takt.DataSync
-- 文件名称：02-sap-clean-orders-material-Ecn.sql
-- 创建时间：2026-12-29
-- 创建人：Takt365(Cursor AI)
-- 脚本名称：Sap_Data 订单、物料、设变清洗
-- 执行顺序：20
-- 功能说明：
--   按原脚本顺序：先拼接机种，再写停用物料 ZQ，再补空数量，再按业务键去重。
--   指定物料改 ZDTA 放在 TEMP 回写之后，见 03 脚本。
--   只更新值已变化的行。去重保留最大 GUID，主键保持稳定。
-- 涉及库表：
--   Sap_Data.dbo.PP_SapOrders
--   Sap_Data.dbo.PP_SapMaterial / PP_SapMaterial_Mstae
--   Sap_Data.dbo.PP_SapEcnSub / PP_SapEcn / PP_SapModelDest
-- 日志说明：每步 PRINT 影响行数。单独一行的 GO 拆成一批。
-- ========================================

SET XACT_ABORT ON;
GO

-- 02.01 订单类型 ZDTF/ZDTD/ZDTE 时机种写成 订单号||数量
UPDATE [Sap_Data].[dbo].[PP_SapOrders]
SET [D_SAP_COOIS_C004] = CONCAT([D_SAP_COOIS_C002], N'||', [D_SAP_COOIS_C005])
WHERE [D_SAP_COOIS_C009] IN (N'ZDTF', N'ZDTD', N'ZDTE')
  AND ISNULL([D_SAP_COOIS_C004], N'') <> CONCAT([D_SAP_COOIS_C002], N'||', [D_SAP_COOIS_C005]);
PRINT N'02.01 PP_SapOrders 拼接机种：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 02.02 停用物料状态写成 ZQ
UPDATE [Sap_Data].[dbo].[PP_SapMaterial]
SET [D_SAP_ZCA1D_Z034] = N'ZQ'
WHERE [D_SAP_ZCA1D_Z002] IN
(
    SELECT [D_SAP_ZCA1D_Z002]
    FROM [Sap_Data].[dbo].[PP_SapMaterial_Mstae]
)
  AND ISNULL([D_SAP_ZCA1D_Z034], N'') <> N'ZQ';
PRINT N'02.02 PP_SapMaterial 停用状态 ZQ：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 02.03 设变子件空数量补 0
UPDATE [Sap_Data].[dbo].[PP_SapEcnSub]
SET [D_SAP_ZPABD_S004] = CASE WHEN ISNULL([D_SAP_ZPABD_S004], N'') = N'' THEN N'0' ELSE [D_SAP_ZPABD_S004] END,
    [D_SAP_ZPABD_S008] = CASE WHEN ISNULL([D_SAP_ZPABD_S008], N'') = N'' THEN N'0' ELSE [D_SAP_ZPABD_S008] END
WHERE ISNULL([D_SAP_ZPABD_S004], N'') = N''
   OR ISNULL([D_SAP_ZPABD_S008], N'') = N'';
PRINT N'02.03 PP_SapEcnSub 空数量补 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 02.04 物料按物料号去重，保留最大 GUID
DELETE dest
FROM [Sap_Data].[dbo].[PP_SapMaterial] AS dest
WHERE dest.[GUID] NOT IN
(
    SELECT MAX([GUID])
    FROM [Sap_Data].[dbo].[PP_SapMaterial]
    GROUP BY [D_SAP_ZCA1D_Z002]
);
PRINT N'02.04 PP_SapMaterial 去重删除：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 02.05 设变按设变号去重，保留最大 GUID
DELETE dest
FROM [Sap_Data].[dbo].[PP_SapEcn] AS dest
WHERE dest.[GUID] NOT IN
(
    SELECT MAX([GUID])
    FROM [Sap_Data].[dbo].[PP_SapEcn]
    GROUP BY [D_SAP_ZPABD_Z001]
);
PRINT N'02.05 PP_SapEcn 去重删除：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 02.06 机种仕向按机种去重，保留最大 GUID
DELETE dest
FROM [Sap_Data].[dbo].[PP_SapModelDest] AS dest
WHERE dest.[GUID] NOT IN
(
    SELECT MAX([GUID])
    FROM [Sap_Data].[dbo].[PP_SapModelDest]
    GROUP BY [D_SAP_DEST_Z001]
);
PRINT N'02.06 PP_SapModelDest 去重删除：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO
