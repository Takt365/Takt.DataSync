-- ========================================
-- 项目名称：节拍·Takt.DataSync
-- 文件名称：01-sap-clean-leading-zeros.sql
-- 创建时间：2026-12-29
-- 创建人：Takt365(Cursor AI)
-- 脚本名称：Sap_Data 去除物料前导 0
-- 执行顺序：10
-- 功能说明：
--   源表去前导 0 只在本脚本完成。纯数字且长度大于 10 的物料号去掉前面的 0。
--   含字母或其他字符的物料号保持原值。
--   只有 PP_SapModelDest 没有 TEMP，其余源表都处理对应 TEMP。
--   TEMP 列名、类型、长度、可空必须与对应源表相同。已有 TEMP 列不一致时按源表改正。
--   PP_SapEcn / PP_SapEcn_TEMP 没有物料号列，Z002 是机种，不去前导 0。
--   源库订单只处理 PP_SapOrders / PP_SapOrders_TEMP。
-- 涉及库表：
--   Sap_Data.dbo.PP_SapEcn / PP_SapEcn_TEMP
--   Sap_Data.dbo.PP_SapEcnSub / PP_SapEcnSub_TEMP
--   Sap_Data.dbo.PP_SapManhour / PP_SapManhour_TEMP
--   Sap_Data.dbo.PP_SapMaterial / PP_SapMaterial_TEMP
--   Sap_Data.dbo.PP_SapModelDest
--   Sap_Data.dbo.PP_SapOrders / PP_SapOrders_TEMP
--   Sap_Data.dbo.PP_SapOrderSerial / PP_SapOrderSerial_TEMP
-- 日志说明：每步 PRINT 影响行数。单独一行的 GO 拆成一批。
-- ========================================

SET XACT_ABORT ON;
GO

-- 01.00 TEMP 列与对应源表保持相同：缺表按源表生成，缺列补上，类型长度可空按源表改正
DECLARE @src sysname;
DECLARE @temp sysname;
DECLARE @createSql nvarchar(max);
DECLARE @pkSql nvarchar(max);
DECLARE @col sysname;
DECLARE @typeName sysname;
DECLARE @maxLen smallint;
DECLARE @prec tinyint;
DECLARE @scale tinyint;
DECLARE @nullable bit;
DECLARE @typeSql nvarchar(200);
DECLARE @alterSql nvarchar(max);
DECLARE @added int = 0;
DECLARE @altered int = 0;
DECLARE @created int = 0;

DECLARE table_cur CURSOR LOCAL FAST_FORWARD FOR
SELECT src, temp
FROM
(
    VALUES
        (N'PP_SapEcn', N'PP_SapEcn_TEMP'),
        (N'PP_SapEcnSub', N'PP_SapEcnSub_TEMP'),
        (N'PP_SapManhour', N'PP_SapManhour_TEMP'),
        (N'PP_SapMaterial', N'PP_SapMaterial_TEMP'),
        (N'PP_SapOrders', N'PP_SapOrders_TEMP'),
        (N'PP_SapOrderSerial', N'PP_SapOrderSerial_TEMP')
) AS t(src, temp);

