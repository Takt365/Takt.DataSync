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
