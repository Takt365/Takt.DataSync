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
