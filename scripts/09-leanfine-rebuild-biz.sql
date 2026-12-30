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
