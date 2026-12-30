-- ========================================
-- 项目名称：节拍·Takt.DataSync
-- 文件名称：08-leanfine-strip-leading-zeros.sql
-- 创建时间：2026-12-29
-- 创建人：Takt365(Cursor AI)
-- 脚本名称：LeanFine_Pord 去除物料前导 0
-- 执行顺序：80
-- 功能说明：
--   LeanFine 侧对全部纯数字物料号去掉前导 0，不限制长度大于 10。
--   与 Sap_Data 规则不同，这里保持原脚本条件。
--   只更新去掉前导 0 后值已变化的行。空值不转换。
-- 涉及库表：
--   LeanFine_Pord.dbo.PP_SapEcnSub
--   LeanFine_Pord.dbo.PP_SapOrder
--   LeanFine_Pord.dbo.PP_SapOrderSerial
--   LeanFine_Pord.dbo.PP_SapMaterial
--   LeanFine_Pord.dbo.PP_SapManhour
-- 日志说明：每步 PRINT 影响行数。单独一行的 GO 拆成一批。
-- ========================================

SET XACT_ABORT ON;
GO

-- 08.01 PP_SapEcnSub.S002 去除前导 0
UPDATE [LeanFine_Pord].[dbo].[PP_SapEcnSub]
SET [D_SAP_ZPABD_S002] = CAST(CONVERT(bigint, [D_SAP_ZPABD_S002]) AS nvarchar(50))
WHERE NULLIF([D_SAP_ZPABD_S002], N'') IS NOT NULL
  AND PATINDEX(N'%[^0-9]%', [D_SAP_ZPABD_S002]) = 0
  AND [D_SAP_ZPABD_S002] <> CAST(CONVERT(bigint, [D_SAP_ZPABD_S002]) AS nvarchar(50));
PRINT N'08.01 PP_SapEcnSub.S002 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 08.02 PP_SapEcnSub.S003 去除前导 0
UPDATE [LeanFine_Pord].[dbo].[PP_SapEcnSub]
SET [D_SAP_ZPABD_S003] = CAST(CONVERT(bigint, [D_SAP_ZPABD_S003]) AS nvarchar(50))
WHERE NULLIF([D_SAP_ZPABD_S003], N'') IS NOT NULL
  AND PATINDEX(N'%[^0-9]%', [D_SAP_ZPABD_S003]) = 0
  AND [D_SAP_ZPABD_S003] <> CAST(CONVERT(bigint, [D_SAP_ZPABD_S003]) AS nvarchar(50));
PRINT N'08.02 PP_SapEcnSub.S003 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 08.03 PP_SapEcnSub.S004 去除前导 0
UPDATE [LeanFine_Pord].[dbo].[PP_SapEcnSub]
SET [D_SAP_ZPABD_S004] = CAST(CONVERT(bigint, [D_SAP_ZPABD_S004]) AS nvarchar(50))
WHERE NULLIF([D_SAP_ZPABD_S004], N'') IS NOT NULL
  AND PATINDEX(N'%[^0-9]%', [D_SAP_ZPABD_S004]) = 0
  AND [D_SAP_ZPABD_S004] <> CAST(CONVERT(bigint, [D_SAP_ZPABD_S004]) AS nvarchar(50));
PRINT N'08.03 PP_SapEcnSub.S004 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 08.04 PP_SapEcnSub.S008 去除前导 0
UPDATE [LeanFine_Pord].[dbo].[PP_SapEcnSub]
SET [D_SAP_ZPABD_S008] = CAST(CONVERT(bigint, [D_SAP_ZPABD_S008]) AS nvarchar(50))
WHERE NULLIF([D_SAP_ZPABD_S008], N'') IS NOT NULL
  AND PATINDEX(N'%[^0-9]%', [D_SAP_ZPABD_S008]) = 0
  AND [D_SAP_ZPABD_S008] <> CAST(CONVERT(bigint, [D_SAP_ZPABD_S008]) AS nvarchar(50));
PRINT N'08.04 PP_SapEcnSub.S008 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 08.05 PP_SapOrder.C003 去除前导 0
UPDATE [LeanFine_Pord].[dbo].[PP_SapOrder]
SET [D_SAP_COOIS_C003] = CAST(CONVERT(bigint, [D_SAP_COOIS_C003]) AS nvarchar(50))
WHERE NULLIF([D_SAP_COOIS_C003], N'') IS NOT NULL
  AND PATINDEX(N'%[^0-9]%', [D_SAP_COOIS_C003]) = 0
  AND [D_SAP_COOIS_C003] <> CAST(CONVERT(bigint, [D_SAP_COOIS_C003]) AS nvarchar(50));
PRINT N'08.05 PP_SapOrder.C003 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 08.06 PP_SapOrderSerial.C003 去除前导 0
UPDATE [LeanFine_Pord].[dbo].[PP_SapOrderSerial]
SET [D_SAP_SER05_C003] = CAST(CONVERT(bigint, [D_SAP_SER05_C003]) AS nvarchar(50))
WHERE NULLIF([D_SAP_SER05_C003], N'') IS NOT NULL
  AND PATINDEX(N'%[^0-9]%', [D_SAP_SER05_C003]) = 0
  AND [D_SAP_SER05_C003] <> CAST(CONVERT(bigint, [D_SAP_SER05_C003]) AS nvarchar(50));
PRINT N'08.06 PP_SapOrderSerial.C003 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 08.07 PP_SapMaterial.Z002 去除前导 0
UPDATE [LeanFine_Pord].[dbo].[PP_SapMaterial]
SET [D_SAP_ZCA1D_Z002] = CAST(CONVERT(bigint, [D_SAP_ZCA1D_Z002]) AS nvarchar(50))
WHERE NULLIF([D_SAP_ZCA1D_Z002], N'') IS NOT NULL
  AND PATINDEX(N'%[^0-9]%', [D_SAP_ZCA1D_Z002]) = 0
  AND [D_SAP_ZCA1D_Z002] <> CAST(CONVERT(bigint, [D_SAP_ZCA1D_Z002]) AS nvarchar(50));
PRINT N'08.07 PP_SapMaterial.Z002 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 08.08 PP_SapManhour.Z002 去除前导 0
UPDATE [LeanFine_Pord].[dbo].[PP_SapManhour]
SET [D_SAP_ZPBLD_Z002] = CAST(CONVERT(bigint, [D_SAP_ZPBLD_Z002]) AS nvarchar(50))
WHERE NULLIF([D_SAP_ZPBLD_Z002], N'') IS NOT NULL
  AND PATINDEX(N'%[^0-9]%', [D_SAP_ZPBLD_Z002]) = 0
  AND [D_SAP_ZPBLD_Z002] <> CAST(CONVERT(bigint, [D_SAP_ZPBLD_Z002]) AS nvarchar(50));
PRINT N'08.08 PP_SapManhour.Z002 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO
