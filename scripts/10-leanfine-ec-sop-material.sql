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
