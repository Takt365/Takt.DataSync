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
