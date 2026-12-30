-- ========================================
-- 项目名称：节拍·Takt.DataSync
-- 文件名称：00-all.sql
-- 创建时间：2026-12-29
-- 创建人：Takt365(Cursor AI)
-- 脚本名称：Sap_Data 到 LeanFine_Pord 全量同步
-- 执行顺序：0
-- 功能说明：按 01 到 12 的顺序一次执行全部步骤。顺序与原作业脚本一致。分文件导入时按编号顺序执行。
-- 日志说明：每步 PRINT 影响行数。单独一行的 GO 拆成一批。
-- ========================================


-- >>> 01-sap-clean-leading-zeros.sql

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


-- >>> 02-sap-clean-orders-material-Ecn.sql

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


-- >>> 03-sap-apply-temp.sql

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


-- >>> 04-leanfine-sync-Ecn.sql

-- ========================================
-- 项目名称：节拍·Takt.DataSync
-- 文件名称：04-leanfine-sync-Ecn.sql
-- 创建时间：2026-12-29
-- 创建人：Takt365(Cursor AI)
-- 脚本名称：LeanFine_Pord 同步设变
-- 执行顺序：40
-- 功能说明：
--   按原脚本顺序，先同步设变子件，再同步设变主表。
--   用 MERGE 代替整表删除再插入。已有行保留原 GUID。
--   只更新业务字段已变化的行。源端消失的业务键保留不动。
--   设变日期截成 10 位，第 6 列截成 20 位。
--   子件按 S001 到 S016 匹配。匹配前按 LeanFine 规则去掉纯数字前导 0，避免第 08 步去 0 后主键漂移。
--   S007、S011 截成 40 位，备注截成 400 位，对齐 LeanFine 列长。
-- 涉及库表：
--   LeanFine_Pord.dbo.PP_SapEcnSub / PP_SapEcn
--   Sap_Data.dbo.PP_SapEcnSub / PP_SapEcn
-- 日志说明：每步 PRINT 影响行数。单独一行的 GO 拆成一批。
-- ========================================

SET XACT_ABORT ON;
GO

-- 04.00 目标设变子件按 16 列去重，保留最大 GUID
;WITH dup AS
(
    SELECT ROW_NUMBER() OVER
    (
        PARTITION BY
            ISNULL([D_SAP_ZPABD_S001], N''),
            ISNULL(CASE
                WHEN NULLIF([D_SAP_ZPABD_S002], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', [D_SAP_ZPABD_S002]) = 0
                THEN CAST(CONVERT(bigint, [D_SAP_ZPABD_S002]) AS nvarchar(50))
                ELSE [D_SAP_ZPABD_S002]
            END, N''),
            ISNULL(CASE
                WHEN NULLIF([D_SAP_ZPABD_S003], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', [D_SAP_ZPABD_S003]) = 0
                THEN CAST(CONVERT(bigint, [D_SAP_ZPABD_S003]) AS nvarchar(50))
                ELSE [D_SAP_ZPABD_S003]
            END, N''),
            ISNULL(CASE
                WHEN NULLIF([D_SAP_ZPABD_S004], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', [D_SAP_ZPABD_S004]) = 0
                THEN CAST(CONVERT(bigint, [D_SAP_ZPABD_S004]) AS nvarchar(50))
                ELSE [D_SAP_ZPABD_S004]
            END, N''),
            ISNULL([D_SAP_ZPABD_S005], N''),
            ISNULL([D_SAP_ZPABD_S006], N''),
            LEFT(ISNULL([D_SAP_ZPABD_S007], N''), 40),
            ISNULL(CASE
                WHEN NULLIF([D_SAP_ZPABD_S008], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', [D_SAP_ZPABD_S008]) = 0
                THEN CAST(CONVERT(bigint, [D_SAP_ZPABD_S008]) AS nvarchar(50))
                ELSE [D_SAP_ZPABD_S008]
            END, N''),
            ISNULL([D_SAP_ZPABD_S009], N''),
            ISNULL([D_SAP_ZPABD_S010], N''),
            LEFT(ISNULL([D_SAP_ZPABD_S011], N''), 40),
            ISNULL([D_SAP_ZPABD_S012], N''),
            ISNULL([D_SAP_ZPABD_S013], N''),
            ISNULL([D_SAP_ZPABD_S014], N''),
            ISNULL([D_SAP_ZPABD_S015], N''),
            ISNULL([D_SAP_ZPABD_S016], N'')
        ORDER BY [GUID] DESC
    ) AS rn
    FROM [LeanFine_Pord].[dbo].[PP_SapEcnSub]
)
DELETE FROM dup
WHERE rn > 1;
PRINT N'04.00 LeanFine PP_SapEcnSub 去重删除：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 04.01 按业务键同步设变子件
BEGIN TRY
    BEGIN TRAN;

    ;WITH src AS
    (
        SELECT
            src0.[GUID],
            ISNULL(src0.[D_SAP_ZPABD_S001], N'') AS [D_SAP_ZPABD_S001],
            ISNULL(CASE
                WHEN NULLIF(src0.[D_SAP_ZPABD_S002], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', src0.[D_SAP_ZPABD_S002]) = 0
                THEN CAST(CONVERT(bigint, src0.[D_SAP_ZPABD_S002]) AS nvarchar(50))
                ELSE src0.[D_SAP_ZPABD_S002]
            END, N'') AS [D_SAP_ZPABD_S002],
            ISNULL(CASE
                WHEN NULLIF(src0.[D_SAP_ZPABD_S003], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', src0.[D_SAP_ZPABD_S003]) = 0
                THEN CAST(CONVERT(bigint, src0.[D_SAP_ZPABD_S003]) AS nvarchar(50))
                ELSE src0.[D_SAP_ZPABD_S003]
            END, N'') AS [D_SAP_ZPABD_S003],
            ISNULL(CASE
                WHEN NULLIF(src0.[D_SAP_ZPABD_S004], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', src0.[D_SAP_ZPABD_S004]) = 0
                THEN CAST(CONVERT(bigint, src0.[D_SAP_ZPABD_S004]) AS nvarchar(50))
                ELSE src0.[D_SAP_ZPABD_S004]
            END, N'') AS [D_SAP_ZPABD_S004],
            ISNULL(src0.[D_SAP_ZPABD_S005], N'') AS [D_SAP_ZPABD_S005],
            ISNULL(src0.[D_SAP_ZPABD_S006], N'') AS [D_SAP_ZPABD_S006],
            LEFT(ISNULL(src0.[D_SAP_ZPABD_S007], N''), 40) AS [D_SAP_ZPABD_S007],
            ISNULL(CASE
                WHEN NULLIF(src0.[D_SAP_ZPABD_S008], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', src0.[D_SAP_ZPABD_S008]) = 0
                THEN CAST(CONVERT(bigint, src0.[D_SAP_ZPABD_S008]) AS nvarchar(50))
                ELSE src0.[D_SAP_ZPABD_S008]
            END, N'') AS [D_SAP_ZPABD_S008],
            ISNULL(src0.[D_SAP_ZPABD_S009], N'') AS [D_SAP_ZPABD_S009],
            ISNULL(src0.[D_SAP_ZPABD_S010], N'') AS [D_SAP_ZPABD_S010],
            LEFT(ISNULL(src0.[D_SAP_ZPABD_S011], N''), 40) AS [D_SAP_ZPABD_S011],
            ISNULL(src0.[D_SAP_ZPABD_S012], N'') AS [D_SAP_ZPABD_S012],
            ISNULL(src0.[D_SAP_ZPABD_S013], N'') AS [D_SAP_ZPABD_S013],
            ISNULL(src0.[D_SAP_ZPABD_S014], N'') AS [D_SAP_ZPABD_S014],
            ISNULL(src0.[D_SAP_ZPABD_S015], N'') AS [D_SAP_ZPABD_S015],
            ISNULL(src0.[D_SAP_ZPABD_S016], N'') AS [D_SAP_ZPABD_S016],
            src0.[D_SAP_ZPABD_S017],
            src0.[isDelete],
            LEFT(src0.[Remark], 400) AS [Remark],
            src0.[Creator],
            src0.[CreateTime],
            src0.[Modifier],
            src0.[ModifyTime],
            ROW_NUMBER() OVER
            (
                PARTITION BY
                    ISNULL(src0.[D_SAP_ZPABD_S001], N''),
                    ISNULL(CASE
                        WHEN NULLIF(src0.[D_SAP_ZPABD_S002], N'') IS NOT NULL
                         AND PATINDEX(N'%[^0-9]%', src0.[D_SAP_ZPABD_S002]) = 0
                        THEN CAST(CONVERT(bigint, src0.[D_SAP_ZPABD_S002]) AS nvarchar(50))
                        ELSE src0.[D_SAP_ZPABD_S002]
                    END, N''),
                    ISNULL(CASE
                        WHEN NULLIF(src0.[D_SAP_ZPABD_S003], N'') IS NOT NULL
                         AND PATINDEX(N'%[^0-9]%', src0.[D_SAP_ZPABD_S003]) = 0
                        THEN CAST(CONVERT(bigint, src0.[D_SAP_ZPABD_S003]) AS nvarchar(50))
                        ELSE src0.[D_SAP_ZPABD_S003]
                    END, N''),
                    ISNULL(CASE
                        WHEN NULLIF(src0.[D_SAP_ZPABD_S004], N'') IS NOT NULL
                         AND PATINDEX(N'%[^0-9]%', src0.[D_SAP_ZPABD_S004]) = 0
                        THEN CAST(CONVERT(bigint, src0.[D_SAP_ZPABD_S004]) AS nvarchar(50))
                        ELSE src0.[D_SAP_ZPABD_S004]
                    END, N''),
                    ISNULL(src0.[D_SAP_ZPABD_S005], N''),
                    ISNULL(src0.[D_SAP_ZPABD_S006], N''),
                    LEFT(ISNULL(src0.[D_SAP_ZPABD_S007], N''), 40),
                    ISNULL(CASE
                        WHEN NULLIF(src0.[D_SAP_ZPABD_S008], N'') IS NOT NULL
                         AND PATINDEX(N'%[^0-9]%', src0.[D_SAP_ZPABD_S008]) = 0
                        THEN CAST(CONVERT(bigint, src0.[D_SAP_ZPABD_S008]) AS nvarchar(50))
                        ELSE src0.[D_SAP_ZPABD_S008]
                    END, N''),
                    ISNULL(src0.[D_SAP_ZPABD_S009], N''),
                    ISNULL(src0.[D_SAP_ZPABD_S010], N''),
                    LEFT(ISNULL(src0.[D_SAP_ZPABD_S011], N''), 40),
                    ISNULL(src0.[D_SAP_ZPABD_S012], N''),
                    ISNULL(src0.[D_SAP_ZPABD_S013], N''),
                    ISNULL(src0.[D_SAP_ZPABD_S014], N''),
                    ISNULL(src0.[D_SAP_ZPABD_S015], N''),
                    ISNULL(src0.[D_SAP_ZPABD_S016], N'')
                ORDER BY src0.[GUID] DESC
            ) AS rn
        FROM [Sap_Data].[dbo].[PP_SapEcnSub] AS src0
    )
    MERGE [LeanFine_Pord].[dbo].[PP_SapEcnSub] AS dest
    USING
    (
        SELECT *
        FROM src
        WHERE rn = 1
    ) AS src
        ON ISNULL(dest.[D_SAP_ZPABD_S001], N'') = src.[D_SAP_ZPABD_S001]
       AND ISNULL(CASE
                WHEN NULLIF(dest.[D_SAP_ZPABD_S002], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', dest.[D_SAP_ZPABD_S002]) = 0
                THEN CAST(CONVERT(bigint, dest.[D_SAP_ZPABD_S002]) AS nvarchar(50))
                ELSE dest.[D_SAP_ZPABD_S002]
            END, N'') = src.[D_SAP_ZPABD_S002]
       AND ISNULL(CASE
                WHEN NULLIF(dest.[D_SAP_ZPABD_S003], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', dest.[D_SAP_ZPABD_S003]) = 0
                THEN CAST(CONVERT(bigint, dest.[D_SAP_ZPABD_S003]) AS nvarchar(50))
                ELSE dest.[D_SAP_ZPABD_S003]
            END, N'') = src.[D_SAP_ZPABD_S003]
       AND ISNULL(CASE
                WHEN NULLIF(dest.[D_SAP_ZPABD_S004], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', dest.[D_SAP_ZPABD_S004]) = 0
                THEN CAST(CONVERT(bigint, dest.[D_SAP_ZPABD_S004]) AS nvarchar(50))
                ELSE dest.[D_SAP_ZPABD_S004]
            END, N'') = src.[D_SAP_ZPABD_S004]
       AND ISNULL(dest.[D_SAP_ZPABD_S005], N'') = src.[D_SAP_ZPABD_S005]
       AND ISNULL(dest.[D_SAP_ZPABD_S006], N'') = src.[D_SAP_ZPABD_S006]
       AND LEFT(ISNULL(dest.[D_SAP_ZPABD_S007], N''), 40) = src.[D_SAP_ZPABD_S007]
       AND ISNULL(CASE
                WHEN NULLIF(dest.[D_SAP_ZPABD_S008], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', dest.[D_SAP_ZPABD_S008]) = 0
                THEN CAST(CONVERT(bigint, dest.[D_SAP_ZPABD_S008]) AS nvarchar(50))
                ELSE dest.[D_SAP_ZPABD_S008]
            END, N'') = src.[D_SAP_ZPABD_S008]
       AND ISNULL(dest.[D_SAP_ZPABD_S009], N'') = src.[D_SAP_ZPABD_S009]
       AND ISNULL(dest.[D_SAP_ZPABD_S010], N'') = src.[D_SAP_ZPABD_S010]
       AND LEFT(ISNULL(dest.[D_SAP_ZPABD_S011], N''), 40) = src.[D_SAP_ZPABD_S011]
       AND ISNULL(dest.[D_SAP_ZPABD_S012], N'') = src.[D_SAP_ZPABD_S012]
       AND ISNULL(dest.[D_SAP_ZPABD_S013], N'') = src.[D_SAP_ZPABD_S013]
       AND ISNULL(dest.[D_SAP_ZPABD_S014], N'') = src.[D_SAP_ZPABD_S014]
       AND ISNULL(dest.[D_SAP_ZPABD_S015], N'') = src.[D_SAP_ZPABD_S015]
       AND ISNULL(dest.[D_SAP_ZPABD_S016], N'') = src.[D_SAP_ZPABD_S016]
    WHEN MATCHED AND EXISTS
    (
        SELECT dest.[D_SAP_ZPABD_S002], dest.[D_SAP_ZPABD_S003], dest.[D_SAP_ZPABD_S004], dest.[D_SAP_ZPABD_S008],
               dest.[D_SAP_ZPABD_S017], dest.[IsDeleted], dest.[Remark], dest.[Creator], dest.[CreateDate], dest.[Modifier], dest.[ModifyDate]
        EXCEPT
        SELECT src.[D_SAP_ZPABD_S002], src.[D_SAP_ZPABD_S003], src.[D_SAP_ZPABD_S004], src.[D_SAP_ZPABD_S008],
               src.[D_SAP_ZPABD_S017], src.[isDelete], src.[Remark], src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
    ) THEN
        UPDATE SET
            dest.[D_SAP_ZPABD_S002] = src.[D_SAP_ZPABD_S002],
            dest.[D_SAP_ZPABD_S003] = src.[D_SAP_ZPABD_S003],
            dest.[D_SAP_ZPABD_S004] = src.[D_SAP_ZPABD_S004],
            dest.[D_SAP_ZPABD_S008] = src.[D_SAP_ZPABD_S008],
            dest.[D_SAP_ZPABD_S017] = src.[D_SAP_ZPABD_S017],
            dest.[IsDeleted] = src.[isDelete],
            dest.[Remark] = src.[Remark],
            dest.[Creator] = src.[Creator],
            dest.[CreateDate] = src.[CreateTime],
            dest.[Modifier] = src.[Modifier],
            dest.[ModifyDate] = src.[ModifyTime]
    WHEN NOT MATCHED BY TARGET THEN
        INSERT
        (
            [GUID],
            [D_SAP_ZPABD_S001], [D_SAP_ZPABD_S002], [D_SAP_ZPABD_S003], [D_SAP_ZPABD_S004],
            [D_SAP_ZPABD_S005], [D_SAP_ZPABD_S006], [D_SAP_ZPABD_S007], [D_SAP_ZPABD_S008],
            [D_SAP_ZPABD_S009], [D_SAP_ZPABD_S010], [D_SAP_ZPABD_S011], [D_SAP_ZPABD_S012],
            [D_SAP_ZPABD_S013], [D_SAP_ZPABD_S014], [D_SAP_ZPABD_S015], [D_SAP_ZPABD_S016],
            [D_SAP_ZPABD_S017],
            [UDF01], [UDF02], [UDF03], [UDF04], [UDF05], [UDF06],
            [UDF51], [UDF52], [UDF53], [UDF54], [UDF55], [UDF56],
            [IsDeleted], [Remark], [Creator], [CreateDate], [Modifier], [ModifyDate]
        )
        VALUES
        (
            NEWID(),
            src.[D_SAP_ZPABD_S001], src.[D_SAP_ZPABD_S002], src.[D_SAP_ZPABD_S003], src.[D_SAP_ZPABD_S004],
            src.[D_SAP_ZPABD_S005], src.[D_SAP_ZPABD_S006], src.[D_SAP_ZPABD_S007], src.[D_SAP_ZPABD_S008],
            src.[D_SAP_ZPABD_S009], src.[D_SAP_ZPABD_S010], src.[D_SAP_ZPABD_S011], src.[D_SAP_ZPABD_S012],
            src.[D_SAP_ZPABD_S013], src.[D_SAP_ZPABD_S014], src.[D_SAP_ZPABD_S015], src.[D_SAP_ZPABD_S016],
            src.[D_SAP_ZPABD_S017],
            N'', N'', N'', N'', N'', N'',
            0, 0, 0, 0, 0, 0,
            src.[isDelete], src.[Remark], src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
        )
    PRINT N'04.01 PP_SapEcnSub MERGE：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';

    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO

-- 04.02 按设变号同步设变主表
BEGIN TRY
    BEGIN TRAN;

    ;WITH src AS
    (
        SELECT
            src0.[GUID],
            ISNULL(src0.[D_SAP_ZPABD_Z001], N'') AS [D_SAP_ZPABD_Z001],
            LEFT(ISNULL(src0.[D_SAP_ZPABD_Z002], N''), 10) AS [D_SAP_ZPABD_Z002],
            src0.[D_SAP_ZPABD_Z003],
            src0.[D_SAP_ZPABD_Z004],
            src0.[D_SAP_ZPABD_Z005],
            LEFT(ISNULL(src0.[D_SAP_ZPABD_Z006], N''), 20) AS [D_SAP_ZPABD_Z006],
            src0.[D_SAP_ZPABD_Z007], src0.[D_SAP_ZPABD_Z008], src0.[D_SAP_ZPABD_Z009], src0.[D_SAP_ZPABD_Z010],
            src0.[D_SAP_ZPABD_Z011], src0.[D_SAP_ZPABD_Z012], src0.[D_SAP_ZPABD_Z013], src0.[D_SAP_ZPABD_Z014],
            src0.[D_SAP_ZPABD_Z015], src0.[D_SAP_ZPABD_Z016], src0.[D_SAP_ZPABD_Z017], src0.[D_SAP_ZPABD_Z018],
            src0.[D_SAP_ZPABD_Z019], src0.[D_SAP_ZPABD_Z020], src0.[D_SAP_ZPABD_Z021], src0.[D_SAP_ZPABD_Z022],
            src0.[D_SAP_ZPABD_Z023], src0.[D_SAP_ZPABD_Z024], src0.[D_SAP_ZPABD_Z025], src0.[D_SAP_ZPABD_Z026],
            src0.[D_SAP_ZPABD_Z027],
            src0.[isDelete], LEFT(src0.[Remark], 400) AS [Remark], src0.[Creator], src0.[CreateTime], src0.[Modifier], src0.[ModifyTime],
            ROW_NUMBER() OVER (PARTITION BY ISNULL(src0.[D_SAP_ZPABD_Z001], N'') ORDER BY src0.[GUID] DESC) AS rn
        FROM [Sap_Data].[dbo].[PP_SapEcn] AS src0
    )
    MERGE [LeanFine_Pord].[dbo].[PP_SapEcn] AS dest
    USING
    (
        SELECT *
        FROM src
        WHERE rn = 1
    ) AS src
        ON ISNULL(dest.[D_SAP_ZPABD_Z001], N'') = src.[D_SAP_ZPABD_Z001]
    WHEN MATCHED AND EXISTS
    (
        SELECT
            dest.[D_SAP_ZPABD_Z002], dest.[D_SAP_ZPABD_Z003], dest.[D_SAP_ZPABD_Z004], dest.[D_SAP_ZPABD_Z005],
            dest.[D_SAP_ZPABD_Z006], dest.[D_SAP_ZPABD_Z007], dest.[D_SAP_ZPABD_Z008], dest.[D_SAP_ZPABD_Z009],
            dest.[D_SAP_ZPABD_Z010], dest.[D_SAP_ZPABD_Z011], dest.[D_SAP_ZPABD_Z012], dest.[D_SAP_ZPABD_Z013],
            dest.[D_SAP_ZPABD_Z014], dest.[D_SAP_ZPABD_Z015], dest.[D_SAP_ZPABD_Z016], dest.[D_SAP_ZPABD_Z017],
            dest.[D_SAP_ZPABD_Z018], dest.[D_SAP_ZPABD_Z019], dest.[D_SAP_ZPABD_Z020], dest.[D_SAP_ZPABD_Z021],
            dest.[D_SAP_ZPABD_Z022], dest.[D_SAP_ZPABD_Z023], dest.[D_SAP_ZPABD_Z024], dest.[D_SAP_ZPABD_Z025],
            dest.[D_SAP_ZPABD_Z026], dest.[D_SAP_ZPABD_Z027], dest.[isDeleted], dest.[Remark], dest.[Creator],
            dest.[CreateDate], dest.[Modifier], dest.[ModifyDate]
        EXCEPT
        SELECT
            src.[D_SAP_ZPABD_Z002], src.[D_SAP_ZPABD_Z003], src.[D_SAP_ZPABD_Z004], src.[D_SAP_ZPABD_Z005],
            src.[D_SAP_ZPABD_Z006], src.[D_SAP_ZPABD_Z007], src.[D_SAP_ZPABD_Z008], src.[D_SAP_ZPABD_Z009],
            src.[D_SAP_ZPABD_Z010], src.[D_SAP_ZPABD_Z011], src.[D_SAP_ZPABD_Z012], src.[D_SAP_ZPABD_Z013],
            src.[D_SAP_ZPABD_Z014], src.[D_SAP_ZPABD_Z015], src.[D_SAP_ZPABD_Z016], src.[D_SAP_ZPABD_Z017],
            src.[D_SAP_ZPABD_Z018], src.[D_SAP_ZPABD_Z019], src.[D_SAP_ZPABD_Z020], src.[D_SAP_ZPABD_Z021],
            src.[D_SAP_ZPABD_Z022], src.[D_SAP_ZPABD_Z023], src.[D_SAP_ZPABD_Z024], src.[D_SAP_ZPABD_Z025],
            src.[D_SAP_ZPABD_Z026], src.[D_SAP_ZPABD_Z027], src.[isDelete], src.[Remark], src.[Creator],
            src.[CreateTime], src.[Modifier], src.[ModifyTime]
    ) THEN
        UPDATE SET
            dest.[D_SAP_ZPABD_Z002] = src.[D_SAP_ZPABD_Z002],
            dest.[D_SAP_ZPABD_Z003] = src.[D_SAP_ZPABD_Z003],
            dest.[D_SAP_ZPABD_Z004] = src.[D_SAP_ZPABD_Z004],
            dest.[D_SAP_ZPABD_Z005] = src.[D_SAP_ZPABD_Z005],
            dest.[D_SAP_ZPABD_Z006] = src.[D_SAP_ZPABD_Z006],
            dest.[D_SAP_ZPABD_Z007] = src.[D_SAP_ZPABD_Z007],
            dest.[D_SAP_ZPABD_Z008] = src.[D_SAP_ZPABD_Z008],
            dest.[D_SAP_ZPABD_Z009] = src.[D_SAP_ZPABD_Z009],
            dest.[D_SAP_ZPABD_Z010] = src.[D_SAP_ZPABD_Z010],
            dest.[D_SAP_ZPABD_Z011] = src.[D_SAP_ZPABD_Z011],
            dest.[D_SAP_ZPABD_Z012] = src.[D_SAP_ZPABD_Z012],
            dest.[D_SAP_ZPABD_Z013] = src.[D_SAP_ZPABD_Z013],
            dest.[D_SAP_ZPABD_Z014] = src.[D_SAP_ZPABD_Z014],
            dest.[D_SAP_ZPABD_Z015] = src.[D_SAP_ZPABD_Z015],
            dest.[D_SAP_ZPABD_Z016] = src.[D_SAP_ZPABD_Z016],
            dest.[D_SAP_ZPABD_Z017] = src.[D_SAP_ZPABD_Z017],
            dest.[D_SAP_ZPABD_Z018] = src.[D_SAP_ZPABD_Z018],
            dest.[D_SAP_ZPABD_Z019] = src.[D_SAP_ZPABD_Z019],
            dest.[D_SAP_ZPABD_Z020] = src.[D_SAP_ZPABD_Z020],
            dest.[D_SAP_ZPABD_Z021] = src.[D_SAP_ZPABD_Z021],
            dest.[D_SAP_ZPABD_Z022] = src.[D_SAP_ZPABD_Z022],
            dest.[D_SAP_ZPABD_Z023] = src.[D_SAP_ZPABD_Z023],
            dest.[D_SAP_ZPABD_Z024] = src.[D_SAP_ZPABD_Z024],
            dest.[D_SAP_ZPABD_Z025] = src.[D_SAP_ZPABD_Z025],
            dest.[D_SAP_ZPABD_Z026] = src.[D_SAP_ZPABD_Z026],
            dest.[D_SAP_ZPABD_Z027] = src.[D_SAP_ZPABD_Z027],
            dest.[isDeleted] = src.[isDelete],
            dest.[Remark] = src.[Remark],
            dest.[Creator] = src.[Creator],
            dest.[CreateDate] = src.[CreateTime],
            dest.[Modifier] = src.[Modifier],
            dest.[ModifyDate] = src.[ModifyTime]
    WHEN NOT MATCHED BY TARGET THEN
        INSERT
        (
            [GUID],
            [D_SAP_ZPABD_Z001], [D_SAP_ZPABD_Z002], [D_SAP_ZPABD_Z003], [D_SAP_ZPABD_Z004],
            [D_SAP_ZPABD_Z005], [D_SAP_ZPABD_Z006], [D_SAP_ZPABD_Z007], [D_SAP_ZPABD_Z008],
            [D_SAP_ZPABD_Z009], [D_SAP_ZPABD_Z010], [D_SAP_ZPABD_Z011], [D_SAP_ZPABD_Z012],
            [D_SAP_ZPABD_Z013], [D_SAP_ZPABD_Z014], [D_SAP_ZPABD_Z015], [D_SAP_ZPABD_Z016],
            [D_SAP_ZPABD_Z017], [D_SAP_ZPABD_Z018], [D_SAP_ZPABD_Z019], [D_SAP_ZPABD_Z020],
            [D_SAP_ZPABD_Z021], [D_SAP_ZPABD_Z022], [D_SAP_ZPABD_Z023], [D_SAP_ZPABD_Z024],
            [D_SAP_ZPABD_Z025], [D_SAP_ZPABD_Z026], [D_SAP_ZPABD_Z027],
            [UDF01], [UDF02], [UDF03], [UDF04], [UDF05], [UDF06],
            [UDF51], [UDF52], [UDF53], [UDF54], [UDF55], [UDF56],
            [isDeleted], [Remark], [Creator], [CreateDate], [Modifier], [ModifyDate]
        )
        VALUES
        (
            NEWID(),
            src.[D_SAP_ZPABD_Z001], src.[D_SAP_ZPABD_Z002], src.[D_SAP_ZPABD_Z003], src.[D_SAP_ZPABD_Z004],
            src.[D_SAP_ZPABD_Z005], src.[D_SAP_ZPABD_Z006], src.[D_SAP_ZPABD_Z007], src.[D_SAP_ZPABD_Z008],
            src.[D_SAP_ZPABD_Z009], src.[D_SAP_ZPABD_Z010], src.[D_SAP_ZPABD_Z011], src.[D_SAP_ZPABD_Z012],
            src.[D_SAP_ZPABD_Z013], src.[D_SAP_ZPABD_Z014], src.[D_SAP_ZPABD_Z015], src.[D_SAP_ZPABD_Z016],
            src.[D_SAP_ZPABD_Z017], src.[D_SAP_ZPABD_Z018], src.[D_SAP_ZPABD_Z019], src.[D_SAP_ZPABD_Z020],
            src.[D_SAP_ZPABD_Z021], src.[D_SAP_ZPABD_Z022], src.[D_SAP_ZPABD_Z023], src.[D_SAP_ZPABD_Z024],
            src.[D_SAP_ZPABD_Z025], src.[D_SAP_ZPABD_Z026], src.[D_SAP_ZPABD_Z027],
            N'', N'', N'', N'', N'', N'',
            0, 0, 0, 0, 0, 0,
            src.[isDelete], src.[Remark], src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
        )
    PRINT N'04.02 PP_SapEcn MERGE：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';

    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO


-- >>> 05-leanfine-sync-orders-serial.sql

-- ========================================
-- 项目名称：节拍·Takt.DataSync
-- 文件名称：05-leanfine-sync-orders-serial.sql
-- 创建时间：2026-12-29
-- 创建人：Takt365(Cursor AI)
-- 脚本名称：LeanFine_Pord 同步订单和序列号
-- 执行顺序：50
-- 功能说明：
--   按原脚本顺序：先按订单号去掉 Sap_Data 重复订单，再同步 LeanFine 订单，再补序列号。
--   订单用 MERGE：已有行保留 GUID，只回写变化的机种、数量、日期、订单类型。
--   序列号按 订单号+序列号 匹配，只插入新行。目标重复行保留最大 GUID。
--   源端已消失的订单号、序列号保留不动。
-- 涉及库表：
--   Sap_Data.dbo.PP_SapOrders / PP_SapOrderSerial
--   LeanFine_Pord.dbo.PP_SapOrder / PP_SapOrderSerial
-- 日志说明：每步 PRINT 影响行数。单独一行的 GO 拆成一批。
-- ========================================

SET XACT_ABORT ON;
GO

-- 05.01 Sap_Data 订单按订单号去重，保留最大 GUID
;WITH dup AS
(
    SELECT ROW_NUMBER() OVER (PARTITION BY ISNULL([D_SAP_COOIS_C002], N'') ORDER BY [GUID] DESC) AS rn
    FROM [Sap_Data].[dbo].[PP_SapOrders]
)
DELETE FROM dup
WHERE rn > 1;
PRINT N'05.01 PP_SapOrders 按订单号去重：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 05.02 按订单号同步 LeanFine 订单
BEGIN TRY
    BEGIN TRAN;

    MERGE [LeanFine_Pord].[dbo].[PP_SapOrder] AS dest
    USING [Sap_Data].[dbo].[PP_SapOrders] AS src
        ON ISNULL(dest.[D_SAP_COOIS_C002], N'') = ISNULL(src.[D_SAP_COOIS_C002], N'')
    WHEN MATCHED AND EXISTS
    (
        SELECT dest.[D_SAP_COOIS_C004], dest.[D_SAP_COOIS_C005], dest.[D_SAP_COOIS_C006], dest.[D_SAP_COOIS_C009]
        EXCEPT
        SELECT src.[D_SAP_COOIS_C004], src.[D_SAP_COOIS_C005], src.[D_SAP_COOIS_C006], src.[D_SAP_COOIS_C009]
    ) THEN
        UPDATE SET
            dest.[D_SAP_COOIS_C004] = src.[D_SAP_COOIS_C004],
            dest.[D_SAP_COOIS_C005] = src.[D_SAP_COOIS_C005],
            dest.[D_SAP_COOIS_C006] = src.[D_SAP_COOIS_C006],
            dest.[D_SAP_COOIS_C009] = src.[D_SAP_COOIS_C009],
            dest.[Modifier] = N'SQL任务',
            dest.[ModifyDate] = GETDATE()
    WHEN NOT MATCHED BY TARGET THEN
        INSERT
        (
            [GUID],
            [D_SAP_COOIS_C001], [D_SAP_COOIS_C002], [D_SAP_COOIS_C003], [D_SAP_COOIS_C004],
            [D_SAP_COOIS_C005], [D_SAP_COOIS_C006], [D_SAP_COOIS_C007], [D_SAP_COOIS_C008],
            [D_SAP_COOIS_C009],
            [UDF01], [UDF02], [UDF03], [UDF04], [UDF05], [UDF06],
            [UDF51], [UDF52], [UDF53], [UDF54], [UDF55], [UDF56],
            [IsDeleted], [Remark], [Creator], [CreateDate], [Modifier], [ModifyDate]
        )
        VALUES
        (
            NEWID(),
            src.[D_SAP_COOIS_C001], ISNULL(src.[D_SAP_COOIS_C002], N''), src.[D_SAP_COOIS_C003], src.[D_SAP_COOIS_C004],
            src.[D_SAP_COOIS_C005], src.[D_SAP_COOIS_C006], src.[D_SAP_COOIS_C007], src.[D_SAP_COOIS_C008],
            src.[D_SAP_COOIS_C009],
            N'', N'', N'', N'', N'', N'',
            0, 0, 0, 0, 0, 0,
            src.[isDelete], LEFT(src.[Remark], 400), src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
        )
    PRINT N'05.02 PP_SapOrder MERGE：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';

    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO

-- 05.03 目标序列号按订单号+序列号去重，保留最大 GUID
;WITH dup AS
(
    SELECT ROW_NUMBER() OVER
    (
        PARTITION BY ISNULL([D_SAP_SER05_C002], N''), ISNULL([D_SAP_SER05_C004], N'')
        ORDER BY [GUID] DESC
    ) AS rn
    FROM [LeanFine_Pord].[dbo].[PP_SapOrderSerial]
)
DELETE FROM dup
WHERE rn > 1;
PRINT N'05.03 LeanFine PP_SapOrderSerial 去重删除：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 05.04 按订单号+序列号同步序列号。已有行不改，源端消失保留不动。
BEGIN TRY
    BEGIN TRAN;

    MERGE [LeanFine_Pord].[dbo].[PP_SapOrderSerial] AS dest
    USING
    (
        SELECT *
        FROM
        (
            SELECT
                src0.*,
                ROW_NUMBER() OVER
                (
                    PARTITION BY ISNULL(src0.[D_SAP_SER05_C002], N''), ISNULL(src0.[D_SAP_SER05_C004], N'')
                    ORDER BY src0.[GUID] DESC
                ) AS rn
            FROM [Sap_Data].[dbo].[PP_SapOrderSerial] AS src0
        ) AS numbered
        WHERE numbered.rn = 1
    ) AS src
        ON ISNULL(dest.[D_SAP_SER05_C002], N'') = ISNULL(src.[D_SAP_SER05_C002], N'')
       AND ISNULL(dest.[D_SAP_SER05_C004], N'') = ISNULL(src.[D_SAP_SER05_C004], N'')
    WHEN NOT MATCHED BY TARGET THEN
        INSERT
        (
            [GUID],
            [D_SAP_SER05_C001], [D_SAP_SER05_C002], [D_SAP_SER05_C003], [D_SAP_SER05_C004],
            [UDF01], [UDF02], [UDF03], [UDF04], [UDF05], [UDF06],
            [UDF51], [UDF52], [UDF53], [UDF54], [UDF55], [UDF56],
            [IsDeleted], [Remark], [Creator], [CreateDate], [Modifier], [ModifyDate]
        )
        VALUES
        (
            NEWID(),
            src.[D_SAP_SER05_C001], ISNULL(src.[D_SAP_SER05_C002], N''), src.[D_SAP_SER05_C003], ISNULL(src.[D_SAP_SER05_C004], N''),
            N'', N'', N'', N'', N'', N'',
            0, 0, 0, 0, 0, 0,
            src.[isDelete], LEFT(src.[Remark], 400), src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
        )
    PRINT N'05.04 PP_SapOrderSerial MERGE：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';

    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO


-- >>> 06-leanfine-sync-master.sql

-- ========================================
-- 项目名称：节拍·Takt.DataSync
-- 文件名称：06-leanfine-sync-master.sql
-- 创建时间：2026-12-29
-- 创建人：Takt365(Cursor AI)
-- 脚本名称：LeanFine_Pord 同步主数据
-- 执行顺序：60
-- 功能说明：
--   按原脚本顺序：机种仕向、工时、物料、Sap_Data 设变子件去重、INVMB、LeanFine 订单去重、设变完成数量补 0。
--   主数据用 MERGE。已有行保留 GUID，只更新变化字段。源端消失的业务键保留不动。
--   物料已有行保留 LeanFine GUID，新行沿用 Sap_Data GUID。INVMB 只同步成品 FERT。
-- 涉及库表：
--   LeanFine_Pord.dbo.PP_SapModelDest / PP_SapManhour / PP_SapMaterial / PP_SapOrder
--   Sap_Data.dbo.PP_SapModelDest / PP_SapManhour / PP_SapMaterial / PP_SapEcnSub / PP_SapEcn
--   LeanSerial.dbo.DTASSET_INVMB
-- 日志说明：每步 PRINT 影响行数。单独一行的 GO 拆成一批。
-- ========================================

SET XACT_ABORT ON;
GO

-- 06.01 按机种同步机种仕向
BEGIN TRY
    BEGIN TRAN;

    MERGE [LeanFine_Pord].[dbo].[PP_SapModelDest] AS dest
    USING [Sap_Data].[dbo].[PP_SapModelDest] AS src
        ON dest.[D_SAP_DEST_Z001] = src.[D_SAP_DEST_Z001]
    WHEN MATCHED AND EXISTS
    (
        SELECT dest.[D_SAP_DEST_Z002], dest.[D_SAP_DEST_Z003], dest.[IsDeleted], dest.[Remark], dest.[Creator], dest.[CreateDate], dest.[Modifier], dest.[ModifyDate]
        EXCEPT
        SELECT src.[D_SAP_DEST_Z002], src.[D_SAP_DEST_Z003], src.[isDelete], LEFT(src.[Remark], 400), src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
    ) THEN
        UPDATE SET
            dest.[D_SAP_DEST_Z002] = src.[D_SAP_DEST_Z002],
            dest.[D_SAP_DEST_Z003] = src.[D_SAP_DEST_Z003],
            dest.[IsDeleted] = src.[isDelete],
            dest.[Remark] = LEFT(src.[Remark], 400),
            dest.[Creator] = src.[Creator],
            dest.[CreateDate] = src.[CreateTime],
            dest.[Modifier] = src.[Modifier],
            dest.[ModifyDate] = src.[ModifyTime]
    WHEN NOT MATCHED BY TARGET THEN
        INSERT
        (
            [GUID], [D_SAP_DEST_Z001], [D_SAP_DEST_Z002], [D_SAP_DEST_Z003],
            [UDF01], [UDF02], [UDF03], [UDF04], [UDF05], [UDF06],
            [UDF51], [UDF52], [UDF53], [UDF54], [UDF55], [UDF56],
            [IsDeleted], [Remark], [Creator], [CreateDate], [Modifier], [ModifyDate]
        )
        VALUES
        (
            NEWID(), src.[D_SAP_DEST_Z001], src.[D_SAP_DEST_Z002], src.[D_SAP_DEST_Z003],
            N'', N'', N'', N'', N'', N'',
            0, 0, 0, 0, 0, 0,
            src.[isDelete], LEFT(src.[Remark], 400), src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
        )
    PRINT N'06.01 PP_SapModelDest MERGE：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';

    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO

-- 06.02 目标工时按工厂+去前导0物料+工序去重，保留最大 GUID
;WITH dup AS
(
    SELECT ROW_NUMBER() OVER
    (
        PARTITION BY
            [D_SAP_ZPBLD_Z001],
            CASE
                WHEN NULLIF([D_SAP_ZPBLD_Z002], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', [D_SAP_ZPBLD_Z002]) = 0
                THEN CAST(CONVERT(bigint, [D_SAP_ZPBLD_Z002]) AS nvarchar(50))
                ELSE [D_SAP_ZPBLD_Z002]
            END,
            [D_SAP_ZPBLD_Z003]
        ORDER BY [GUID] DESC
    ) AS rn
    FROM [LeanFine_Pord].[dbo].[PP_SapManhour]
)
DELETE FROM dup
WHERE rn > 1;
PRINT N'06.02 LeanFine PP_SapManhour 去重删除：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 06.03 按工厂+物料+工序同步工时
BEGIN TRY
    BEGIN TRAN;

    ;WITH src AS
    (
        SELECT
            src0.[GUID],
            src0.[D_SAP_ZPBLD_Z001],
            CASE
                WHEN NULLIF(src0.[D_SAP_ZPBLD_Z002], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', src0.[D_SAP_ZPBLD_Z002]) = 0
                THEN CAST(CONVERT(bigint, src0.[D_SAP_ZPBLD_Z002]) AS nvarchar(50))
                ELSE src0.[D_SAP_ZPBLD_Z002]
            END AS [D_SAP_ZPBLD_Z002],
            src0.[D_SAP_ZPBLD_Z003],
            src0.[D_SAP_ZPBLD_Z004],
            src0.[D_SAP_ZPBLD_Z005],
            src0.[D_SAP_ZPBLD_Z006],
            src0.[D_SAP_ZPBLD_Z007],
            src0.[D_SAP_ZPBLD_Z008],
            src0.[isDelete],
            LEFT(src0.[Remark], 400) AS [Remark],
            src0.[Creator],
            src0.[CreateTime],
            src0.[Modifier],
            src0.[ModifyTime],
            ROW_NUMBER() OVER
            (
                PARTITION BY
                    src0.[D_SAP_ZPBLD_Z001],
                    CASE
                        WHEN NULLIF(src0.[D_SAP_ZPBLD_Z002], N'') IS NOT NULL
                         AND PATINDEX(N'%[^0-9]%', src0.[D_SAP_ZPBLD_Z002]) = 0
                        THEN CAST(CONVERT(bigint, src0.[D_SAP_ZPBLD_Z002]) AS nvarchar(50))
                        ELSE src0.[D_SAP_ZPBLD_Z002]
                    END,
                    src0.[D_SAP_ZPBLD_Z003]
                ORDER BY src0.[GUID] DESC
            ) AS rn
        FROM [Sap_Data].[dbo].[PP_SapManhour] AS src0
    )
    MERGE [LeanFine_Pord].[dbo].[PP_SapManhour] AS dest
    USING (SELECT * FROM src WHERE rn = 1) AS src
        ON dest.[D_SAP_ZPBLD_Z001] = src.[D_SAP_ZPBLD_Z001]
       AND CASE
                WHEN NULLIF(dest.[D_SAP_ZPBLD_Z002], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', dest.[D_SAP_ZPBLD_Z002]) = 0
                THEN CAST(CONVERT(bigint, dest.[D_SAP_ZPBLD_Z002]) AS nvarchar(50))
                ELSE dest.[D_SAP_ZPBLD_Z002]
            END = src.[D_SAP_ZPBLD_Z002]
       AND dest.[D_SAP_ZPBLD_Z003] = src.[D_SAP_ZPBLD_Z003]
    WHEN MATCHED AND EXISTS
    (
        SELECT dest.[D_SAP_ZPBLD_Z002], dest.[D_SAP_ZPBLD_Z004], dest.[D_SAP_ZPBLD_Z005], dest.[D_SAP_ZPBLD_Z006], dest.[D_SAP_ZPBLD_Z007], dest.[D_SAP_ZPBLD_Z008],
               dest.[IsDeleted], dest.[Remark], dest.[Creator], dest.[CreateDate], dest.[Modifier], dest.[ModifyDate]
        EXCEPT
        SELECT src.[D_SAP_ZPBLD_Z002], src.[D_SAP_ZPBLD_Z004], src.[D_SAP_ZPBLD_Z005], src.[D_SAP_ZPBLD_Z006], src.[D_SAP_ZPBLD_Z007], src.[D_SAP_ZPBLD_Z008],
               src.[isDelete], src.[Remark], src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
    ) THEN
        UPDATE SET
            dest.[D_SAP_ZPBLD_Z002] = src.[D_SAP_ZPBLD_Z002],
            dest.[D_SAP_ZPBLD_Z004] = src.[D_SAP_ZPBLD_Z004],
            dest.[D_SAP_ZPBLD_Z005] = src.[D_SAP_ZPBLD_Z005],
            dest.[D_SAP_ZPBLD_Z006] = src.[D_SAP_ZPBLD_Z006],
            dest.[D_SAP_ZPBLD_Z007] = src.[D_SAP_ZPBLD_Z007],
            dest.[D_SAP_ZPBLD_Z008] = src.[D_SAP_ZPBLD_Z008],
            dest.[IsDeleted] = src.[isDelete],
            dest.[Remark] = src.[Remark],
            dest.[Creator] = src.[Creator],
            dest.[CreateDate] = src.[CreateTime],
            dest.[Modifier] = src.[Modifier],
            dest.[ModifyDate] = src.[ModifyTime]
    WHEN NOT MATCHED BY TARGET THEN
        INSERT
        (
            [GUID],
            [D_SAP_ZPBLD_Z001], [D_SAP_ZPBLD_Z002], [D_SAP_ZPBLD_Z003], [D_SAP_ZPBLD_Z004],
            [D_SAP_ZPBLD_Z005], [D_SAP_ZPBLD_Z006], [D_SAP_ZPBLD_Z007], [D_SAP_ZPBLD_Z008],
            [UDF01], [UDF02], [UDF03], [UDF04], [UDF05], [UDF06],
            [UDF51], [UDF52], [UDF53], [UDF54], [UDF55], [UDF56],
            [IsDeleted], [Remark], [Creator], [CreateDate], [Modifier], [ModifyDate]
        )
        VALUES
        (
            NEWID(),
            src.[D_SAP_ZPBLD_Z001], src.[D_SAP_ZPBLD_Z002], src.[D_SAP_ZPBLD_Z003], src.[D_SAP_ZPBLD_Z004],
            src.[D_SAP_ZPBLD_Z005], src.[D_SAP_ZPBLD_Z006], src.[D_SAP_ZPBLD_Z007], src.[D_SAP_ZPBLD_Z008],
            N'', N'', N'', N'', N'', N'',
            0, 0, 0, 0, 0, 0,
            src.[isDelete], src.[Remark], src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
        )
    PRINT N'06.03 PP_SapManhour MERGE：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';

    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO

-- 06.04 目标物料按去前导0物料号去重，保留最大 GUID
;WITH dup AS
(
    SELECT ROW_NUMBER() OVER
    (
        PARTITION BY
            CASE
                WHEN NULLIF([D_SAP_ZCA1D_Z002], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', [D_SAP_ZCA1D_Z002]) = 0
                THEN CAST(CONVERT(bigint, [D_SAP_ZCA1D_Z002]) AS nvarchar(50))
                ELSE [D_SAP_ZCA1D_Z002]
            END
        ORDER BY [GUID] DESC
    ) AS rn
    FROM [LeanFine_Pord].[dbo].[PP_SapMaterial]
)
DELETE FROM dup
WHERE rn > 1;
PRINT N'06.04 LeanFine PP_SapMaterial 去重删除：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 06.05 按物料号同步物料。已有行保留 LeanFine GUID，新行沿用 Sap_Data GUID。
BEGIN TRY
    BEGIN TRAN;

    MERGE [LeanFine_Pord].[dbo].[PP_SapMaterial] AS dest
    USING
    (
        SELECT
            src0.[GUID],
            src0.[D_SAP_ZCA1D_Z001],
            CASE
                WHEN NULLIF(src0.[D_SAP_ZCA1D_Z002], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', src0.[D_SAP_ZCA1D_Z002]) = 0
                THEN CAST(CONVERT(bigint, src0.[D_SAP_ZCA1D_Z002]) AS nvarchar(50))
                ELSE src0.[D_SAP_ZCA1D_Z002]
            END AS [D_SAP_ZCA1D_Z002],
            src0.[D_SAP_ZCA1D_Z003], src0.[D_SAP_ZCA1D_Z004], src0.[D_SAP_ZCA1D_Z005], src0.[D_SAP_ZCA1D_Z006],
            src0.[D_SAP_ZCA1D_Z007], src0.[D_SAP_ZCA1D_Z008], src0.[D_SAP_ZCA1D_Z009], src0.[D_SAP_ZCA1D_Z010],
            src0.[D_SAP_ZCA1D_Z011], src0.[D_SAP_ZCA1D_Z012], src0.[D_SAP_ZCA1D_Z013], src0.[D_SAP_ZCA1D_Z014],
            src0.[D_SAP_ZCA1D_Z015], src0.[D_SAP_ZCA1D_Z016], src0.[D_SAP_ZCA1D_Z017], src0.[D_SAP_ZCA1D_Z018],
            CASE WHEN src0.[D_SAP_ZCA1D_Z010] = N'E' THEN N'' ELSE src0.[D_SAP_ZCA1D_Z019] END AS [D_SAP_ZCA1D_Z019],
            src0.[D_SAP_ZCA1D_Z020], src0.[D_SAP_ZCA1D_Z021], src0.[D_SAP_ZCA1D_Z022], src0.[D_SAP_ZCA1D_Z023],
            src0.[D_SAP_ZCA1D_Z024], src0.[D_SAP_ZCA1D_Z025], src0.[D_SAP_ZCA1D_Z026], src0.[D_SAP_ZCA1D_Z027],
            src0.[D_SAP_ZCA1D_Z028], src0.[D_SAP_ZCA1D_Z029], src0.[D_SAP_ZCA1D_Z030], src0.[D_SAP_ZCA1D_Z031],
            src0.[D_SAP_ZCA1D_Z032], src0.[D_SAP_ZCA1D_Z033], src0.[D_SAP_ZCA1D_Z034],
            src0.[isDelete], LEFT(src0.[Remark], 400) AS [Remark], src0.[Creator], src0.[CreateTime], src0.[Modifier], src0.[ModifyTime]
        FROM [Sap_Data].[dbo].[PP_SapMaterial] AS src0
    ) AS src
        ON CASE
                WHEN NULLIF(dest.[D_SAP_ZCA1D_Z002], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', dest.[D_SAP_ZCA1D_Z002]) = 0
                THEN CAST(CONVERT(bigint, dest.[D_SAP_ZCA1D_Z002]) AS nvarchar(50))
                ELSE dest.[D_SAP_ZCA1D_Z002]
            END = src.[D_SAP_ZCA1D_Z002]
    WHEN MATCHED AND EXISTS
    (
        SELECT
            dest.[D_SAP_ZCA1D_Z001], dest.[D_SAP_ZCA1D_Z002], dest.[D_SAP_ZCA1D_Z003], dest.[D_SAP_ZCA1D_Z004], dest.[D_SAP_ZCA1D_Z005],
            dest.[D_SAP_ZCA1D_Z006], dest.[D_SAP_ZCA1D_Z007], dest.[D_SAP_ZCA1D_Z008], dest.[D_SAP_ZCA1D_Z009], dest.[D_SAP_ZCA1D_Z010],
            dest.[D_SAP_ZCA1D_Z011], dest.[D_SAP_ZCA1D_Z012], dest.[D_SAP_ZCA1D_Z013], dest.[D_SAP_ZCA1D_Z014], dest.[D_SAP_ZCA1D_Z015],
            dest.[D_SAP_ZCA1D_Z016], dest.[D_SAP_ZCA1D_Z017], dest.[D_SAP_ZCA1D_Z018], dest.[D_SAP_ZCA1D_Z019], dest.[D_SAP_ZCA1D_Z020],
            dest.[D_SAP_ZCA1D_Z021], dest.[D_SAP_ZCA1D_Z022], dest.[D_SAP_ZCA1D_Z023], dest.[D_SAP_ZCA1D_Z024], dest.[D_SAP_ZCA1D_Z025],
            dest.[D_SAP_ZCA1D_Z026], dest.[D_SAP_ZCA1D_Z027], dest.[D_SAP_ZCA1D_Z028], dest.[D_SAP_ZCA1D_Z029], dest.[D_SAP_ZCA1D_Z030],
            dest.[D_SAP_ZCA1D_Z031], dest.[D_SAP_ZCA1D_Z032], dest.[D_SAP_ZCA1D_Z033], dest.[D_SAP_ZCA1D_Z034],
            dest.[IsDeleted], dest.[Remark], dest.[Creator], dest.[CreateDate], dest.[Modifier], dest.[ModifyDate]
        EXCEPT
        SELECT
            src.[D_SAP_ZCA1D_Z001], src.[D_SAP_ZCA1D_Z002], src.[D_SAP_ZCA1D_Z003], src.[D_SAP_ZCA1D_Z004], src.[D_SAP_ZCA1D_Z005],
            src.[D_SAP_ZCA1D_Z006], src.[D_SAP_ZCA1D_Z007], src.[D_SAP_ZCA1D_Z008], src.[D_SAP_ZCA1D_Z009], src.[D_SAP_ZCA1D_Z010],
            src.[D_SAP_ZCA1D_Z011], src.[D_SAP_ZCA1D_Z012], src.[D_SAP_ZCA1D_Z013], src.[D_SAP_ZCA1D_Z014], src.[D_SAP_ZCA1D_Z015],
            src.[D_SAP_ZCA1D_Z016], src.[D_SAP_ZCA1D_Z017], src.[D_SAP_ZCA1D_Z018], src.[D_SAP_ZCA1D_Z019], src.[D_SAP_ZCA1D_Z020],
            src.[D_SAP_ZCA1D_Z021], src.[D_SAP_ZCA1D_Z022], src.[D_SAP_ZCA1D_Z023], src.[D_SAP_ZCA1D_Z024], src.[D_SAP_ZCA1D_Z025],
            src.[D_SAP_ZCA1D_Z026], src.[D_SAP_ZCA1D_Z027], src.[D_SAP_ZCA1D_Z028], src.[D_SAP_ZCA1D_Z029], src.[D_SAP_ZCA1D_Z030],
            src.[D_SAP_ZCA1D_Z031], src.[D_SAP_ZCA1D_Z032], src.[D_SAP_ZCA1D_Z033], src.[D_SAP_ZCA1D_Z034],
            src.[isDelete], src.[Remark], src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
    ) THEN
        UPDATE SET
            dest.[D_SAP_ZCA1D_Z001] = src.[D_SAP_ZCA1D_Z001],
            dest.[D_SAP_ZCA1D_Z002] = src.[D_SAP_ZCA1D_Z002],
            dest.[D_SAP_ZCA1D_Z003] = src.[D_SAP_ZCA1D_Z003],
            dest.[D_SAP_ZCA1D_Z004] = src.[D_SAP_ZCA1D_Z004],
            dest.[D_SAP_ZCA1D_Z005] = src.[D_SAP_ZCA1D_Z005],
            dest.[D_SAP_ZCA1D_Z006] = src.[D_SAP_ZCA1D_Z006],
            dest.[D_SAP_ZCA1D_Z007] = src.[D_SAP_ZCA1D_Z007],
            dest.[D_SAP_ZCA1D_Z008] = src.[D_SAP_ZCA1D_Z008],
            dest.[D_SAP_ZCA1D_Z009] = src.[D_SAP_ZCA1D_Z009],
            dest.[D_SAP_ZCA1D_Z010] = src.[D_SAP_ZCA1D_Z010],
            dest.[D_SAP_ZCA1D_Z011] = src.[D_SAP_ZCA1D_Z011],
            dest.[D_SAP_ZCA1D_Z012] = src.[D_SAP_ZCA1D_Z012],
            dest.[D_SAP_ZCA1D_Z013] = src.[D_SAP_ZCA1D_Z013],
            dest.[D_SAP_ZCA1D_Z014] = src.[D_SAP_ZCA1D_Z014],
            dest.[D_SAP_ZCA1D_Z015] = src.[D_SAP_ZCA1D_Z015],
            dest.[D_SAP_ZCA1D_Z016] = src.[D_SAP_ZCA1D_Z016],
            dest.[D_SAP_ZCA1D_Z017] = src.[D_SAP_ZCA1D_Z017],
            dest.[D_SAP_ZCA1D_Z018] = src.[D_SAP_ZCA1D_Z018],
            dest.[D_SAP_ZCA1D_Z019] = src.[D_SAP_ZCA1D_Z019],
            dest.[D_SAP_ZCA1D_Z020] = src.[D_SAP_ZCA1D_Z020],
            dest.[D_SAP_ZCA1D_Z021] = src.[D_SAP_ZCA1D_Z021],
            dest.[D_SAP_ZCA1D_Z022] = src.[D_SAP_ZCA1D_Z022],
            dest.[D_SAP_ZCA1D_Z023] = src.[D_SAP_ZCA1D_Z023],
            dest.[D_SAP_ZCA1D_Z024] = src.[D_SAP_ZCA1D_Z024],
            dest.[D_SAP_ZCA1D_Z025] = src.[D_SAP_ZCA1D_Z025],
            dest.[D_SAP_ZCA1D_Z026] = src.[D_SAP_ZCA1D_Z026],
            dest.[D_SAP_ZCA1D_Z027] = src.[D_SAP_ZCA1D_Z027],
            dest.[D_SAP_ZCA1D_Z028] = src.[D_SAP_ZCA1D_Z028],
            dest.[D_SAP_ZCA1D_Z029] = src.[D_SAP_ZCA1D_Z029],
            dest.[D_SAP_ZCA1D_Z030] = src.[D_SAP_ZCA1D_Z030],
            dest.[D_SAP_ZCA1D_Z031] = src.[D_SAP_ZCA1D_Z031],
            dest.[D_SAP_ZCA1D_Z032] = src.[D_SAP_ZCA1D_Z032],
            dest.[D_SAP_ZCA1D_Z033] = src.[D_SAP_ZCA1D_Z033],
            dest.[D_SAP_ZCA1D_Z034] = src.[D_SAP_ZCA1D_Z034],
            dest.[IsDeleted] = src.[isDelete],
            dest.[Remark] = src.[Remark],
            dest.[Creator] = src.[Creator],
            dest.[CreateDate] = src.[CreateTime],
            dest.[Modifier] = src.[Modifier],
            dest.[ModifyDate] = src.[ModifyTime]
    WHEN NOT MATCHED BY TARGET THEN
        INSERT
        (
            [GUID],
            [D_SAP_ZCA1D_Z001], [D_SAP_ZCA1D_Z002], [D_SAP_ZCA1D_Z003], [D_SAP_ZCA1D_Z004],
            [D_SAP_ZCA1D_Z005], [D_SAP_ZCA1D_Z006], [D_SAP_ZCA1D_Z007], [D_SAP_ZCA1D_Z008],
            [D_SAP_ZCA1D_Z009], [D_SAP_ZCA1D_Z010], [D_SAP_ZCA1D_Z011], [D_SAP_ZCA1D_Z012],
            [D_SAP_ZCA1D_Z013], [D_SAP_ZCA1D_Z014], [D_SAP_ZCA1D_Z015], [D_SAP_ZCA1D_Z016],
            [D_SAP_ZCA1D_Z017], [D_SAP_ZCA1D_Z018], [D_SAP_ZCA1D_Z019], [D_SAP_ZCA1D_Z020],
            [D_SAP_ZCA1D_Z021], [D_SAP_ZCA1D_Z022], [D_SAP_ZCA1D_Z023], [D_SAP_ZCA1D_Z024],
            [D_SAP_ZCA1D_Z025], [D_SAP_ZCA1D_Z026], [D_SAP_ZCA1D_Z027], [D_SAP_ZCA1D_Z028],
            [D_SAP_ZCA1D_Z029], [D_SAP_ZCA1D_Z030], [D_SAP_ZCA1D_Z031], [D_SAP_ZCA1D_Z032],
            [D_SAP_ZCA1D_Z033], [D_SAP_ZCA1D_Z034],
            [UDF01], [UDF02], [UDF03], [UDF04], [UDF05], [UDF06],
            [UDF51], [UDF52], [UDF53], [UDF54], [UDF55], [UDF56],
            [IsDeleted], [Remark], [Creator], [CreateDate], [Modifier], [ModifyDate]
        )
        VALUES
        (
            src.[GUID],
            src.[D_SAP_ZCA1D_Z001], src.[D_SAP_ZCA1D_Z002], src.[D_SAP_ZCA1D_Z003], src.[D_SAP_ZCA1D_Z004],
            src.[D_SAP_ZCA1D_Z005], src.[D_SAP_ZCA1D_Z006], src.[D_SAP_ZCA1D_Z007], src.[D_SAP_ZCA1D_Z008],
            src.[D_SAP_ZCA1D_Z009], src.[D_SAP_ZCA1D_Z010], src.[D_SAP_ZCA1D_Z011], src.[D_SAP_ZCA1D_Z012],
            src.[D_SAP_ZCA1D_Z013], src.[D_SAP_ZCA1D_Z014], src.[D_SAP_ZCA1D_Z015], src.[D_SAP_ZCA1D_Z016],
            src.[D_SAP_ZCA1D_Z017], src.[D_SAP_ZCA1D_Z018], src.[D_SAP_ZCA1D_Z019], src.[D_SAP_ZCA1D_Z020],
            src.[D_SAP_ZCA1D_Z021], src.[D_SAP_ZCA1D_Z022], src.[D_SAP_ZCA1D_Z023], src.[D_SAP_ZCA1D_Z024],
            src.[D_SAP_ZCA1D_Z025], src.[D_SAP_ZCA1D_Z026], src.[D_SAP_ZCA1D_Z027], src.[D_SAP_ZCA1D_Z028],
            src.[D_SAP_ZCA1D_Z029], src.[D_SAP_ZCA1D_Z030], src.[D_SAP_ZCA1D_Z031], src.[D_SAP_ZCA1D_Z032],
            src.[D_SAP_ZCA1D_Z033], src.[D_SAP_ZCA1D_Z034],
            N'', N'', N'', N'', N'', N'',
            0, 0, 0, 0, 0, 0,
            src.[isDelete], src.[Remark], src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
        )
    PRINT N'06.05 PP_SapMaterial MERGE：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';

    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO

-- 06.06 Sap_Data 设变子件按 16 列去重，保留最大 GUID
;WITH dup AS
(
    SELECT ROW_NUMBER() OVER
    (
        PARTITION BY
            [D_SAP_ZPABD_S001], [D_SAP_ZPABD_S002], [D_SAP_ZPABD_S003], [D_SAP_ZPABD_S004],
            [D_SAP_ZPABD_S005], [D_SAP_ZPABD_S006], [D_SAP_ZPABD_S007], [D_SAP_ZPABD_S008],
            [D_SAP_ZPABD_S009], [D_SAP_ZPABD_S010], [D_SAP_ZPABD_S011], [D_SAP_ZPABD_S012],
            [D_SAP_ZPABD_S013], [D_SAP_ZPABD_S014], [D_SAP_ZPABD_S015], [D_SAP_ZPABD_S016]
        ORDER BY [GUID] DESC
    ) AS rn
    FROM [Sap_Data].[dbo].[PP_SapEcnSub]
)
DELETE FROM dup
WHERE rn > 1;
PRINT N'06.06 PP_SapEcnSub 去重删除：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 06.07 按物料号同步 LeanSerial 成品机种仕向
BEGIN TRY
    BEGIN TRAN;

    MERGE [LeanSerial].[dbo].[DTASSET_INVMB] AS dest
    USING
    (
        SELECT
            dest0.[D_SAP_DEST_Z001] COLLATE Chinese_PRC_BIN AS [MB001],
            LEFT(mat.[D_SAP_ZCA1D_Z005], 40) COLLATE Chinese_PRC_BIN AS [MB002],
            LEFT(mat.[D_SAP_ZCA1D_Z020], 4) COLLATE Chinese_PRC_BIN AS [MB003],
            LEFT(mat.[D_SAP_ZCA1D_Z004], 4) COLLATE Chinese_PRC_BIN AS [MB004],
            LEFT(dest0.[D_SAP_DEST_Z003], 20) COLLATE Chinese_PRC_BIN AS [MB005],
            LEFT(dest0.[D_SAP_DEST_Z002], 20) COLLATE Chinese_PRC_BIN AS [MB006]
        FROM [Sap_Data].[dbo].[PP_SapModelDest] AS dest0
        LEFT JOIN [Sap_Data].[dbo].[PP_SapMaterial] AS mat
            ON dest0.[D_SAP_DEST_Z001] = mat.[D_SAP_ZCA1D_Z002]
        WHERE mat.[D_SAP_ZCA1D_Z004] = N'FERT'
    ) AS src
        ON dest.[MB001] = src.[MB001]
    WHEN MATCHED AND EXISTS
    (
        SELECT dest.[MB002], dest.[MB003], dest.[MB004], dest.[MB005], dest.[MB006]
        EXCEPT
        SELECT src.[MB002], src.[MB003], src.[MB004], src.[MB005], src.[MB006]
    ) THEN
        UPDATE SET
            dest.[MB002] = src.[MB002],
            dest.[MB003] = src.[MB003],
            dest.[MB004] = src.[MB004],
            dest.[MB005] = src.[MB005],
            dest.[MB006] = src.[MB006]
    WHEN NOT MATCHED BY TARGET THEN
        INSERT ([MB001], [MB002], [MB003], [MB004], [MB005], [MB006])
        VALUES (src.[MB001], src.[MB002], src.[MB003], src.[MB004], src.[MB005], src.[MB006])
    PRINT N'06.07 DTASSET_INVMB MERGE：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';

    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO

-- 06.08 LeanFine 订单按 8 列去重，保留最大 GUID
;WITH dup AS
(
    SELECT ROW_NUMBER() OVER
    (
        PARTITION BY
            [D_SAP_COOIS_C001], [D_SAP_COOIS_C002], [D_SAP_COOIS_C003], [D_SAP_COOIS_C004],
            [D_SAP_COOIS_C005], [D_SAP_COOIS_C006], [D_SAP_COOIS_C007], [D_SAP_COOIS_C008]
        ORDER BY [GUID] DESC
    ) AS rn
    FROM [LeanFine_Pord].[dbo].[PP_SapOrder]
)
DELETE FROM dup
WHERE rn > 1;
PRINT N'06.08 LeanFine PP_SapOrder 去重删除：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 06.09 设变空的完成数量补 0
UPDATE [Sap_Data].[dbo].[PP_SapEcn]
SET [D_SAP_ZPABD_Z024] = 0
WHERE ISNULL([D_SAP_ZPABD_Z024], N'') = N'';
PRINT N'06.09 PP_SapEcn.Z024 空值补 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO


-- >>> 07-leanfine-ec-location.sql

-- ========================================
-- 项目名称：节拍·Takt.DataSync
-- 文件名称：07-leanfine-ec-location.sql
-- 创建时间：2026-12-29
-- 创建人：Takt365(Cursor AI)
-- 脚本名称：LeanFine_Pord 回写设变采购和库位
-- 执行顺序：70
-- 功能说明：
--   设变子件库位为空时，按新物料或旧物料匹配物料主数据。
--   采购类型写成物料采购类型。
--   采购类型为 F 时库位取物料库位；否则写成 C005。
--   采购类型为 F 且物料库位为空的行不更新。
--   删除机种为 -- 的设变子件。
-- 涉及库表：
--   LeanFine_Pord.dbo.Pp_Ec_Sub / Pp_SapMaterial / PP_Ec_Sub
-- 日志说明：每步 PRINT 影响行数。单独一行的 GO 拆成一批。
-- ========================================

SET XACT_ABORT ON;
GO

-- 07.01 回写设变子件采购类型和库位
UPDATE s
SET s.[Ec_procurement] = LTRIM(RTRIM(m.[D_SAP_ZCA1D_Z010])),
    s.[Ec_location] = CASE
        WHEN LTRIM(RTRIM(m.[D_SAP_ZCA1D_Z010])) = N'F'
            THEN NULLIF(LTRIM(RTRIM(m.[D_SAP_ZCA1D_Z030])), N'')
        ELSE N'C005'
    END,
    s.[Modifier] = N'admin',
    s.[ModifyDate] = GETDATE()
FROM [LeanFine_Pord].[dbo].[Pp_Ec_Sub] AS s
CROSS APPLY
(
    SELECT TOP (1) m2.*
    FROM [LeanFine_Pord].[dbo].[Pp_SapMaterial] AS m2
    WHERE ISNULL(m2.[IsDeleted], 0) = 0
      AND LTRIM(RTRIM(m2.[D_SAP_ZCA1D_Z002])) =
          CASE
              WHEN s.[Ec_newitem] IS NULL
                OR LTRIM(RTRIM(s.[Ec_newitem])) = N''
                OR LTRIM(RTRIM(s.[Ec_newitem])) = N'0'
              THEN LTRIM(RTRIM(s.[Ec_olditem]))
              ELSE LTRIM(RTRIM(s.[Ec_newitem]))
          END
) AS m
WHERE (s.[Ec_location] IS NULL OR LTRIM(RTRIM(s.[Ec_location])) = N'')
  AND ISNULL(s.[IsDeleted], 0) = 0
  AND NOT
  (
      LTRIM(RTRIM(m.[D_SAP_ZCA1D_Z010])) = N'F'
      AND (m.[D_SAP_ZCA1D_Z030] IS NULL OR LTRIM(RTRIM(m.[D_SAP_ZCA1D_Z030])) = N'')
  );
PRINT N'07.01 Pp_Ec_Sub 回写采购和库位：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 07.02 删除机种为 -- 的设变子件
DELETE FROM [LeanFine_Pord].[dbo].[PP_Ec_Sub]
WHERE [Ec_model] = N'--';
PRINT N'07.02 PP_Ec_Sub 删除机种 --：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO


-- >>> 08-leanfine-strip-leading-zeros.sql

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


-- >>> 09-leanfine-rebuild-biz.sql

-- ========================================
-- 项目名称：节拍·Takt.DataSync
-- 文件名称：09-leanfine-rebuild-biz.sql
-- 创建时间：2026-12-29
-- 创建人：Takt365(Cursor AI)
-- 脚本名称：LeanFine_Pord 同步业务表
-- 执行顺序：90
-- 功能说明：
--   按原脚本顺序：生产订单、序列号区间、工时、物料、AQL、效率。
--   用 MERGE 代替整表删除再插入。已有行保留 GUID。
--   只更新业务字段已变化的行。源端消失的业务键保留不动。
--   生产订单匹配 订单号+物料号。工时只保留有仕向名称的行。制一课、SMT、自插使用原比例。
--   物料插入仍跳过 Z014 和 Z016。效率已有月份不重置比例。
-- 涉及库表：
--   LeanFine_Pord.dbo.PP_Order / PP_SapOrder / PP_SapOrderSerial
--   LeanFine_Pord.dbo.PP_Manhour / PP_SapManhour / PP_SapModelDest / PP_SapMaterial
--   LeanFine_Pord.dbo.MM_Material / QM_CheckAQL / PP_Efficiency / ADM_TheDate
--   Sap_Data.dbo.QM_AQL
-- 日志说明：每步 PRINT 影响行数。单独一行的 GO 拆成一批。
-- ========================================

SET XACT_ABORT ON;
GO

-- 09.00 目标生产订单按订单号+去前导0物料号去重，保留最大 GUID
;WITH dup AS
(
    SELECT ROW_NUMBER() OVER
    (
        PARTITION BY
            [Porderno],
            CASE
                WHEN NULLIF([Porderhbn], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', [Porderhbn]) = 0
                THEN CAST(CONVERT(bigint, [Porderhbn]) AS nvarchar(50))
                ELSE [Porderhbn]
            END
        ORDER BY [GUID] DESC
    ) AS rn
    FROM [LeanFine_Pord].[dbo].[PP_Order]
)
DELETE FROM dup
WHERE rn > 1;
PRINT N'09.00 PP_Order 去重删除：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 09.01 按订单号+物料号同步生产订单
BEGIN TRY
    BEGIN TRAN;

    MERGE [LeanFine_Pord].[dbo].[PP_Order] AS dest
    USING [LeanFine_Pord].[dbo].[PP_SapOrder] AS src
        ON dest.[Porderno] = src.[D_SAP_COOIS_C002]
       AND CASE
                WHEN NULLIF(dest.[Porderhbn], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', dest.[Porderhbn]) = 0
                THEN CAST(CONVERT(bigint, dest.[Porderhbn]) AS nvarchar(50))
                ELSE dest.[Porderhbn]
            END = CASE
                WHEN NULLIF(src.[D_SAP_COOIS_C003], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', src.[D_SAP_COOIS_C003]) = 0
                THEN CAST(CONVERT(bigint, src.[D_SAP_COOIS_C003]) AS nvarchar(50))
                ELSE src.[D_SAP_COOIS_C003]
            END
    WHEN MATCHED AND EXISTS
    (
        SELECT dest.[Porderplt], dest.[Pordertype], dest.[Porderhbn], dest.[Porderlot], dest.[Porderqty], dest.[Porderdate], dest.[Porderroute]
        EXCEPT
        SELECT src.[D_SAP_COOIS_C001], src.[D_SAP_COOIS_C009], src.[D_SAP_COOIS_C003], src.[D_SAP_COOIS_C004], src.[D_SAP_COOIS_C005], src.[D_SAP_COOIS_C007], src.[D_SAP_COOIS_C008]
    ) THEN
        UPDATE SET
            dest.[Porderplt] = src.[D_SAP_COOIS_C001],
            dest.[Pordertype] = src.[D_SAP_COOIS_C009],
            dest.[Porderhbn] = src.[D_SAP_COOIS_C003],
            dest.[Porderlot] = src.[D_SAP_COOIS_C004],
            dest.[Porderqty] = src.[D_SAP_COOIS_C005],
            dest.[Porderdate] = src.[D_SAP_COOIS_C007],
            dest.[Porderroute] = src.[D_SAP_COOIS_C008],
            dest.[Modifier] = N'SQL任务',
            dest.[ModifyDate] = GETDATE()
    WHEN NOT MATCHED BY TARGET THEN
        INSERT
        (
            [GUID], [Porderplt], [Pordertype], [Porderno], [Porderhbn], [Porderlot],
            [Porderqty], [Porderreal], [Porderdate], [Porderroute], [Porderserial],
            [UDF01], [UDF02], [UDF03], [UDF04], [UDF05], [UDF06],
            [UDF51], [UDF52], [UDF53], [UDF54], [UDF55], [UDF56],
            [isDeleted], [Remark], [Creator], [CreateDate], [Modifier], [ModifyDate]
        )
        VALUES
        (
            NEWID(), src.[D_SAP_COOIS_C001], src.[D_SAP_COOIS_C009], src.[D_SAP_COOIS_C002], src.[D_SAP_COOIS_C003], src.[D_SAP_COOIS_C004],
            src.[D_SAP_COOIS_C005], src.[D_SAP_COOIS_C006], src.[D_SAP_COOIS_C007], src.[D_SAP_COOIS_C008], N'',
            N'', N'', N'', N'', N'', N'',
            0, 0, 0, 0, 0, 0,
            src.[IsDeleted], src.[Remark], src.[Creator], src.[CreateDate], src.[Modifier], src.[ModifyDate]
        )
    PRINT N'09.01 PP_Order MERGE：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';

    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO

-- 09.02 回写订单序列号区间
UPDATE dest
SET dest.[Porderserial] = src.serial_range,
    dest.[Modifier] = N'SQL任务',
    dest.[ModifyDate] = GETDATE()
FROM [LeanFine_Pord].[dbo].[PP_Order] AS dest
INNER JOIN
(
    SELECT
        [D_SAP_SER05_C002] AS order_no,
        MIN([D_SAP_SER05_C004]) + N'~' + MAX([D_SAP_SER05_C004]) AS serial_range
    FROM [LeanFine_Pord].[dbo].[PP_SapOrderSerial]
    GROUP BY [D_SAP_SER05_C002]
) AS src
    ON dest.[Porderno] = src.order_no
WHERE ISNULL(dest.[Porderserial], N'') <> src.serial_range;
PRINT N'09.02 PP_Order 回写序列号区间：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 09.03 目标工时按工厂+去前导0物料+工序去重，保留最大 GUID
;WITH dup AS
(
    SELECT ROW_NUMBER() OVER
    (
        PARTITION BY
            [Proplnt],
            CASE
                WHEN NULLIF([Proitem], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', [Proitem]) = 0
                THEN CAST(CONVERT(bigint, [Proitem]) AS nvarchar(50))
                ELSE [Proitem]
            END,
            CASE
                WHEN CHARINDEX(N'||', [Prowcname]) > 0
                 AND LEFT([Prowcname], CHARINDEX(N'||', [Prowcname]) - 1) = [Proitem]
                THEN
                    CASE
                        WHEN NULLIF([Proitem], N'') IS NOT NULL
                         AND PATINDEX(N'%[^0-9]%', [Proitem]) = 0
                        THEN CAST(CONVERT(bigint, [Proitem]) AS nvarchar(50))
                        ELSE [Proitem]
                    END + SUBSTRING([Prowcname], CHARINDEX(N'||', [Prowcname]), 4000)
                ELSE [Prowcname]
            END
        ORDER BY [GUID] DESC
    ) AS rn
    FROM [LeanFine_Pord].[dbo].[PP_Manhour]
)
DELETE FROM dup
WHERE rn > 1;
PRINT N'09.03 PP_Manhour 去重删除：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 09.04 按工厂+物料+工序同步工时
BEGIN TRY
    BEGIN TRAN;

    ;WITH src AS
    (
        SELECT
            st.[D_SAP_ZPBLD_Z001] AS [Proplnt],
            st.[D_SAP_ZPBLD_Z002] AS [Proitem],
            st.[D_SAP_ZPBLD_Z002] + N'||' + st.[D_SAP_ZPBLD_Z003] AS [Prowcname],
            RTRIM(sm.[D_SAP_DEST_Z002]) AS [Promodel],
            RTRIM(sms.[D_SAP_ZCA1D_Z005]) AS [Protext],
            RTRIM(st.[D_SAP_ZPBLD_Z004]) AS [Prowctext],
            st.[D_SAP_ZPBLD_Z005] AS [Proshort],
            st.[D_SAP_ZPBLD_Z006] AS [Propset],
            CASE
                WHEN st.[D_SAP_ZPBLD_Z004] LIKE N'%制一课%' THEN 1
                WHEN st.[D_SAP_ZPBLD_Z004] LIKE N'%SMT%' THEN 0.0280
                WHEN st.[D_SAP_ZPBLD_Z004] LIKE N'%自插%' THEN 0.0450
                ELSE 1
            END AS [Prorate],
            st.[D_SAP_ZPBLD_Z007] AS [Prost],
            st.[D_SAP_ZPBLD_Z008] AS [Proset],
            RTRIM(sm.[D_SAP_DEST_Z003]) AS [Prodesc],
            st.[Remark],
            st.[Creator],
            st.[CreateDate],
            st.[Modifier],
            st.[ModifyDate],
            ROW_NUMBER() OVER
            (
                PARTITION BY st.[D_SAP_ZPBLD_Z001], st.[D_SAP_ZPBLD_Z002], st.[D_SAP_ZPBLD_Z002] + N'||' + st.[D_SAP_ZPBLD_Z003]
                ORDER BY st.[GUID] DESC
            ) AS rn
        FROM [LeanFine_Pord].[dbo].[PP_SapManhour] AS st
        LEFT JOIN [LeanFine_Pord].[dbo].[PP_SapModelDest] AS sm
            ON sm.[D_SAP_DEST_Z001] = st.[D_SAP_ZPBLD_Z002]
        LEFT JOIN [LeanFine_Pord].[dbo].[PP_SapMaterial] AS sms
            ON sm.[D_SAP_DEST_Z001] = sms.[D_SAP_ZCA1D_Z002]
        WHERE ISNULL(sm.[D_SAP_DEST_Z002], N'') <> N''
    )
    MERGE [LeanFine_Pord].[dbo].[PP_Manhour] AS dest
    USING (SELECT * FROM src WHERE rn = 1) AS src
        ON dest.[Proplnt] = src.[Proplnt]
       AND CASE
                WHEN NULLIF(dest.[Proitem], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', dest.[Proitem]) = 0
                THEN CAST(CONVERT(bigint, dest.[Proitem]) AS nvarchar(50))
                ELSE dest.[Proitem]
            END = src.[Proitem]
       AND CASE
                WHEN CHARINDEX(N'||', dest.[Prowcname]) > 0
                 AND LEFT(dest.[Prowcname], CHARINDEX(N'||', dest.[Prowcname]) - 1) = dest.[Proitem]
                THEN
                    CASE
                        WHEN NULLIF(dest.[Proitem], N'') IS NOT NULL
                         AND PATINDEX(N'%[^0-9]%', dest.[Proitem]) = 0
                        THEN CAST(CONVERT(bigint, dest.[Proitem]) AS nvarchar(50))
                        ELSE dest.[Proitem]
                    END + SUBSTRING(dest.[Prowcname], CHARINDEX(N'||', dest.[Prowcname]), 4000)
                ELSE dest.[Prowcname]
            END = src.[Prowcname]
    WHEN MATCHED AND EXISTS
    (
        SELECT dest.[Proitem], dest.[Prowcname], dest.[Promodel], dest.[Protext], dest.[Prowctext], dest.[Proshort], dest.[Propset], dest.[Prorate], dest.[Prost], dest.[Proset], dest.[Prodesc]
        EXCEPT
        SELECT src.[Proitem], src.[Prowcname], src.[Promodel], src.[Protext], src.[Prowctext], src.[Proshort], src.[Propset], src.[Prorate], src.[Prost], src.[Proset], src.[Prodesc]
    ) THEN
        UPDATE SET
            dest.[Proitem] = src.[Proitem],
            dest.[Prowcname] = src.[Prowcname],
            dest.[Promodel] = src.[Promodel],
            dest.[Protext] = src.[Protext],
            dest.[Prowctext] = src.[Prowctext],
            dest.[Proshort] = src.[Proshort],
            dest.[Propset] = src.[Propset],
            dest.[Prorate] = src.[Prorate],
            dest.[Prost] = src.[Prost],
            dest.[Proset] = src.[Proset],
            dest.[Prodesc] = src.[Prodesc],
            dest.[Modifier] = N'SQL任务',
            dest.[ModifyDate] = GETDATE()
    WHEN NOT MATCHED BY TARGET THEN
        INSERT
        (
            [GUID], [Prodate], [Proplnt], [Proitem], [Prowcname], [Promodel], [Protext], [Prowctext],
            [Proshort], [Propset], [Prorate], [Prost], [Proset], [Prodesc],
            [UDF01], [UDF02], [UDF03], [UDF04], [UDF05], [UDF06],
            [UDF51], [UDF52], [UDF53], [UDF54], [UDF55], [UDF56],
            [isDeleted], [Remark], [Creator], [CreateDate], [Modifier], [ModifyDate]
        )
        VALUES
        (
            NEWID(), CONVERT(varchar(8), GETDATE(), 112), src.[Proplnt], src.[Proitem], src.[Prowcname], src.[Promodel], src.[Protext], src.[Prowctext],
            src.[Proshort], src.[Propset], src.[Prorate], src.[Prost], src.[Proset], src.[Prodesc],
            N'', N'', N'', N'', N'', N'',
            0, 0, 0, 0, 0, 0,
            0, src.[Remark], src.[Creator], src.[CreateDate], src.[Modifier], src.[ModifyDate]
        )
    PRINT N'09.04 PP_Manhour MERGE：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';

    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO

-- 09.05 目标物料按去前导0物料号去重，保留最大 GUID
;WITH dup AS
(
    SELECT ROW_NUMBER() OVER
    (
        PARTITION BY
            CASE
                WHEN NULLIF([MatItem], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', [MatItem]) = 0
                THEN CAST(CONVERT(bigint, [MatItem]) AS nvarchar(50))
                ELSE [MatItem]
            END
        ORDER BY [GUID] DESC
    ) AS rn
    FROM [LeanFine_Pord].[dbo].[MM_Material]
)
DELETE FROM dup
WHERE rn > 1;
PRINT N'09.05 MM_Material 去重删除：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 09.06 按物料号同步 MM_Material。原脚本跳过 Z014 和 Z016。
BEGIN TRY
    BEGIN TRAN;

    MERGE [LeanFine_Pord].[dbo].[MM_Material] AS dest
    USING [LeanFine_Pord].[dbo].[PP_SapMaterial] AS src
        ON CASE
                WHEN NULLIF(dest.[MatItem], N'') IS NOT NULL
                 AND PATINDEX(N'%[^0-9]%', dest.[MatItem]) = 0
                THEN CAST(CONVERT(bigint, dest.[MatItem]) AS nvarchar(50))
                ELSE dest.[MatItem]
            END = src.[D_SAP_ZCA1D_Z002]
    WHEN MATCHED AND EXISTS
    (
        SELECT
            dest.[MatItem], dest.[Plnt], dest.[Industry], dest.[MatType], dest.[MatDescription], dest.[BaseUnit], dest.[ProHierarchy], dest.[MatGroup],
            dest.[PurGroup], dest.[PurType], dest.[SpecPurType], dest.[BulkMat], dest.[Moq], dest.[RoundingVal], dest.[LeadTime],
            dest.[ProDays], dest.[isCheck], REPLACE(dest.[ProfitCenter], N' ', N''), dest.[DiffCode], dest.[isLot], dest.[MPN], dest.[Mfrs],
            dest.[EvaluationType], dest.[MovingAvg], dest.[Currency], dest.[PriceControl], dest.[PriceUnit], dest.[SLoc], dest.[ESLoc],
            dest.[LocPosition], dest.[Inventory], dest.[LocEol]
        EXCEPT
        SELECT
            src.[D_SAP_ZCA1D_Z002], src.[D_SAP_ZCA1D_Z001], src.[D_SAP_ZCA1D_Z003], src.[D_SAP_ZCA1D_Z004], src.[D_SAP_ZCA1D_Z005], src.[D_SAP_ZCA1D_Z006], src.[D_SAP_ZCA1D_Z007], src.[D_SAP_ZCA1D_Z008],
            src.[D_SAP_ZCA1D_Z009], src.[D_SAP_ZCA1D_Z010], src.[D_SAP_ZCA1D_Z011], src.[D_SAP_ZCA1D_Z012], src.[D_SAP_ZCA1D_Z013], src.[D_SAP_ZCA1D_Z015], src.[D_SAP_ZCA1D_Z017],
            src.[D_SAP_ZCA1D_Z018], src.[D_SAP_ZCA1D_Z019], REPLACE(src.[D_SAP_ZCA1D_Z020], N' ', N''), src.[D_SAP_ZCA1D_Z021], src.[D_SAP_ZCA1D_Z022], src.[D_SAP_ZCA1D_Z023], src.[D_SAP_ZCA1D_Z024],
            src.[D_SAP_ZCA1D_Z025], src.[D_SAP_ZCA1D_Z026], src.[D_SAP_ZCA1D_Z027], src.[D_SAP_ZCA1D_Z028], src.[D_SAP_ZCA1D_Z029], src.[D_SAP_ZCA1D_Z030], src.[D_SAP_ZCA1D_Z031],
            src.[D_SAP_ZCA1D_Z032], src.[D_SAP_ZCA1D_Z033], src.[D_SAP_ZCA1D_Z034]
    ) THEN
        UPDATE SET
            dest.[isDate] = CONVERT(varchar(8), GETDATE(), 112),
            dest.[MatItem] = src.[D_SAP_ZCA1D_Z002],
            dest.[Plnt] = src.[D_SAP_ZCA1D_Z001],
            dest.[Industry] = src.[D_SAP_ZCA1D_Z003],
            dest.[MatType] = src.[D_SAP_ZCA1D_Z004],
            dest.[MatDescription] = src.[D_SAP_ZCA1D_Z005],
            dest.[BaseUnit] = src.[D_SAP_ZCA1D_Z006],
            dest.[ProHierarchy] = src.[D_SAP_ZCA1D_Z007],
            dest.[MatGroup] = src.[D_SAP_ZCA1D_Z008],
            dest.[PurGroup] = src.[D_SAP_ZCA1D_Z009],
            dest.[PurType] = src.[D_SAP_ZCA1D_Z010],
            dest.[SpecPurType] = src.[D_SAP_ZCA1D_Z011],
            dest.[BulkMat] = src.[D_SAP_ZCA1D_Z012],
            dest.[Moq] = src.[D_SAP_ZCA1D_Z013],
            dest.[RoundingVal] = src.[D_SAP_ZCA1D_Z015],
            dest.[LeadTime] = src.[D_SAP_ZCA1D_Z017],
            dest.[ProDays] = src.[D_SAP_ZCA1D_Z018],
            dest.[isCheck] = src.[D_SAP_ZCA1D_Z019],
            dest.[ProfitCenter] = REPLACE(src.[D_SAP_ZCA1D_Z020], N' ', N''),
            dest.[DiffCode] = src.[D_SAP_ZCA1D_Z021],
            dest.[isLot] = src.[D_SAP_ZCA1D_Z022],
            dest.[MPN] = src.[D_SAP_ZCA1D_Z023],
            dest.[Mfrs] = src.[D_SAP_ZCA1D_Z024],
            dest.[EvaluationType] = src.[D_SAP_ZCA1D_Z025],
            dest.[MovingAvg] = src.[D_SAP_ZCA1D_Z026],
            dest.[Currency] = src.[D_SAP_ZCA1D_Z027],
            dest.[PriceControl] = src.[D_SAP_ZCA1D_Z028],
            dest.[PriceUnit] = src.[D_SAP_ZCA1D_Z029],
            dest.[SLoc] = src.[D_SAP_ZCA1D_Z030],
            dest.[ESLoc] = src.[D_SAP_ZCA1D_Z031],
            dest.[LocPosition] = src.[D_SAP_ZCA1D_Z032],
            dest.[Inventory] = src.[D_SAP_ZCA1D_Z033],
            dest.[LocEol] = src.[D_SAP_ZCA1D_Z034],
            dest.[Modifier] = N'SQL任务',
            dest.[ModifyDate] = GETDATE()
    WHEN NOT MATCHED BY TARGET THEN
        INSERT
        (
            [GUID], [isDate], [Plnt], [MatItem], [Industry], [MatType], [MatDescription], [BaseUnit], [ProHierarchy], [MatGroup],
            [PurGroup], [PurType], [SpecPurType], [BulkMat], [Moq], [RoundingVal], [LeadTime], [ProDays], [isCheck], [ProfitCenter],
            [DiffCode], [isLot], [MPN], [Mfrs], [EvaluationType], [MovingAvg], [Currency], [PriceControl], [PriceUnit], [SLoc],
            [ESLoc], [LocPosition], [Inventory], [LocEol],
            [UDF01], [UDF02], [UDF03], [UDF04], [UDF05], [UDF06],
            [UDF51], [UDF52], [UDF53], [UDF54], [UDF55], [UDF56],
            [isDeleted], [Remark], [Creator], [CreateDate], [Modifier], [ModifyDate]
        )
        VALUES
        (
            NEWID(), CONVERT(varchar(8), GETDATE(), 112),
            src.[D_SAP_ZCA1D_Z001], src.[D_SAP_ZCA1D_Z002], src.[D_SAP_ZCA1D_Z003], src.[D_SAP_ZCA1D_Z004], src.[D_SAP_ZCA1D_Z005],
            src.[D_SAP_ZCA1D_Z006], src.[D_SAP_ZCA1D_Z007], src.[D_SAP_ZCA1D_Z008], src.[D_SAP_ZCA1D_Z009], src.[D_SAP_ZCA1D_Z010],
            src.[D_SAP_ZCA1D_Z011], src.[D_SAP_ZCA1D_Z012], src.[D_SAP_ZCA1D_Z013], src.[D_SAP_ZCA1D_Z015], src.[D_SAP_ZCA1D_Z017],
            src.[D_SAP_ZCA1D_Z018], src.[D_SAP_ZCA1D_Z019], REPLACE(src.[D_SAP_ZCA1D_Z020], N' ', N''), src.[D_SAP_ZCA1D_Z021], src.[D_SAP_ZCA1D_Z022],
            src.[D_SAP_ZCA1D_Z023], src.[D_SAP_ZCA1D_Z024], src.[D_SAP_ZCA1D_Z025], src.[D_SAP_ZCA1D_Z026], src.[D_SAP_ZCA1D_Z027],
            src.[D_SAP_ZCA1D_Z028], src.[D_SAP_ZCA1D_Z029], src.[D_SAP_ZCA1D_Z030], src.[D_SAP_ZCA1D_Z031], src.[D_SAP_ZCA1D_Z032],
            src.[D_SAP_ZCA1D_Z033], src.[D_SAP_ZCA1D_Z034],
            N'', N'', N'', N'', N'', N'',
            0, 0, 0, 0, 0, 0,
            src.[IsDeleted], src.[Remark], src.[Creator], src.[CreateDate], src.[Modifier], src.[ModifyDate]
        )
    PRINT N'09.06 MM_Material MERGE：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';

    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO

-- 09.07 按等级+数量区间同步 AQL
BEGIN TRY
    BEGIN TRAN;

    MERGE [LeanFine_Pord].[dbo].[QM_CheckAQL] AS dest
    USING [Sap_Data].[dbo].[QM_AQL] AS src
        ON dest.[cLevel] = src.[Level]
       AND dest.[minQty] = src.[minQty]
       AND dest.[maxQty] = src.[maxQty]
    WHEN MATCHED AND dest.[samQty] <> src.[samQty] THEN
        UPDATE SET
            dest.[samQty] = src.[samQty],
            dest.[Modifier] = N'SQL任务',
            dest.[ModifyDate] = GETDATE()
    WHEN NOT MATCHED BY TARGET THEN
        INSERT
        (
            [GUID], [cLevel], [minQty], [maxQty], [samQty],
            [UDF01], [UDF02], [UDF03], [UDF04], [UDF05], [UDF06],
            [UDF51], [UDF52], [UDF53], [UDF54], [UDF55], [UDF56],
            [isDeleted], [Remark], [Creator], [CreateDate], [Modifier], [ModifyDate]
        )
        VALUES
        (
            NEWID(), src.[Level], src.[minQty], src.[maxQty], src.[samQty],
            N'', N'', N'', N'', N'', N'',
            0, 0, 0, 0, 0, 0,
            src.[isDelete], LEFT(src.[Remark], 400), src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
        )
    PRINT N'09.07 QM_CheckAQL MERGE：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';

    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO

-- 09.08 按年月同步效率。已有月份保留原比例，只补新月份。
BEGIN TRY
    BEGIN TRAN;

    MERGE [LeanFine_Pord].[dbo].[PP_Efficiency] AS dest
    USING
    (
        SELECT CAST([TheYear] AS varchar(10)) + RIGHT(N'0000000' + CONVERT(varchar(50), CAST([TheMonth] AS varchar(10))), 2) AS [Proratedate]
        FROM [LeanFine_Pord].[dbo].[ADM_TheDate]
        GROUP BY CAST([TheYear] AS varchar(10)) + RIGHT(N'0000000' + CONVERT(varchar(50), CAST([TheMonth] AS varchar(10))), 2)
    ) AS src
        ON dest.[Proratedate] = src.[Proratedate]
    WHEN NOT MATCHED BY TARGET THEN
        INSERT
        (
            [GUID], [Proratedate], [Prorate],
            [UDF01], [UDF02], [UDF03], [UDF04], [UDF05], [UDF06],
            [UDF51], [UDF52], [UDF53], [UDF54], [UDF55], [UDF56],
            [isDeleted], [Remark], [Creator], [CreateDate]
        )
        VALUES
        (
            NEWID(), src.[Proratedate], 85,
            N'', N'', N'', N'', N'', N'',
            0, 0, 0, 0, 0, 0,
            0, N'', N'admin', CONVERT(varchar(19), GETDATE(), 120)
        )
    PRINT N'09.08 PP_Efficiency MERGE：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';

    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO


-- >>> 10-leanfine-ec-sop-material.sql

-- ========================================
-- 项目名称：节拍·Takt.DataSync
-- 文件名称：10-leanfine-ec-sop-material.sql
-- 创建时间：2026-12-29
-- 创建人：Takt365(Cursor AI)
-- 脚本名称：LeanFine_Pord 设变 SOP、物料清理和去重
-- 执行顺序：100
-- 功能说明：
--   1. 设变 SOP 按 5 列去重并保留最大 GUID，再按设变号回写发行日期和负责人。
--   2. 采购类型为 E 的物料清空利润中心相关字段。
--   3. 物料利润中心去掉空格。
--   4. 设变子件、生产订单去重。
-- 涉及库表：
--   LeanFine_Pord.dbo.PP_Ec_Sop / PP_Ec
--   LeanFine_Pord.dbo.PP_SapMaterial / MM_Material
--   LeanFine_Pord.dbo.PP_Ec_Sub / PP_Order
-- 日志说明：每步 PRINT 影响行数。单独一行的 GO 拆成一批。
-- ========================================

SET XACT_ABORT ON;
GO

-- 10.01 设变 SOP 去重
;WITH dup AS
(
    SELECT ROW_NUMBER() OVER
    (
        PARTITION BY [Ec_issuedate], [Ec_no], [Ec_entrydate], [Ec_leader], [Ec_model]
        ORDER BY [GUID] DESC
    ) AS rn
    FROM [LeanFine_Pord].[dbo].[PP_Ec_Sop]
)
DELETE FROM dup
WHERE rn > 1;
PRINT N'10.01 PP_Ec_Sop 去重删除：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 10.02 按设变号回写 SOP 发行日期和负责人
UPDATE sop
SET sop.[Ec_issuedate] = ec.[Ec_issuedate],
    sop.[Ec_leader] = ec.[Ec_leader],
    sop.[Modifier] = N'SQL任务',
    sop.[ModifyDate] = GETDATE()
FROM [LeanFine_Pord].[dbo].[PP_Ec_Sop] AS sop
INNER JOIN [LeanFine_Pord].[dbo].[PP_Ec] AS ec
    ON sop.[Ec_no] = ec.[Ec_no]
WHERE EXISTS
(
    SELECT sop.[Ec_issuedate], sop.[Ec_leader]
    EXCEPT
    SELECT ec.[Ec_issuedate], ec.[Ec_leader]
);
PRINT N'10.02 PP_Ec_Sop 回写发行日期和负责人：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 10.03 采购类型 E 的物料清空 Z019
UPDATE [LeanFine_Pord].[dbo].[PP_SapMaterial]
SET [D_SAP_ZCA1D_Z019] = N'',
    [Modifier] = N'SQL任务',
    [ModifyDate] = GETDATE()
WHERE [D_SAP_ZCA1D_Z010] = N'E'
  AND ISNULL([D_SAP_ZCA1D_Z019], N'') <> N'';
PRINT N'10.03 PP_SapMaterial 采购类型 E 清空 Z019：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 10.04 物料利润中心去掉空格
UPDATE [LeanFine_Pord].[dbo].[MM_Material]
SET [ProfitCenter] = REPLACE([ProfitCenter], N' ', N''),
    [Modifier] = N'SQL任务',
    [ModifyDate] = GETDATE()
WHERE [ProfitCenter] LIKE N'% %';
PRINT N'10.04 MM_Material 利润中心去空格：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 10.05 设变子件按业务列去重
;WITH dup AS
(
    SELECT ROW_NUMBER() OVER
    (
        PARTITION BY
            [Ec_no], [Ec_model], [Ec_bomitem], [Ec_bomsubitem],
            [Ec_olditem], [Ec_oldtext], [Ec_oldqty], [Ec_oldset],
            [Ec_newitem], [Ec_newtext], [Ec_newqty], [Ec_newset]
        ORDER BY [GUID] DESC
    ) AS rn
    FROM [LeanFine_Pord].[dbo].[PP_Ec_Sub]
)
DELETE FROM dup
WHERE rn > 1;
PRINT N'10.05 PP_Ec_Sub 去重删除：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 10.06 生产订单按订单号去重
;WITH dup AS
(
    SELECT ROW_NUMBER() OVER (PARTITION BY [Porderno] ORDER BY [GUID] DESC) AS rn
    FROM [LeanFine_Pord].[dbo].[PP_Order]
)
DELETE FROM dup
WHERE rn > 1;
PRINT N'10.06 PP_Order 按订单号去重：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO


-- >>> 11-leanfine-production-qty.sql

-- ========================================
-- 项目名称：节拍·Takt.DataSync
-- 文件名称：11-leanfine-production-qty.sql
-- 创建时间：2026-12-29
-- 创建人：Takt365(Cursor AI)
-- 脚本名称：LeanFine_Pord 回写生产数量和批次
-- 执行顺序：110
-- 功能说明：
--   1. 按制造 1 课产出汇总回写订单已生产数量。
--   2. MERGE 再次回写；没有产出的订单已生产数量写成 0。
--   3. 把订单批次和订单数量回写到产出、EPP、改修、不良表。
--   4. SMT 产出回写原脚本已注释，这里同样保留注释，不执行。
-- 涉及库表：
--   LeanFine_Pord.dbo.Pp_Order / Pp_P1d_OutputSub / Pp_P1d_Output
--   LeanFine_Pord.dbo.Pp_P1d_Epp_Date_Output / Pp_P1d_Epp_Date_OutputSub
--   LeanFine_Pord.dbo.Pp_P1d_Epp_Output / Pp_P1d_Epp_OutputSub
--   LeanFine_Pord.dbo.Pp_P1d_Modify_Output / Pp_P1d_Modify_OutputSub
--   LeanFine_Pord.dbo.Pp_Defect_P1d_Lot / Pp_Defect_P1d_Order
-- 日志说明：每步 PRINT 影响行数。单独一行的 GO 拆成一批。
-- ========================================

SET XACT_ABORT ON;
GO

-- 11.01 按制造 1 课产出回写订单已生产数量
UPDATE dest
SET dest.[Porderreal] = src.[Prorealqty],
    dest.[Remark] = N'本次更新：' + CONVERT(varchar(50), src.[Prorealqty]),
    dest.[Modifier] = N'SQL任务',
    dest.[ModifyDate] = GETDATE()
FROM [LeanFine_Pord].[dbo].[Pp_Order] AS dest
INNER JOIN
(
    SELECT [Proorder], SUM([Prorealqty]) AS [Prorealqty]
    FROM [LeanFine_Pord].[dbo].[Pp_P1d_OutputSub]
    GROUP BY [Proorder]
) AS src
    ON dest.[Porderno] = src.[Proorder]
WHERE ISNULL(dest.[Porderreal], 0) <> src.[Prorealqty];
PRINT N'11.01 Pp_Order 回写已生产数量：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 11.02 SMT 已生产数量。原脚本注释掉，这里保持不执行。
--UPDATE [LeanFine_Pord].[dbo].[Pp_Order]
--SET [Porderreal] = [Prorealqty]
--FROM
--(
--    SELECT [Proorder], SUM([Prorealqty]) AS [Prorealqty]
--    FROM [LeanFine_Pord].[dbo].[Pp_P2d_OutputSub]
--    WHERE [Proorder] NOT IN (SELECT [Proorder] FROM [LeanFine_Pord].[dbo].[Pp_P1d_OutputSub])
--    GROUP BY [Proorder]
--) AS SourceQuery
--WHERE [Proorder] = [Porderno];
GO

-- 11.03 MERGE 回写已生产数量。没有产出的订单写成 0。
MERGE INTO [LeanFine_Pord].[dbo].[Pp_Order] AS dest
USING
(
    SELECT [Proorder], SUM([Prorealqty]) AS [Prorealqty]
    FROM [LeanFine_Pord].[dbo].[Pp_P1d_OutputSub]
    GROUP BY [Proorder]
) AS src
    ON dest.[Porderno] = src.[Proorder]
WHEN MATCHED AND ISNULL(dest.[Porderreal], 0) <> src.[Prorealqty] THEN
    UPDATE SET dest.[Porderreal] = src.[Prorealqty]
WHEN NOT MATCHED BY SOURCE AND ISNULL(dest.[Porderreal], 0) <> 0 THEN
    UPDATE SET dest.[Porderreal] = 0;
PRINT N'11.03 Pp_Order MERGE 已生产数量：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 11.04 回写 Pp_P1d_Output 批次和订单数量
UPDATE dest
SET dest.[Prolot] = src.[Porderlot],
    dest.[Proorderqty] = src.[Porderqty]
FROM [LeanFine_Pord].[dbo].[Pp_P1d_Output] AS dest
INNER JOIN [LeanFine_Pord].[dbo].[Pp_Order] AS src
    ON dest.[Proorder] = src.[Porderno]
WHERE EXISTS
(
    SELECT dest.[Prolot], dest.[Proorderqty]
    EXCEPT
    SELECT src.[Porderlot], src.[Porderqty]
);
PRINT N'11.04 Pp_P1d_Output 回写批次和数量：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 11.05 回写 Pp_P1d_OutputSub 批次和订单数量
UPDATE dest
SET dest.[Prolot] = src.[Porderlot],
    dest.[Proorderqty] = src.[Porderqty]
FROM [LeanFine_Pord].[dbo].[Pp_P1d_OutputSub] AS dest
INNER JOIN [LeanFine_Pord].[dbo].[Pp_Order] AS src
    ON dest.[Proorder] = src.[Porderno]
WHERE EXISTS
(
    SELECT dest.[Prolot], dest.[Proorderqty]
    EXCEPT
    SELECT src.[Porderlot], src.[Porderqty]
);
PRINT N'11.05 Pp_P1d_OutputSub 回写批次和数量：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 11.06 回写 Pp_P1d_Epp_Date_Output 批次和订单数量
UPDATE dest
SET dest.[Prolot] = src.[Porderlot],
    dest.[Proorderqty] = src.[Porderqty]
FROM [LeanFine_Pord].[dbo].[Pp_P1d_Epp_Date_Output] AS dest
INNER JOIN [LeanFine_Pord].[dbo].[Pp_Order] AS src
    ON dest.[Proorder] = src.[Porderno]
WHERE EXISTS
(
    SELECT dest.[Prolot], dest.[Proorderqty]
    EXCEPT
    SELECT src.[Porderlot], src.[Porderqty]
);
PRINT N'11.06 Pp_P1d_Epp_Date_Output 回写批次和数量：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 11.07 回写 Pp_P1d_Epp_Date_OutputSub 批次和订单数量
UPDATE dest
SET dest.[Prolot] = src.[Porderlot],
    dest.[Proorderqty] = src.[Porderqty]
FROM [LeanFine_Pord].[dbo].[Pp_P1d_Epp_Date_OutputSub] AS dest
INNER JOIN [LeanFine_Pord].[dbo].[Pp_Order] AS src
    ON dest.[Proorder] = src.[Porderno]
WHERE EXISTS
(
    SELECT dest.[Prolot], dest.[Proorderqty]
    EXCEPT
    SELECT src.[Porderlot], src.[Porderqty]
);
PRINT N'11.07 Pp_P1d_Epp_Date_OutputSub 回写批次和数量：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 11.08 回写 Pp_P1d_Epp_Output 批次和订单数量
UPDATE dest
SET dest.[Prolot] = src.[Porderlot],
    dest.[Proorderqty] = src.[Porderqty]
FROM [LeanFine_Pord].[dbo].[Pp_P1d_Epp_Output] AS dest
INNER JOIN [LeanFine_Pord].[dbo].[Pp_Order] AS src
    ON dest.[Proorder] = src.[Porderno]
WHERE EXISTS
(
    SELECT dest.[Prolot], dest.[Proorderqty]
    EXCEPT
    SELECT src.[Porderlot], src.[Porderqty]
);
PRINT N'11.08 Pp_P1d_Epp_Output 回写批次和数量：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 11.09 回写 Pp_P1d_Epp_OutputSub 批次和订单数量
UPDATE dest
SET dest.[Prolot] = src.[Porderlot],
    dest.[Proorderqty] = src.[Porderqty]
FROM [LeanFine_Pord].[dbo].[Pp_P1d_Epp_OutputSub] AS dest
INNER JOIN [LeanFine_Pord].[dbo].[Pp_Order] AS src
    ON dest.[Proorder] = src.[Porderno]
WHERE EXISTS
(
    SELECT dest.[Prolot], dest.[Proorderqty]
    EXCEPT
    SELECT src.[Porderlot], src.[Porderqty]
);
PRINT N'11.09 Pp_P1d_Epp_OutputSub 回写批次和数量：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 11.10 回写 Pp_P1d_Modify_Output 批次和订单数量
UPDATE dest
SET dest.[Prolot] = src.[Porderlot],
    dest.[Proorderqty] = src.[Porderqty]
FROM [LeanFine_Pord].[dbo].[Pp_P1d_Modify_Output] AS dest
INNER JOIN [LeanFine_Pord].[dbo].[Pp_Order] AS src
    ON dest.[Proorder] = src.[Porderno]
WHERE EXISTS
(
    SELECT dest.[Prolot], dest.[Proorderqty]
    EXCEPT
    SELECT src.[Porderlot], src.[Porderqty]
);
PRINT N'11.10 Pp_P1d_Modify_Output 回写批次和数量：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 11.11 回写 Pp_P1d_Modify_OutputSub 批次和订单数量
UPDATE dest
SET dest.[Prolot] = src.[Porderlot],
    dest.[Proorderqty] = src.[Porderqty]
FROM [LeanFine_Pord].[dbo].[Pp_P1d_Modify_OutputSub] AS dest
INNER JOIN [LeanFine_Pord].[dbo].[Pp_Order] AS src
    ON dest.[Proorder] = src.[Porderno]
WHERE EXISTS
(
    SELECT dest.[Prolot], dest.[Proorderqty]
    EXCEPT
    SELECT src.[Porderlot], src.[Porderqty]
);
PRINT N'11.11 Pp_P1d_Modify_OutputSub 回写批次和数量：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 11.12 回写 Pp_Defect_P1d_Lot 批次和订单数量
UPDATE dest
SET dest.[Prolot] = src.[Porderlot],
    dest.[Proorderqty] = src.[Porderqty]
FROM [LeanFine_Pord].[dbo].[Pp_Defect_P1d_Lot] AS dest
INNER JOIN [LeanFine_Pord].[dbo].[Pp_Order] AS src
    ON dest.[Proorder] = src.[Porderno]
WHERE EXISTS
(
    SELECT dest.[Prolot], dest.[Proorderqty]
    EXCEPT
    SELECT src.[Porderlot], src.[Porderqty]
);
PRINT N'11.12 Pp_Defect_P1d_Lot 回写批次和数量：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 11.13 回写 Pp_Defect_P1d_Order 批次和订单数量
UPDATE dest
SET dest.[Prolot] = src.[Porderlot],
    dest.[Proorderqty] = src.[Porderqty]
FROM [LeanFine_Pord].[dbo].[Pp_Defect_P1d_Order] AS dest
INNER JOIN [LeanFine_Pord].[dbo].[Pp_Order] AS src
    ON dest.[Proorder] = src.[Porderno]
WHERE EXISTS
(
    SELECT dest.[Prolot], dest.[Proorderqty]
    EXCEPT
    SELECT src.[Porderlot], src.[Porderqty]
);
PRINT N'11.13 Pp_Defect_P1d_Order 回写批次和数量：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO


-- >>> 12-leanfine-ec-manage.sql

-- ========================================
-- 项目名称：节拍·Takt.DataSync
-- 文件名称：12-leanfine-ec-manage.sql
-- 创建时间：2026-12-29
-- 创建人：Takt365(Cursor AI)
-- 脚本名称：LeanFine_Pord 设变管理标志和制一回写
-- 执行顺序：120
-- 功能说明：
--   按设变区分、采购类型、库位回写制造 1 课、部管课、PCBA 管理标志。
--   已结束或已标记的行不再改。
--   非整机物料的设变子件，补齐制一日期、线和批次说明。
-- 涉及库表：
--   LeanFine_Pord.dbo.Pp_Ec_Sub / Pp_Ec / Mm_Material
-- 日志说明：每步 PRINT 影响行数。单独一行的 GO 拆成一批。
-- ========================================

SET XACT_ABORT ON;
GO

-- 12.01 设变区分 1：制造 1 课管理
UPDATE sub
SET sub.[IsAssyManage] = 1
FROM [LeanFine_Pord].[dbo].[Pp_Ec_Sub] AS sub
INNER JOIN [LeanFine_Pord].[dbo].[Pp_Ec] AS main
    ON sub.[Ec_no] = main.[Ec_no]
WHERE main.[Ec_distinction] = 1
  AND ISNULL(sub.[Ec_eol], N'') = N''
  AND sub.[IsAssyManage] = 0;
PRINT N'12.01 制造1课管理标志：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 12.02 设变区分 1：部管课管理
UPDATE sub
SET sub.[IsMmManage] = 1
FROM [LeanFine_Pord].[dbo].[Pp_Ec_Sub] AS sub
INNER JOIN [LeanFine_Pord].[dbo].[Pp_Ec] AS main
    ON sub.[Ec_no] = main.[Ec_no]
WHERE main.[Ec_distinction] = 1
  AND sub.[Ec_location] <> N'C003'
  AND sub.[Ec_procurement] = N'F'
  AND ISNULL(sub.[Ec_eol], N'') = N''
  AND sub.[IsMmManage] = 0;
PRINT N'12.02 部管课管理标志 区分1：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 12.03 设变区分 2：部管课管理
UPDATE sub
SET sub.[IsMmManage] = 1
FROM [LeanFine_Pord].[dbo].[Pp_Ec_Sub] AS sub
INNER JOIN [LeanFine_Pord].[dbo].[Pp_Ec] AS main
    ON sub.[Ec_no] = main.[Ec_no]
WHERE main.[Ec_distinction] = 2
  AND sub.[Ec_location] <> N'C003'
  AND sub.[Ec_procurement] = N'F'
  AND ISNULL(sub.[Ec_eol], N'') = N''
  AND sub.[IsMmManage] = 0;
PRINT N'12.03 部管课管理标志 区分2：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 12.04 设变区分 1、库位 C003、采购 F：PCBA 管理
UPDATE sub
SET sub.[IsPcbaManage] = 1
FROM [LeanFine_Pord].[dbo].[Pp_Ec_Sub] AS sub
INNER JOIN [LeanFine_Pord].[dbo].[Pp_Ec] AS main
    ON sub.[Ec_no] = main.[Ec_no]
WHERE main.[Ec_distinction] = 1
  AND sub.[Ec_location] = N'C003'
  AND sub.[Ec_procurement] = N'F'
  AND ISNULL(sub.[Ec_eol], N'') = N''
  AND sub.[IsPcbaManage] = 0;
PRINT N'12.04 PCBA 管理标志 区分1 采购F：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 12.05 设变区分 1、采购 E：PCBA 管理
UPDATE sub
SET sub.[IsPcbaManage] = 1
FROM [LeanFine_Pord].[dbo].[Pp_Ec_Sub] AS sub
INNER JOIN [LeanFine_Pord].[dbo].[Pp_Ec] AS main
    ON sub.[Ec_no] = main.[Ec_no]
WHERE main.[Ec_distinction] = 1
  AND sub.[Ec_procurement] = N'E'
  AND ISNULL(sub.[Ec_eol], N'') = N''
  AND sub.[IsPcbaManage] = 0;
PRINT N'12.05 PCBA 管理标志 区分1 采购E：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 12.06 设变区分 2、库位 C003、采购 F：PCBA 管理
UPDATE sub
SET sub.[IsPcbaManage] = 1
FROM [LeanFine_Pord].[dbo].[Pp_Ec_Sub] AS sub
INNER JOIN [LeanFine_Pord].[dbo].[Pp_Ec] AS main
    ON sub.[Ec_no] = main.[Ec_no]
WHERE main.[Ec_distinction] = 2
  AND sub.[Ec_location] = N'C003'
  AND sub.[Ec_procurement] = N'F'
  AND ISNULL(sub.[Ec_eol], N'') = N''
  AND sub.[IsPcbaManage] = 0;
PRINT N'12.06 PCBA 管理标志 区分2 采购F：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 12.07 设变区分 2、采购 E：PCBA 管理
UPDATE sub
SET sub.[IsPcbaManage] = 1
FROM [LeanFine_Pord].[dbo].[Pp_Ec_Sub] AS sub
INNER JOIN [LeanFine_Pord].[dbo].[Pp_Ec] AS main
    ON sub.[Ec_no] = main.[Ec_no]
WHERE main.[Ec_distinction] = 2
  AND sub.[Ec_procurement] = N'E'
  AND ISNULL(sub.[Ec_eol], N'') = N''
  AND sub.[IsPcbaManage] = 0;
PRINT N'12.07 PCBA 管理标志 区分2 采购E：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 12.08 非整机且制一日期为空：写成制一不管理
UPDATE s
SET s.[Ec_p1ddate] = CONVERT(varchar(8), s.[CreateDate], 112),
    s.[Ec_p1dline] = N'制一不管理',
    s.[Ec_p1dlot] = N'制一不管理',
    s.[Ec_p1dnote] = N'制一不管理'
FROM [LeanFine_Pord].[dbo].[Pp_Ec_Sub] AS s
INNER JOIN [LeanFine_Pord].[dbo].[Mm_Material] AS m
    ON m.[MatItem] = s.[Ec_bomitem]
WHERE m.[MatType] <> N'FERT'
  AND ISNULL(s.[Ec_p1ddate], N'') = N'';
PRINT N'12.08 非整机制一不管理：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 12.09 非整机且制一批次为空：写成与制一无关
UPDATE s
SET s.[Ec_p1ddate] = s.[Ec_entrydate],
    s.[Ec_p1dline] = N'与制一无关',
    s.[Ec_p1dlot] = N'与制一无关',
    s.[Ec_p1dnote] = N'与制一无关'
FROM [LeanFine_Pord].[dbo].[Pp_Ec_Sub] AS s
LEFT JOIN [LeanFine_Pord].[dbo].[Mm_Material] AS m
    ON s.[Ec_bomitem] = m.[MatItem]
WHERE m.[MatType] <> N'FERT'
  AND ISNULL(s.[Ec_p1dlot], N'') = N'';
PRINT N'12.09 非整机与制一无关：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