OPEN table_cur;
FETCH NEXT FROM table_cur INTO @src, @temp;
WHILE @@FETCH_STATUS = 0
BEGIN
    IF OBJECT_ID(N'[Sap_Data].[dbo].' + QUOTENAME(@temp), N'U') IS NULL
    BEGIN
        SET @createSql = N'SELECT * INTO [Sap_Data].[dbo].' + QUOTENAME(@temp)
            + N' FROM [Sap_Data].[dbo].' + QUOTENAME(@src) + N' WHERE 1 = 0;';
        EXEC (@createSql);

        SET @pkSql = N'ALTER TABLE [Sap_Data].[dbo].' + QUOTENAME(@temp)
            + N' ALTER COLUMN [GUID] uniqueidentifier NOT NULL;'
            + N' ALTER TABLE [Sap_Data].[dbo].' + QUOTENAME(@temp)
            + N' ADD CONSTRAINT ' + QUOTENAME(N'PK_dbo.' + @temp)
            + N' PRIMARY KEY ([GUID]);';
        EXEC (@pkSql);
        SET @created = @created + 1;
    END;

    DECLARE col_cur CURSOR LOCAL FAST_FORWARD FOR
    SELECT
        srcCol.name,
        srcType.name,
        srcCol.max_length,
        srcCol.precision,
        srcCol.scale,
        srcCol.is_nullable
    FROM [Sap_Data].sys.columns AS srcCol
    INNER JOIN [Sap_Data].sys.types AS srcType
        ON srcType.user_type_id = srcCol.user_type_id
    WHERE srcCol.object_id = OBJECT_ID(N'[Sap_Data].[dbo].' + QUOTENAME(@src))
    ORDER BY srcCol.column_id;

    OPEN col_cur;
    FETCH NEXT FROM col_cur INTO @col, @typeName, @maxLen, @prec, @scale, @nullable;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @typeSql =
            CASE
                WHEN @typeName IN (N'nvarchar', N'nchar') THEN
                    @typeName + N'(' + CASE WHEN @maxLen = -1 THEN N'max' ELSE CAST(@maxLen / 2 AS nvarchar(10)) END + N')'
                WHEN @typeName IN (N'varchar', N'char', N'varbinary', N'binary') THEN
                    @typeName + N'(' + CASE WHEN @maxLen = -1 THEN N'max' ELSE CAST(@maxLen AS nvarchar(10)) END + N')'
                WHEN @typeName IN (N'decimal', N'numeric') THEN
                    @typeName + N'(' + CAST(@prec AS nvarchar(10)) + N',' + CAST(@scale AS nvarchar(10)) + N')'
                WHEN @typeName IN (N'datetime2', N'time', N'datetimeoffset') THEN
                    @typeName + N'(' + CAST(@scale AS nvarchar(10)) + N')'
                ELSE @typeName
            END
            + CASE WHEN @nullable = 1 THEN N' NULL' ELSE N' NOT NULL' END;

        IF COL_LENGTH(N'[Sap_Data].[dbo].' + QUOTENAME(@temp), @col) IS NULL
           AND NOT EXISTS
           (
               SELECT 1
               FROM [Sap_Data].sys.columns AS tempCol
               WHERE tempCol.object_id = OBJECT_ID(N'[Sap_Data].[dbo].' + QUOTENAME(@temp))
                 AND tempCol.name = @col
           )
        BEGIN
            SET @alterSql = N'ALTER TABLE [Sap_Data].[dbo].' + QUOTENAME(@temp)
                + N' ADD ' + QUOTENAME(@col) + N' ' + @typeSql + N';';
            EXEC (@alterSql);
            SET @added = @added + 1;
        END
        ELSE IF EXISTS
        (
            SELECT 1
            FROM [Sap_Data].sys.columns AS tempCol
            INNER JOIN [Sap_Data].sys.types AS tempType
                ON tempType.user_type_id = tempCol.user_type_id
            WHERE tempCol.object_id = OBJECT_ID(N'[Sap_Data].[dbo].' + QUOTENAME(@temp))
              AND tempCol.name = @col
              AND
              (
                  tempType.name <> @typeName
                  OR tempCol.max_length <> @maxLen
                  OR tempCol.precision <> @prec
                  OR tempCol.scale <> @scale
                  OR tempCol.is_nullable <> @nullable
              )
        )
        BEGIN
            SET @alterSql = N'ALTER TABLE [Sap_Data].[dbo].' + QUOTENAME(@temp)
                + N' ALTER COLUMN ' + QUOTENAME(@col) + N' ' + @typeSql + N';';
            EXEC (@alterSql);
            SET @altered = @altered + 1;
        END;

        FETCH NEXT FROM col_cur INTO @col, @typeName, @maxLen, @prec, @scale, @nullable;
    END;
    CLOSE col_cur;
    DEALLOCATE col_cur;

    FETCH NEXT FROM table_cur INTO @src, @temp;
END;
CLOSE table_cur;
DEALLOCATE table_cur;

PRINT N'01.00 TEMP 列与源表对齐：新建表 ' + CAST(@created AS nvarchar(20))
    + N' 张，补列 ' + CAST(@added AS nvarchar(20))
    + N' 列，改正 ' + CAST(@altered AS nvarchar(20)) + N' 列';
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

-- 01.05 PP_SapManhour.D_SAP_ZPBLD_Z002 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapManhour]
SET [D_SAP_ZPBLD_Z002] = CAST(CONVERT(bigint, [D_SAP_ZPBLD_Z002]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_ZPBLD_Z002]) = 0
  AND LEN([D_SAP_ZPBLD_Z002]) > 10
  AND [D_SAP_ZPBLD_Z002] <> CAST(CONVERT(bigint, [D_SAP_ZPBLD_Z002]) AS nvarchar(50));
PRINT N'01.05 PP_SapManhour.Z002 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 01.06 PP_SapMaterial.D_SAP_ZCA1D_Z002 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapMaterial]
SET [D_SAP_ZCA1D_Z002] = CAST(CONVERT(bigint, [D_SAP_ZCA1D_Z002]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_ZCA1D_Z002]) = 0
  AND LEN([D_SAP_ZCA1D_Z002]) > 10
  AND [D_SAP_ZCA1D_Z002] <> CAST(CONVERT(bigint, [D_SAP_ZCA1D_Z002]) AS nvarchar(50));
PRINT N'01.06 PP_SapMaterial.Z002 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 01.07 PP_SapModelDest.D_SAP_DEST_Z001 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapModelDest]
SET [D_SAP_DEST_Z001] = CAST(CONVERT(bigint, [D_SAP_DEST_Z001]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_DEST_Z001]) = 0
  AND LEN([D_SAP_DEST_Z001]) > 10
  AND [D_SAP_DEST_Z001] <> CAST(CONVERT(bigint, [D_SAP_DEST_Z001]) AS nvarchar(50));
PRINT N'01.07 PP_SapModelDest.Z001 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 01.08 PP_SapOrders.D_SAP_COOIS_C003 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapOrders]
SET [D_SAP_COOIS_C003] = CAST(CONVERT(bigint, [D_SAP_COOIS_C003]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_COOIS_C003]) = 0
  AND LEN([D_SAP_COOIS_C003]) > 10
  AND [D_SAP_COOIS_C003] <> CAST(CONVERT(bigint, [D_SAP_COOIS_C003]) AS nvarchar(50));
PRINT N'01.08 PP_SapOrders.C003 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 01.09 PP_SapOrderSerial.D_SAP_SER05_C003 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapOrderSerial]
SET [D_SAP_SER05_C003] = CAST(CONVERT(bigint, [D_SAP_SER05_C003]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_SER05_C003]) = 0
  AND LEN([D_SAP_SER05_C003]) > 10
  AND [D_SAP_SER05_C003] <> CAST(CONVERT(bigint, [D_SAP_SER05_C003]) AS nvarchar(50));
PRINT N'01.09 PP_SapOrderSerial.C003 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 01.10 PP_SapEcnSub_TEMP 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapEcnSub_TEMP]
SET [D_SAP_ZPABD_S002] = CAST(CONVERT(bigint, [D_SAP_ZPABD_S002]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_ZPABD_S002]) = 0
  AND LEN([D_SAP_ZPABD_S002]) > 10
  AND [D_SAP_ZPABD_S002] <> CAST(CONVERT(bigint, [D_SAP_ZPABD_S002]) AS nvarchar(50));
PRINT N'01.10 PP_SapEcnSub_TEMP.S002 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';

UPDATE [Sap_Data].[dbo].[PP_SapEcnSub_TEMP]
SET [D_SAP_ZPABD_S003] = CAST(CONVERT(bigint, [D_SAP_ZPABD_S003]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_ZPABD_S003]) = 0
  AND LEN([D_SAP_ZPABD_S003]) > 10
  AND [D_SAP_ZPABD_S003] <> CAST(CONVERT(bigint, [D_SAP_ZPABD_S003]) AS nvarchar(50));
PRINT N'01.10 PP_SapEcnSub_TEMP.S003 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';

UPDATE [Sap_Data].[dbo].[PP_SapEcnSub_TEMP]
SET [D_SAP_ZPABD_S004] = CAST(CONVERT(bigint, [D_SAP_ZPABD_S004]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_ZPABD_S004]) = 0
  AND LEN([D_SAP_ZPABD_S004]) > 10
  AND [D_SAP_ZPABD_S004] <> CAST(CONVERT(bigint, [D_SAP_ZPABD_S004]) AS nvarchar(50));
PRINT N'01.10 PP_SapEcnSub_TEMP.S004 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';

UPDATE [Sap_Data].[dbo].[PP_SapEcnSub_TEMP]
SET [D_SAP_ZPABD_S008] = CAST(CONVERT(bigint, [D_SAP_ZPABD_S008]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_ZPABD_S008]) = 0
  AND LEN([D_SAP_ZPABD_S008]) > 10
  AND [D_SAP_ZPABD_S008] <> CAST(CONVERT(bigint, [D_SAP_ZPABD_S008]) AS nvarchar(50));
PRINT N'01.10 PP_SapEcnSub_TEMP.S008 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 01.11 PP_SapManhour_TEMP.D_SAP_ZPBLD_Z002 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapManhour_TEMP]
SET [D_SAP_ZPBLD_Z002] = CAST(CONVERT(bigint, [D_SAP_ZPBLD_Z002]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_ZPBLD_Z002]) = 0
  AND LEN([D_SAP_ZPBLD_Z002]) > 10
  AND [D_SAP_ZPBLD_Z002] <> CAST(CONVERT(bigint, [D_SAP_ZPBLD_Z002]) AS nvarchar(50));
PRINT N'01.11 PP_SapManhour_TEMP.Z002 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 01.12 PP_SapMaterial_TEMP.D_SAP_ZCA1D_Z002 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapMaterial_TEMP]
SET [D_SAP_ZCA1D_Z002] = CAST(CONVERT(bigint, [D_SAP_ZCA1D_Z002]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_ZCA1D_Z002]) = 0
  AND LEN([D_SAP_ZCA1D_Z002]) > 10
  AND [D_SAP_ZCA1D_Z002] <> CAST(CONVERT(bigint, [D_SAP_ZCA1D_Z002]) AS nvarchar(50));
PRINT N'01.12 PP_SapMaterial_TEMP.Z002 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 01.13 PP_SapOrders_TEMP.D_SAP_COOIS_C003 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapOrders_TEMP]
SET [D_SAP_COOIS_C003] = CAST(CONVERT(bigint, [D_SAP_COOIS_C003]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_COOIS_C003]) = 0
  AND LEN([D_SAP_COOIS_C003]) > 10
  AND [D_SAP_COOIS_C003] <> CAST(CONVERT(bigint, [D_SAP_COOIS_C003]) AS nvarchar(50));
PRINT N'01.13 PP_SapOrders_TEMP.C003 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 01.14 PP_SapOrderSerial_TEMP.D_SAP_SER05_C003 去除前导 0
UPDATE [Sap_Data].[dbo].[PP_SapOrderSerial_TEMP]
SET [D_SAP_SER05_C003] = CAST(CONVERT(bigint, [D_SAP_SER05_C003]) AS nvarchar(50))
WHERE PATINDEX('%[^0-9]%', [D_SAP_SER05_C003]) = 0
  AND LEN([D_SAP_SER05_C003]) > 10
  AND [D_SAP_SER05_C003] <> CAST(CONVERT(bigint, [D_SAP_SER05_C003]) AS nvarchar(50));
PRINT N'01.14 PP_SapOrderSerial_TEMP.C003 去除前导 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO
