-- ========================================
-- 项目名称：节拍·Takt.DataSync
-- 文件名称：01-sap-clean-leading-zeros.sql
-- 创建时间：2026-12-29
-- 创建人：Takt365(Cursor AI)
-- 脚本名称：Sap_Data 去除物料前导 0
-- 执行顺序：10
-- 功能说明：
--   纯数字且长度大于 10 的物料号，去掉前面的 0。
--   含字母或其他字符的物料号保持原值。
--   TEMP 表按同样规则处理。原脚本只写了 PP_SapEcnSub_TEMP 的示例，这里按“其他同理”补齐。
-- 涉及库表：
--   Sap_Data.dbo.PP_SapEcnSub / PP_SapEcnSub_TEMP
--   Sap_Data.dbo.PP_SapOrders / PP_SapOrder_TEMP
--   Sap_Data.dbo.PP_SapOrderSerial
--   Sap_Data.dbo.PP_SapMaterial / PP_SapMaterial_TEMP
--   Sap_Data.dbo.PP_SapManhour / PP_SapManhour_TEMP
-- 日志说明：每步 PRINT 影响行数。单独一行的 GO 拆成一批。
-- ========================================

SET XACT_ABORT ON;
GO

-- 01.01 PP_SapEcnSub.D_SAP_ZPABD_S002 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapEcnSub]
SET [D_SAP_ZPABD_S002] = CAST(CONVERT(bigint, [D_SAP_ZPABD_S002]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_ZPABD_S002]) = 0
  AND LEN([D_SAP_ZPABD_S002]) > 10
  AND [D_SAP_ZPABD_S002] <> CAST(CONVERT(bigint, [D_SAP_ZPABD_S002]) AS nvarchar(50));
PRINT N'01.01 PP_SapEcnSub.S002 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 01.02 PP_SapEcnSub.D_SAP_ZPABD_S003 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapEcnSub]
SET [D_SAP_ZPABD_S003] = CAST(CONVERT(bigint, [D_SAP_ZPABD_S003]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_ZPABD_S003]) = 0
  AND LEN([D_SAP_ZPABD_S003]) > 10
  AND [D_SAP_ZPABD_S003] <> CAST(CONVERT(bigint, [D_SAP_ZPABD_S003]) AS nvarchar(50));
PRINT N'01.02 PP_SapEcnSub.S003 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 01.03 PP_SapEcnSub.D_SAP_ZPABD_S004 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapEcnSub]
SET [D_SAP_ZPABD_S004] = CAST(CONVERT(bigint, [D_SAP_ZPABD_S004]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_ZPABD_S004]) = 0
  AND LEN([D_SAP_ZPABD_S004]) > 10
  AND [D_SAP_ZPABD_S004] <> CAST(CONVERT(bigint, [D_SAP_ZPABD_S004]) AS nvarchar(50));
PRINT N'01.03 PP_SapEcnSub.S004 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 01.04 PP_SapEcnSub.D_SAP_ZPABD_S008 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapEcnSub]
SET [D_SAP_ZPABD_S008] = CAST(CONVERT(bigint, [D_SAP_ZPABD_S008]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_ZPABD_S008]) = 0
  AND LEN([D_SAP_ZPABD_S008]) > 10
  AND [D_SAP_ZPABD_S008] <> CAST(CONVERT(bigint, [D_SAP_ZPABD_S008]) AS nvarchar(50));
PRINT N'01.04 PP_SapEcnSub.S008 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 01.05 PP_SapOrders.D_SAP_COOIS_C003 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapOrders]
SET [D_SAP_COOIS_C003] = CAST(CONVERT(bigint, [D_SAP_COOIS_C003]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_COOIS_C003]) = 0
  AND LEN([D_SAP_COOIS_C003]) > 10
  AND [D_SAP_COOIS_C003] <> CAST(CONVERT(bigint, [D_SAP_COOIS_C003]) AS nvarchar(50));
PRINT N'01.05 PP_SapOrders.C003 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 01.06 PP_SapOrderSerial.D_SAP_SER05_C003 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapOrderSerial]
SET [D_SAP_SER05_C003] = CAST(CONVERT(bigint, [D_SAP_SER05_C003]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_SER05_C003]) = 0
  AND LEN([D_SAP_SER05_C003]) > 10
  AND [D_SAP_SER05_C003] <> CAST(CONVERT(bigint, [D_SAP_SER05_C003]) AS nvarchar(50));
PRINT N'01.06 PP_SapOrderSerial.C003 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 01.07 PP_SapMaterial.D_SAP_ZCA1D_Z002 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapMaterial]
SET [D_SAP_ZCA1D_Z002] = CAST(CONVERT(bigint, [D_SAP_ZCA1D_Z002]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_ZCA1D_Z002]) = 0
  AND LEN([D_SAP_ZCA1D_Z002]) > 10
  AND [D_SAP_ZCA1D_Z002] <> CAST(CONVERT(bigint, [D_SAP_ZCA1D_Z002]) AS nvarchar(50));
PRINT N'01.07 PP_SapMaterial.Z002 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 01.08 PP_SapManhour.D_SAP_ZPBLD_Z002 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapManhour]
SET [D_SAP_ZPBLD_Z002] = CAST(CONVERT(bigint, [D_SAP_ZPBLD_Z002]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_ZPBLD_Z002]) = 0
  AND LEN([D_SAP_ZPBLD_Z002]) > 10
  AND [D_SAP_ZPBLD_Z002] <> CAST(CONVERT(bigint, [D_SAP_ZPBLD_Z002]) AS nvarchar(50));
PRINT N'01.08 PP_SapManhour.Z002 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 01.09 PP_SapEcnSub_TEMP 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapEcnSub_TEMP]
SET [D_SAP_ZPABD_S002] = CAST(CONVERT(bigint, [D_SAP_ZPABD_S002]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_ZPABD_S002]) = 0
  AND LEN([D_SAP_ZPABD_S002]) > 10
  AND [D_SAP_ZPABD_S002] <> CAST(CONVERT(bigint, [D_SAP_ZPABD_S002]) AS nvarchar(50));
PRINT N'01.09 PP_SapEcnSub_TEMP.S002 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';

UPDATE [Sap_Data].[dbo].[PP_SapEcnSub_TEMP]
SET [D_SAP_ZPABD_S003] = CAST(CONVERT(bigint, [D_SAP_ZPABD_S003]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_ZPABD_S003]) = 0
  AND LEN([D_SAP_ZPABD_S003]) > 10
  AND [D_SAP_ZPABD_S003] <> CAST(CONVERT(bigint, [D_SAP_ZPABD_S003]) AS nvarchar(50));
PRINT N'01.09 PP_SapEcnSub_TEMP.S003 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';

UPDATE [Sap_Data].[dbo].[PP_SapEcnSub_TEMP]
SET [D_SAP_ZPABD_S004] = CAST(CONVERT(bigint, [D_SAP_ZPABD_S004]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_ZPABD_S004]) = 0
  AND LEN([D_SAP_ZPABD_S004]) > 10
  AND [D_SAP_ZPABD_S004] <> CAST(CONVERT(bigint, [D_SAP_ZPABD_S004]) AS nvarchar(50));
PRINT N'01.09 PP_SapEcnSub_TEMP.S004 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';

UPDATE [Sap_Data].[dbo].[PP_SapEcnSub_TEMP]
SET [D_SAP_ZPABD_S008] = CAST(CONVERT(bigint, [D_SAP_ZPABD_S008]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_ZPABD_S008]) = 0
  AND LEN([D_SAP_ZPABD_S008]) > 10
  AND [D_SAP_ZPABD_S008] <> CAST(CONVERT(bigint, [D_SAP_ZPABD_S008]) AS nvarchar(50));
PRINT N'01.09 PP_SapEcnSub_TEMP.S008 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 01.10 PP_SapOrder_TEMP.D_SAP_COOIS_C003 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapOrder_TEMP]
SET [D_SAP_COOIS_C003] = CAST(CONVERT(bigint, [D_SAP_COOIS_C003]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_COOIS_C003]) = 0
  AND LEN([D_SAP_COOIS_C003]) > 10
  AND [D_SAP_COOIS_C003] <> CAST(CONVERT(bigint, [D_SAP_COOIS_C003]) AS nvarchar(50));
PRINT N'01.10 PP_SapOrder_TEMP.C003 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 01.11 PP_SapMaterial_TEMP.D_SAP_ZCA1D_Z002 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapMaterial_TEMP]
SET [D_SAP_ZCA1D_Z002] = CAST(CONVERT(bigint, [D_SAP_ZCA1D_Z002]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_ZCA1D_Z002]) = 0
  AND LEN([D_SAP_ZCA1D_Z002]) > 10
  AND [D_SAP_ZCA1D_Z002] <> CAST(CONVERT(bigint, [D_SAP_ZCA1D_Z002]) AS nvarchar(50));
PRINT N'01.11 PP_SapMaterial_TEMP.Z002 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 01.12 PP_SapManhour_TEMP.D_SAP_ZPBLD_Z002 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapManhour_TEMP]
SET [D_SAP_ZPBLD_Z002] = CAST(CONVERT(bigint, [D_SAP_ZPBLD_Z002]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_ZPBLD_Z002]) = 0
  AND LEN([D_SAP_ZPBLD_Z002]) > 10
  AND [D_SAP_ZPBLD_Z002] <> CAST(CONVERT(bigint, [D_SAP_ZPBLD_Z002]) AS nvarchar(50));
PRINT N'01.12 PP_SapManhour_TEMP.Z002 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO
