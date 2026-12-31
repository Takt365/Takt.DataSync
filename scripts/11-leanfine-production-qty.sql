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
