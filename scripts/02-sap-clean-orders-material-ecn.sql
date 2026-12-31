-- ========================================
-- 项目名称：节拍·Takt.DataSync
-- 文件名称：02-sap-clean-orders-material-ecn.sql
-- 创建时间：2026-12-29
-- 创建人：Takt365(Cursor AI)
-- 脚本名称：Sap_Data 源表去重复
-- 执行顺序：20
-- 功能说明：
--   源表去重复只在本脚本完成。去重保留最大 GUID。
--   重复行先写入对应 _Prep 表，再从源表物理删除。Prep 表不存在时按源表结构生成。
--   Prep 列名、类型、长度、可空必须与对应源表相同。已有 Prep 列不一致时按源表改正。
--   TEMP 列名、类型、长度、可空必须与对应源表相同。已有 TEMP 列不一致时按源表改正。
--   TEMP 重复行写入同一张正式表 _Prep，备注写成 TEMP重复。
--   子设变先把空旧物料、空新物料写成 0，再按 10 列去重。
--   再按设变号码匹配主设变：有主无子删除主设变，无主有子删除子设变。
--   订单按订单号+物料号去重。序列号按工单+物料+序列号去重。
--   只有 PP_SapModelDest 没有 TEMP，其余源表都按同样规则处理对应 TEMP。
-- 涉及库表：
--   Sap_Data.dbo.PP_SapEcn / PP_SapEcn_TEMP / PP_SapEcn_Prep
--   Sap_Data.dbo.PP_SapEcnSub / PP_SapEcnSub_TEMP / PP_SapEcnSub_Prep
--   Sap_Data.dbo.PP_SapManhour_TEMP
--   Sap_Data.dbo.PP_SapMaterial / PP_SapMaterial_TEMP / PP_SapMaterial_Prep
--   Sap_Data.dbo.PP_SapModelDest / PP_SapModelDest_Prep
--   Sap_Data.dbo.PP_SapOrders / PP_SapOrders_TEMP / PP_SapOrders_Prep
--   Sap_Data.dbo.PP_SapOrderSerial / PP_SapOrderSerial_TEMP / PP_SapOrderSerial_Prep
-- 日志说明：每步 PRINT 影响行数。单独一行的 GO 拆成一批。
-- ========================================

SET XACT_ABORT ON;
GO

-- 02.00 Prep 与 TEMP 列与对应源表保持相同：缺表按源表生成，缺列补上，类型长度可空按源表改正
DECLARE @src sysname;
DECLARE @prep sysname;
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
SELECT src, prep
FROM
(
    VALUES
        (N'PP_SapEcn', N'PP_SapEcn_Prep'),
        (N'PP_SapEcnSub', N'PP_SapEcnSub_Prep'),
        (N'PP_SapMaterial', N'PP_SapMaterial_Prep'),
        (N'PP_SapModelDest', N'PP_SapModelDest_Prep'),
        (N'PP_SapOrders', N'PP_SapOrders_Prep'),
        (N'PP_SapOrderSerial', N'PP_SapOrderSerial_Prep'),
        (N'PP_SapEcn', N'PP_SapEcn_TEMP'),
        (N'PP_SapEcnSub', N'PP_SapEcnSub_TEMP'),
        (N'PP_SapManhour', N'PP_SapManhour_TEMP'),
        (N'PP_SapMaterial', N'PP_SapMaterial_TEMP'),
        (N'PP_SapOrders', N'PP_SapOrders_TEMP'),
        (N'PP_SapOrderSerial', N'PP_SapOrderSerial_TEMP')
) AS t(src, prep);

OPEN table_cur;
FETCH NEXT FROM table_cur INTO @src, @prep;
WHILE @@FETCH_STATUS = 0
BEGIN
    IF OBJECT_ID(N'[Sap_Data].[dbo].' + QUOTENAME(@prep), N'U') IS NULL
    BEGIN
        SET @createSql = N'SELECT * INTO [Sap_Data].[dbo].' + QUOTENAME(@prep)
            + N' FROM [Sap_Data].[dbo].' + QUOTENAME(@src) + N' WHERE 1 = 0;';
        EXEC (@createSql);

        SET @pkSql = N'ALTER TABLE [Sap_Data].[dbo].' + QUOTENAME(@prep)
            + N' ALTER COLUMN [GUID] uniqueidentifier NOT NULL;'
            + N' ALTER TABLE [Sap_Data].[dbo].' + QUOTENAME(@prep)
            + N' ADD CONSTRAINT ' + QUOTENAME(N'PK_dbo.' + @prep)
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

        IF COL_LENGTH(N'[Sap_Data].[dbo].' + QUOTENAME(@prep), @col) IS NULL
           AND NOT EXISTS
           (
               SELECT 1
               FROM [Sap_Data].sys.columns AS prepCol
               WHERE prepCol.object_id = OBJECT_ID(N'[Sap_Data].[dbo].' + QUOTENAME(@prep))
                 AND prepCol.name = @col
           )
        BEGIN
            SET @alterSql = N'ALTER TABLE [Sap_Data].[dbo].' + QUOTENAME(@prep)
                + N' ADD ' + QUOTENAME(@col) + N' ' + @typeSql + N';';
            EXEC (@alterSql);
            SET @added = @added + 1;
        END
        ELSE IF EXISTS
        (
            SELECT 1
            FROM [Sap_Data].sys.columns AS prepCol
            INNER JOIN [Sap_Data].sys.types AS prepType
                ON prepType.user_type_id = prepCol.user_type_id
            WHERE prepCol.object_id = OBJECT_ID(N'[Sap_Data].[dbo].' + QUOTENAME(@prep))
              AND prepCol.name = @col
              AND
              (
                  prepType.name <> @typeName
                  OR prepCol.max_length <> @maxLen
                  OR prepCol.precision <> @prec
                  OR prepCol.scale <> @scale
                  OR prepCol.is_nullable <> @nullable
              )
        )
        BEGIN
            SET @alterSql = N'ALTER TABLE [Sap_Data].[dbo].' + QUOTENAME(@prep)
                + N' ALTER COLUMN ' + QUOTENAME(@col) + N' ' + @typeSql + N';';
            EXEC (@alterSql);
            SET @altered = @altered + 1;
        END;

        FETCH NEXT FROM col_cur INTO @col, @typeName, @maxLen, @prec, @scale, @nullable;
    END;
    CLOSE col_cur;
    DEALLOCATE col_cur;

    FETCH NEXT FROM table_cur INTO @src, @prep;
END;
CLOSE table_cur;
DEALLOCATE table_cur;

PRINT N'02.00 Prep 与 TEMP 列与源表对齐：新建表 ' + CAST(@created AS nvarchar(20))
    + N' 张，补列 ' + CAST(@added AS nvarchar(20))
    + N' 列，改正 ' + CAST(@altered AS nvarchar(20)) + N' 列';
GO

-- 02.01 设变子件空旧物料、空新物料写成 0
UPDATE [Sap_Data].[dbo].[PP_SapEcnSub]
SET [D_SAP_ZPABD_S004] = CASE WHEN ISNULL([D_SAP_ZPABD_S004], N'') = N'' THEN N'0' ELSE [D_SAP_ZPABD_S004] END,
    [D_SAP_ZPABD_S008] = CASE WHEN ISNULL([D_SAP_ZPABD_S008], N'') = N'' THEN N'0' ELSE [D_SAP_ZPABD_S008] END
WHERE ISNULL([D_SAP_ZPABD_S004], N'') = N''
   OR ISNULL([D_SAP_ZPABD_S008], N'') = N'';
PRINT N'02.01 PP_SapEcnSub 空旧物料空新物料写成 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 02.02 源设变子件按 10 列去重：重复行先写入 Prep，再物理删除，保留最大 GUID
BEGIN TRY
    BEGIN TRAN;

    IF OBJECT_ID(N'[Sap_Data].[dbo].[PP_SapEcnSub_Prep]', N'U') IS NULL
    BEGIN
        SELECT *
        INTO [Sap_Data].[dbo].[PP_SapEcnSub_Prep]
        FROM [Sap_Data].[dbo].[PP_SapEcnSub]
        WHERE 1 = 0;

        ALTER TABLE [Sap_Data].[dbo].[PP_SapEcnSub_Prep] ALTER COLUMN [GUID] uniqueidentifier NOT NULL;
        ALTER TABLE [Sap_Data].[dbo].[PP_SapEcnSub_Prep] ADD CONSTRAINT [PK_dbo.PP_SapEcnSub_Prep] PRIMARY KEY ([GUID]);
    END;

    DECLARE @prep02 int = 0;
    DECLARE @del02 int = 0;

    INSERT INTO [Sap_Data].[dbo].[PP_SapEcnSub_Prep]
    (
        [GUID], [D_SAP_ZPABD_S001], [D_SAP_ZPABD_S002], [D_SAP_ZPABD_S003], [D_SAP_ZPABD_S004],
        [D_SAP_ZPABD_S005], [D_SAP_ZPABD_S006], [D_SAP_ZPABD_S007], [D_SAP_ZPABD_S008], [D_SAP_ZPABD_S009],
        [D_SAP_ZPABD_S010], [D_SAP_ZPABD_S011], [D_SAP_ZPABD_S012], [D_SAP_ZPABD_S013], [D_SAP_ZPABD_S014],
        [D_SAP_ZPABD_S015], [D_SAP_ZPABD_S016], [D_SAP_ZPABD_S017], [Remark], [isDelete],
        [Creator], [CreateTime], [Modifier], [ModifyTime]
    )
    SELECT
        src.[GUID], src.[D_SAP_ZPABD_S001], src.[D_SAP_ZPABD_S002], src.[D_SAP_ZPABD_S003], src.[D_SAP_ZPABD_S004],
        src.[D_SAP_ZPABD_S005], src.[D_SAP_ZPABD_S006], src.[D_SAP_ZPABD_S007], src.[D_SAP_ZPABD_S008], src.[D_SAP_ZPABD_S009],
        src.[D_SAP_ZPABD_S010], src.[D_SAP_ZPABD_S011], src.[D_SAP_ZPABD_S012], src.[D_SAP_ZPABD_S013], src.[D_SAP_ZPABD_S014],
        src.[D_SAP_ZPABD_S015], src.[D_SAP_ZPABD_S016], src.[D_SAP_ZPABD_S017], src.[Remark], src.[isDelete],
        src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
    FROM [Sap_Data].[dbo].[PP_SapEcnSub] AS src
    INNER JOIN
    (
        SELECT [GUID], ROW_NUMBER() OVER
        (
            PARTITION BY
                ISNULL([D_SAP_ZPABD_S001], N''),
                ISNULL([D_SAP_ZPABD_S002], N''),
                ISNULL([D_SAP_ZPABD_S003], N''),
                ISNULL([D_SAP_ZPABD_S004], N''),
                [D_SAP_ZPABD_S006],
                ISNULL([D_SAP_ZPABD_S007], N''),
                ISNULL([D_SAP_ZPABD_S008], N''),
                [D_SAP_ZPABD_S010],
                ISNULL([D_SAP_ZPABD_S011], N''),
                ISNULL([D_SAP_ZPABD_S012], N'')
            ORDER BY [GUID] DESC
        ) AS rn
        FROM [Sap_Data].[dbo].[PP_SapEcnSub]
    ) AS dup ON dup.[GUID] = src.[GUID]
    WHERE dup.rn > 1
      AND NOT EXISTS
      (
          SELECT 1
          FROM [Sap_Data].[dbo].[PP_SapEcnSub_Prep] AS prep
          WHERE prep.[GUID] = src.[GUID]
      );
    SET @prep02 = @@ROWCOUNT;

    DELETE src
    FROM [Sap_Data].[dbo].[PP_SapEcnSub] AS src
    INNER JOIN
    (
        SELECT [GUID], ROW_NUMBER() OVER
        (
            PARTITION BY
                ISNULL([D_SAP_ZPABD_S001], N''),
                ISNULL([D_SAP_ZPABD_S002], N''),
                ISNULL([D_SAP_ZPABD_S003], N''),
                ISNULL([D_SAP_ZPABD_S004], N''),
                [D_SAP_ZPABD_S006],
                ISNULL([D_SAP_ZPABD_S007], N''),
                ISNULL([D_SAP_ZPABD_S008], N''),
                [D_SAP_ZPABD_S010],
                ISNULL([D_SAP_ZPABD_S011], N''),
                ISNULL([D_SAP_ZPABD_S012], N'')
            ORDER BY [GUID] DESC
        ) AS rn
        FROM [Sap_Data].[dbo].[PP_SapEcnSub]
    ) AS dup ON dup.[GUID] = src.[GUID]
    WHERE dup.rn > 1;
    SET @del02 = @@ROWCOUNT;

    COMMIT;
    PRINT N'02.02 PP_SapEcnSub 按 10 列去重：Prep 写入 ' + CAST(@prep02 AS nvarchar(20)) + N' 行，删除 ' + CAST(@del02 AS nvarchar(20)) + N' 行';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO

-- 02.03 设变按设变号去重：重复行先写入 Prep，再物理删除，保留最大 GUID
BEGIN TRY
    BEGIN TRAN;

    IF OBJECT_ID(N'[Sap_Data].[dbo].[PP_SapEcn_Prep]', N'U') IS NULL
    BEGIN
        SELECT *
        INTO [Sap_Data].[dbo].[PP_SapEcn_Prep]
        FROM [Sap_Data].[dbo].[PP_SapEcn]
        WHERE 1 = 0;

        ALTER TABLE [Sap_Data].[dbo].[PP_SapEcn_Prep] ALTER COLUMN [GUID] uniqueidentifier NOT NULL;
        ALTER TABLE [Sap_Data].[dbo].[PP_SapEcn_Prep] ADD CONSTRAINT [PK_dbo.PP_SapEcn_Prep] PRIMARY KEY ([GUID]);
    END;

    DECLARE @prep03 int = 0;
    DECLARE @del03 int = 0;

    INSERT INTO [Sap_Data].[dbo].[PP_SapEcn_Prep]
    (
        [GUID], [D_SAP_ZPABD_Z001], [D_SAP_ZPABD_Z002], [D_SAP_ZPABD_Z003], [D_SAP_ZPABD_Z004],
        [D_SAP_ZPABD_Z005], [D_SAP_ZPABD_Z006], [D_SAP_ZPABD_Z007], [D_SAP_ZPABD_Z008], [D_SAP_ZPABD_Z009],
        [D_SAP_ZPABD_Z010], [D_SAP_ZPABD_Z011], [D_SAP_ZPABD_Z012], [D_SAP_ZPABD_Z013], [D_SAP_ZPABD_Z014],
        [D_SAP_ZPABD_Z015], [D_SAP_ZPABD_Z016], [D_SAP_ZPABD_Z017], [D_SAP_ZPABD_Z018], [D_SAP_ZPABD_Z019],
        [D_SAP_ZPABD_Z020], [D_SAP_ZPABD_Z021], [D_SAP_ZPABD_Z022], [D_SAP_ZPABD_Z023], [D_SAP_ZPABD_Z024],
        [D_SAP_ZPABD_Z025], [D_SAP_ZPABD_Z026], [D_SAP_ZPABD_Z027], [Remark], [isDelete],
        [Creator], [CreateTime], [Modifier], [ModifyTime]
    )
    SELECT
        src.[GUID], src.[D_SAP_ZPABD_Z001], src.[D_SAP_ZPABD_Z002], src.[D_SAP_ZPABD_Z003], src.[D_SAP_ZPABD_Z004],
        src.[D_SAP_ZPABD_Z005], src.[D_SAP_ZPABD_Z006], src.[D_SAP_ZPABD_Z007], src.[D_SAP_ZPABD_Z008], src.[D_SAP_ZPABD_Z009],
        src.[D_SAP_ZPABD_Z010], src.[D_SAP_ZPABD_Z011], src.[D_SAP_ZPABD_Z012], src.[D_SAP_ZPABD_Z013], src.[D_SAP_ZPABD_Z014],
        src.[D_SAP_ZPABD_Z015], src.[D_SAP_ZPABD_Z016], src.[D_SAP_ZPABD_Z017], src.[D_SAP_ZPABD_Z018], src.[D_SAP_ZPABD_Z019],
        src.[D_SAP_ZPABD_Z020], src.[D_SAP_ZPABD_Z021], src.[D_SAP_ZPABD_Z022], src.[D_SAP_ZPABD_Z023], src.[D_SAP_ZPABD_Z024],
        src.[D_SAP_ZPABD_Z025], src.[D_SAP_ZPABD_Z026], src.[D_SAP_ZPABD_Z027], src.[Remark], src.[isDelete],
        src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
    FROM [Sap_Data].[dbo].[PP_SapEcn] AS src
    WHERE src.[GUID] NOT IN
    (
        SELECT MAX([GUID])
        FROM [Sap_Data].[dbo].[PP_SapEcn]
        GROUP BY [D_SAP_ZPABD_Z001]
    )
      AND NOT EXISTS
      (
          SELECT 1
          FROM [Sap_Data].[dbo].[PP_SapEcn_Prep] AS prep
          WHERE prep.[GUID] = src.[GUID]
      );
    SET @prep03 = @@ROWCOUNT;

    DELETE dest
    FROM [Sap_Data].[dbo].[PP_SapEcn] AS dest
    WHERE dest.[GUID] NOT IN
    (
        SELECT MAX([GUID])
        FROM [Sap_Data].[dbo].[PP_SapEcn]
        GROUP BY [D_SAP_ZPABD_Z001]
    );
    SET @del03 = @@ROWCOUNT;

    COMMIT;
    PRINT N'02.03 PP_SapEcn 去重：Prep 写入 ' + CAST(@prep03 AS nvarchar(20)) + N' 行，删除 ' + CAST(@del03 AS nvarchar(20)) + N' 行';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO

-- 02.04 有主设变、无子设变：删除主设变
DELETE h
FROM [Sap_Data].[dbo].[PP_SapEcn] AS h
WHERE NOT EXISTS
(
    SELECT 1
    FROM [Sap_Data].[dbo].[PP_SapEcnSub] AS s
    WHERE ISNULL(s.[D_SAP_ZPABD_S001], N'') = ISNULL(h.[D_SAP_ZPABD_Z001], N'')
);
PRINT N'02.04 PP_SapEcn 有主无子删除：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 02.05 无主设变、有子设变：删除子设变
DELETE s
FROM [Sap_Data].[dbo].[PP_SapEcnSub] AS s
WHERE NOT EXISTS
(
    SELECT 1
    FROM [Sap_Data].[dbo].[PP_SapEcn] AS h
    WHERE ISNULL(h.[D_SAP_ZPABD_Z001], N'') = ISNULL(s.[D_SAP_ZPABD_S001], N'')
);
PRINT N'02.05 PP_SapEcnSub 无主有子删除：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 02.06 物料按物料号去重：重复行先写入 Prep，再物理删除，保留最大 GUID
BEGIN TRY
    BEGIN TRAN;

    IF OBJECT_ID(N'[Sap_Data].[dbo].[PP_SapMaterial_Prep]', N'U') IS NULL
    BEGIN
        SELECT *
        INTO [Sap_Data].[dbo].[PP_SapMaterial_Prep]
        FROM [Sap_Data].[dbo].[PP_SapMaterial]
        WHERE 1 = 0;

        ALTER TABLE [Sap_Data].[dbo].[PP_SapMaterial_Prep] ALTER COLUMN [GUID] uniqueidentifier NOT NULL;
        ALTER TABLE [Sap_Data].[dbo].[PP_SapMaterial_Prep] ADD CONSTRAINT [PK_dbo.PP_SapMaterial_Prep] PRIMARY KEY ([GUID]);
    END;

    DECLARE @prep06 int = 0;
    DECLARE @del06 int = 0;

    INSERT INTO [Sap_Data].[dbo].[PP_SapMaterial_Prep]
    (
        [GUID], [D_SAP_ZCA1D_Z001], [D_SAP_ZCA1D_Z002], [D_SAP_ZCA1D_Z003], [D_SAP_ZCA1D_Z004],
        [D_SAP_ZCA1D_Z005], [D_SAP_ZCA1D_Z006], [D_SAP_ZCA1D_Z007], [D_SAP_ZCA1D_Z008], [D_SAP_ZCA1D_Z009],
        [D_SAP_ZCA1D_Z010], [D_SAP_ZCA1D_Z011], [D_SAP_ZCA1D_Z012], [D_SAP_ZCA1D_Z013], [D_SAP_ZCA1D_Z014],
        [D_SAP_ZCA1D_Z015], [D_SAP_ZCA1D_Z016], [D_SAP_ZCA1D_Z017], [D_SAP_ZCA1D_Z018], [D_SAP_ZCA1D_Z019],
        [D_SAP_ZCA1D_Z020], [D_SAP_ZCA1D_Z021], [D_SAP_ZCA1D_Z022], [D_SAP_ZCA1D_Z023], [D_SAP_ZCA1D_Z024],
        [D_SAP_ZCA1D_Z025], [D_SAP_ZCA1D_Z026], [D_SAP_ZCA1D_Z027], [D_SAP_ZCA1D_Z028], [D_SAP_ZCA1D_Z029],
        [D_SAP_ZCA1D_Z030], [D_SAP_ZCA1D_Z031], [D_SAP_ZCA1D_Z032], [D_SAP_ZCA1D_Z033], [D_SAP_ZCA1D_Z034],
        [Remark], [isDelete], [Creator], [CreateTime], [Modifier], [ModifyTime]
    )
    SELECT
        src.[GUID], src.[D_SAP_ZCA1D_Z001], src.[D_SAP_ZCA1D_Z002], src.[D_SAP_ZCA1D_Z003], src.[D_SAP_ZCA1D_Z004],
        src.[D_SAP_ZCA1D_Z005], src.[D_SAP_ZCA1D_Z006], src.[D_SAP_ZCA1D_Z007], src.[D_SAP_ZCA1D_Z008], src.[D_SAP_ZCA1D_Z009],
        src.[D_SAP_ZCA1D_Z010], src.[D_SAP_ZCA1D_Z011], src.[D_SAP_ZCA1D_Z012], src.[D_SAP_ZCA1D_Z013], src.[D_SAP_ZCA1D_Z014],
        src.[D_SAP_ZCA1D_Z015], src.[D_SAP_ZCA1D_Z016], src.[D_SAP_ZCA1D_Z017], src.[D_SAP_ZCA1D_Z018], src.[D_SAP_ZCA1D_Z019],
        src.[D_SAP_ZCA1D_Z020], src.[D_SAP_ZCA1D_Z021], src.[D_SAP_ZCA1D_Z022], src.[D_SAP_ZCA1D_Z023], src.[D_SAP_ZCA1D_Z024],
        src.[D_SAP_ZCA1D_Z025], src.[D_SAP_ZCA1D_Z026], src.[D_SAP_ZCA1D_Z027], src.[D_SAP_ZCA1D_Z028], src.[D_SAP_ZCA1D_Z029],
        src.[D_SAP_ZCA1D_Z030], src.[D_SAP_ZCA1D_Z031], src.[D_SAP_ZCA1D_Z032], src.[D_SAP_ZCA1D_Z033], src.[D_SAP_ZCA1D_Z034],
        src.[Remark], src.[isDelete], src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
    FROM [Sap_Data].[dbo].[PP_SapMaterial] AS src
    WHERE src.[GUID] NOT IN
    (
        SELECT MAX([GUID])
        FROM [Sap_Data].[dbo].[PP_SapMaterial]
        GROUP BY [D_SAP_ZCA1D_Z002]
    )
      AND NOT EXISTS
      (
          SELECT 1
          FROM [Sap_Data].[dbo].[PP_SapMaterial_Prep] AS prep
          WHERE prep.[GUID] = src.[GUID]
      );
    SET @prep06 = @@ROWCOUNT;

    DELETE dest
    FROM [Sap_Data].[dbo].[PP_SapMaterial] AS dest
    WHERE dest.[GUID] NOT IN
    (
        SELECT MAX([GUID])
        FROM [Sap_Data].[dbo].[PP_SapMaterial]
        GROUP BY [D_SAP_ZCA1D_Z002]
    );
    SET @del06 = @@ROWCOUNT;

    COMMIT;
    PRINT N'02.06 PP_SapMaterial 去重：Prep 写入 ' + CAST(@prep06 AS nvarchar(20)) + N' 行，删除 ' + CAST(@del06 AS nvarchar(20)) + N' 行';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO

-- 02.07 机种仕向按物料去重：重复行先写入 Prep，再物理删除，保留最大 GUID
BEGIN TRY
    BEGIN TRAN;

    IF OBJECT_ID(N'[Sap_Data].[dbo].[PP_SapModelDest_Prep]', N'U') IS NULL
    BEGIN
        SELECT *
        INTO [Sap_Data].[dbo].[PP_SapModelDest_Prep]
        FROM [Sap_Data].[dbo].[PP_SapModelDest]
        WHERE 1 = 0;

        ALTER TABLE [Sap_Data].[dbo].[PP_SapModelDest_Prep] ALTER COLUMN [GUID] uniqueidentifier NOT NULL;
        ALTER TABLE [Sap_Data].[dbo].[PP_SapModelDest_Prep] ADD CONSTRAINT [PK_dbo.PP_SapModelDest_Prep] PRIMARY KEY ([GUID]);
    END;

    DECLARE @prep07 int = 0;
    DECLARE @del07 int = 0;

    INSERT INTO [Sap_Data].[dbo].[PP_SapModelDest_Prep]
    (
        [GUID], [D_SAP_DEST_Z001], [D_SAP_DEST_Z002], [D_SAP_DEST_Z003],
        [Remark], [isDelete], [Creator], [CreateTime], [Modifier], [ModifyTime]
    )
    SELECT
        src.[GUID], src.[D_SAP_DEST_Z001], src.[D_SAP_DEST_Z002], src.[D_SAP_DEST_Z003],
        src.[Remark], src.[isDelete], src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
    FROM [Sap_Data].[dbo].[PP_SapModelDest] AS src
    WHERE src.[GUID] NOT IN
    (
        SELECT MAX([GUID])
        FROM [Sap_Data].[dbo].[PP_SapModelDest]
        GROUP BY [D_SAP_DEST_Z001]
    )
      AND NOT EXISTS
      (
          SELECT 1
          FROM [Sap_Data].[dbo].[PP_SapModelDest_Prep] AS prep
          WHERE prep.[GUID] = src.[GUID]
      );
    SET @prep07 = @@ROWCOUNT;

    DELETE dest
    FROM [Sap_Data].[dbo].[PP_SapModelDest] AS dest
    WHERE dest.[GUID] NOT IN
    (
        SELECT MAX([GUID])
        FROM [Sap_Data].[dbo].[PP_SapModelDest]
        GROUP BY [D_SAP_DEST_Z001]
    );
    SET @del07 = @@ROWCOUNT;

    COMMIT;
    PRINT N'02.07 PP_SapModelDest 去重：Prep 写入 ' + CAST(@prep07 AS nvarchar(20)) + N' 行，删除 ' + CAST(@del07 AS nvarchar(20)) + N' 行';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO

-- 02.08 PP_SapOrders 按订单号+物料号去重：重复行先写入 Prep，再物理删除，保留最大 GUID
BEGIN TRY
    BEGIN TRAN;

    IF OBJECT_ID(N'[Sap_Data].[dbo].[PP_SapOrders_Prep]', N'U') IS NULL
    BEGIN
        SELECT *
        INTO [Sap_Data].[dbo].[PP_SapOrders_Prep]
        FROM [Sap_Data].[dbo].[PP_SapOrders]
        WHERE 1 = 0;

        ALTER TABLE [Sap_Data].[dbo].[PP_SapOrders_Prep] ALTER COLUMN [GUID] uniqueidentifier NOT NULL;
        ALTER TABLE [Sap_Data].[dbo].[PP_SapOrders_Prep] ADD CONSTRAINT [PK_dbo.PP_SapOrders_Prep] PRIMARY KEY ([GUID]);
    END;

    DECLARE @prep08 int = 0;
    DECLARE @del08 int = 0;

    INSERT INTO [Sap_Data].[dbo].[PP_SapOrders_Prep]
    (
        [GUID], [D_SAP_COOIS_C001], [D_SAP_COOIS_C002], [D_SAP_COOIS_C003], [D_SAP_COOIS_C004],
        [D_SAP_COOIS_C005], [D_SAP_COOIS_C006], [D_SAP_COOIS_C007], [D_SAP_COOIS_C008], [D_SAP_COOIS_C009],
        [Remark], [isDelete], [Creator], [CreateTime], [Modifier], [ModifyTime]
    )
    SELECT
        src.[GUID], src.[D_SAP_COOIS_C001], src.[D_SAP_COOIS_C002], src.[D_SAP_COOIS_C003], src.[D_SAP_COOIS_C004],
        src.[D_SAP_COOIS_C005], src.[D_SAP_COOIS_C006], src.[D_SAP_COOIS_C007], src.[D_SAP_COOIS_C008], src.[D_SAP_COOIS_C009],
        src.[Remark], src.[isDelete], src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
    FROM [Sap_Data].[dbo].[PP_SapOrders] AS src
    INNER JOIN
    (
        SELECT [GUID], ROW_NUMBER() OVER
        (
            PARTITION BY ISNULL([D_SAP_COOIS_C002], N''), ISNULL([D_SAP_COOIS_C003], N'')
            ORDER BY [GUID] DESC
        ) AS rn
        FROM [Sap_Data].[dbo].[PP_SapOrders]
    ) AS dup ON dup.[GUID] = src.[GUID]
    WHERE dup.rn > 1
      AND NOT EXISTS
      (
          SELECT 1
          FROM [Sap_Data].[dbo].[PP_SapOrders_Prep] AS prep
          WHERE prep.[GUID] = src.[GUID]
      );
    SET @prep08 = @@ROWCOUNT;

    DELETE src
    FROM [Sap_Data].[dbo].[PP_SapOrders] AS src
    INNER JOIN
    (
        SELECT [GUID], ROW_NUMBER() OVER
        (
            PARTITION BY ISNULL([D_SAP_COOIS_C002], N''), ISNULL([D_SAP_COOIS_C003], N'')
            ORDER BY [GUID] DESC
        ) AS rn
        FROM [Sap_Data].[dbo].[PP_SapOrders]
    ) AS dup ON dup.[GUID] = src.[GUID]
    WHERE dup.rn > 1;
    SET @del08 = @@ROWCOUNT;

    COMMIT;
    PRINT N'02.08 PP_SapOrders 按订单号+物料号去重：Prep 写入 ' + CAST(@prep08 AS nvarchar(20)) + N' 行，删除 ' + CAST(@del08 AS nvarchar(20)) + N' 行';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO

-- 02.09 PP_SapOrderSerial 按工单+物料+序列号去重：重复行先写入 Prep，再物理删除，保留最大 GUID
BEGIN TRY
    BEGIN TRAN;

    IF OBJECT_ID(N'[Sap_Data].[dbo].[PP_SapOrderSerial_Prep]', N'U') IS NULL
    BEGIN
        SELECT *
        INTO [Sap_Data].[dbo].[PP_SapOrderSerial_Prep]
        FROM [Sap_Data].[dbo].[PP_SapOrderSerial]
        WHERE 1 = 0;

        ALTER TABLE [Sap_Data].[dbo].[PP_SapOrderSerial_Prep] ALTER COLUMN [GUID] uniqueidentifier NOT NULL;
        ALTER TABLE [Sap_Data].[dbo].[PP_SapOrderSerial_Prep] ADD CONSTRAINT [PK_dbo.PP_SapOrderSerial_Prep] PRIMARY KEY ([GUID]);
    END;

    DECLARE @prep09 int = 0;
    DECLARE @del09 int = 0;

    INSERT INTO [Sap_Data].[dbo].[PP_SapOrderSerial_Prep]
    (
        [GUID], [D_SAP_SER05_C001], [D_SAP_SER05_C002], [D_SAP_SER05_C003], [D_SAP_SER05_C004],
        [Remark], [isDelete], [Creator], [CreateTime], [Modifier], [ModifyTime]
    )
    SELECT
        src.[GUID], src.[D_SAP_SER05_C001], src.[D_SAP_SER05_C002], src.[D_SAP_SER05_C003], src.[D_SAP_SER05_C004],
        src.[Remark], src.[isDelete], src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
    FROM [Sap_Data].[dbo].[PP_SapOrderSerial] AS src
    INNER JOIN
    (
        SELECT [GUID], ROW_NUMBER() OVER
        (
            PARTITION BY
                ISNULL([D_SAP_SER05_C002], N''),
                ISNULL([D_SAP_SER05_C003], N''),
                ISNULL([D_SAP_SER05_C004], N'')
            ORDER BY [GUID] DESC
        ) AS rn
        FROM [Sap_Data].[dbo].[PP_SapOrderSerial]
    ) AS dup ON dup.[GUID] = src.[GUID]
    WHERE dup.rn > 1
      AND NOT EXISTS
      (
          SELECT 1
          FROM [Sap_Data].[dbo].[PP_SapOrderSerial_Prep] AS prep
          WHERE prep.[GUID] = src.[GUID]
      );
    SET @prep09 = @@ROWCOUNT;

    DELETE src
    FROM [Sap_Data].[dbo].[PP_SapOrderSerial] AS src
    INNER JOIN
    (
        SELECT [GUID], ROW_NUMBER() OVER
        (
            PARTITION BY
                ISNULL([D_SAP_SER05_C002], N''),
                ISNULL([D_SAP_SER05_C003], N''),
                ISNULL([D_SAP_SER05_C004], N'')
            ORDER BY [GUID] DESC
        ) AS rn
        FROM [Sap_Data].[dbo].[PP_SapOrderSerial]
    ) AS dup ON dup.[GUID] = src.[GUID]
    WHERE dup.rn > 1;
    SET @del09 = @@ROWCOUNT;

    COMMIT;
    PRINT N'02.09 PP_SapOrderSerial 按工单+物料+序列号去重：Prep 写入 ' + CAST(@prep09 AS nvarchar(20)) + N' 行，删除 ' + CAST(@del09 AS nvarchar(20)) + N' 行';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO

-- 02.10 PP_SapOrderSerial_TEMP 按工单+物料+序列号去重：重复行写入正式 Prep，备注 TEMP重复，再物理删除
BEGIN TRY
    BEGIN TRAN;

    IF OBJECT_ID(N'[Sap_Data].[dbo].[PP_SapOrderSerial_Prep]', N'U') IS NULL
    BEGIN
        SELECT *
        INTO [Sap_Data].[dbo].[PP_SapOrderSerial_Prep]
        FROM [Sap_Data].[dbo].[PP_SapOrderSerial]
        WHERE 1 = 0;

        ALTER TABLE [Sap_Data].[dbo].[PP_SapOrderSerial_Prep] ALTER COLUMN [GUID] uniqueidentifier NOT NULL;
        ALTER TABLE [Sap_Data].[dbo].[PP_SapOrderSerial_Prep] ADD CONSTRAINT [PK_dbo.PP_SapOrderSerial_Prep] PRIMARY KEY ([GUID]);
    END;

    DECLARE @prep10 int = 0;
    DECLARE @del10 int = 0;

    INSERT INTO [Sap_Data].[dbo].[PP_SapOrderSerial_Prep]
    (
        [GUID], [D_SAP_SER05_C001], [D_SAP_SER05_C002], [D_SAP_SER05_C003], [D_SAP_SER05_C004],
        [Remark], [isDelete], [Creator], [CreateTime], [Modifier], [ModifyTime]
    )
    SELECT
        src.[GUID], src.[D_SAP_SER05_C001], src.[D_SAP_SER05_C002], src.[D_SAP_SER05_C003], src.[D_SAP_SER05_C004],
        N'TEMP重复', src.[isDelete], src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
    FROM [Sap_Data].[dbo].[PP_SapOrderSerial_TEMP] AS src
    INNER JOIN
    (
        SELECT [GUID], ROW_NUMBER() OVER
        (
            PARTITION BY
                ISNULL([D_SAP_SER05_C002], N''),
                ISNULL([D_SAP_SER05_C003], N''),
                ISNULL([D_SAP_SER05_C004], N'')
            ORDER BY [GUID] DESC
        ) AS rn
        FROM [Sap_Data].[dbo].[PP_SapOrderSerial_TEMP]
    ) AS dup ON dup.[GUID] = src.[GUID]
    WHERE dup.rn > 1
      AND NOT EXISTS
      (
          SELECT 1
          FROM [Sap_Data].[dbo].[PP_SapOrderSerial_Prep] AS prep
          WHERE prep.[GUID] = src.[GUID]
      );
    SET @prep10 = @@ROWCOUNT;

    DELETE src
    FROM [Sap_Data].[dbo].[PP_SapOrderSerial_TEMP] AS src
    INNER JOIN
    (
        SELECT [GUID], ROW_NUMBER() OVER
        (
            PARTITION BY
                ISNULL([D_SAP_SER05_C002], N''),
                ISNULL([D_SAP_SER05_C003], N''),
                ISNULL([D_SAP_SER05_C004], N'')
            ORDER BY [GUID] DESC
        ) AS rn
        FROM [Sap_Data].[dbo].[PP_SapOrderSerial_TEMP]
    ) AS dup ON dup.[GUID] = src.[GUID]
    WHERE dup.rn > 1;
    SET @del10 = @@ROWCOUNT;

    COMMIT;
    PRINT N'02.10 PP_SapOrderSerial_TEMP 按工单+物料+序列号去重：Prep 写入 ' + CAST(@prep10 AS nvarchar(20)) + N' 行，删除 ' + CAST(@del10 AS nvarchar(20)) + N' 行';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO

-- 02.11 设变子件 TEMP 空旧物料、空新物料写成 0
UPDATE [Sap_Data].[dbo].[PP_SapEcnSub_TEMP]
SET [D_SAP_ZPABD_S004] = CASE WHEN ISNULL([D_SAP_ZPABD_S004], N'') = N'' THEN N'0' ELSE [D_SAP_ZPABD_S004] END,
    [D_SAP_ZPABD_S008] = CASE WHEN ISNULL([D_SAP_ZPABD_S008], N'') = N'' THEN N'0' ELSE [D_SAP_ZPABD_S008] END
WHERE ISNULL([D_SAP_ZPABD_S004], N'') = N''
   OR ISNULL([D_SAP_ZPABD_S008], N'') = N'';
PRINT N'02.11 PP_SapEcnSub_TEMP 空旧物料空新物料写成 0：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 02.12 源设变子件 TEMP 按 10 列去重：重复行写入正式 Prep，备注 TEMP重复，再物理删除
BEGIN TRY
    BEGIN TRAN;

    IF OBJECT_ID(N'[Sap_Data].[dbo].[PP_SapEcnSub_Prep]', N'U') IS NULL
    BEGIN
        SELECT *
        INTO [Sap_Data].[dbo].[PP_SapEcnSub_Prep]
        FROM [Sap_Data].[dbo].[PP_SapEcnSub]
        WHERE 1 = 0;

        ALTER TABLE [Sap_Data].[dbo].[PP_SapEcnSub_Prep] ALTER COLUMN [GUID] uniqueidentifier NOT NULL;
        ALTER TABLE [Sap_Data].[dbo].[PP_SapEcnSub_Prep] ADD CONSTRAINT [PK_dbo.PP_SapEcnSub_Prep] PRIMARY KEY ([GUID]);
    END;

    DECLARE @prep12 int = 0;
    DECLARE @del12 int = 0;

    INSERT INTO [Sap_Data].[dbo].[PP_SapEcnSub_Prep]
    (
        [GUID], [D_SAP_ZPABD_S001], [D_SAP_ZPABD_S002], [D_SAP_ZPABD_S003], [D_SAP_ZPABD_S004],
        [D_SAP_ZPABD_S005], [D_SAP_ZPABD_S006], [D_SAP_ZPABD_S007], [D_SAP_ZPABD_S008], [D_SAP_ZPABD_S009],
        [D_SAP_ZPABD_S010], [D_SAP_ZPABD_S011], [D_SAP_ZPABD_S012], [D_SAP_ZPABD_S013], [D_SAP_ZPABD_S014],
        [D_SAP_ZPABD_S015], [D_SAP_ZPABD_S016], [D_SAP_ZPABD_S017], [Remark], [isDelete],
        [Creator], [CreateTime], [Modifier], [ModifyTime]
    )
    SELECT
        src.[GUID], src.[D_SAP_ZPABD_S001], src.[D_SAP_ZPABD_S002], src.[D_SAP_ZPABD_S003], src.[D_SAP_ZPABD_S004],
        src.[D_SAP_ZPABD_S005], src.[D_SAP_ZPABD_S006], src.[D_SAP_ZPABD_S007], src.[D_SAP_ZPABD_S008], src.[D_SAP_ZPABD_S009],
        src.[D_SAP_ZPABD_S010], src.[D_SAP_ZPABD_S011], src.[D_SAP_ZPABD_S012], src.[D_SAP_ZPABD_S013], src.[D_SAP_ZPABD_S014],
        src.[D_SAP_ZPABD_S015], src.[D_SAP_ZPABD_S016], src.[D_SAP_ZPABD_S017], N'TEMP重复', src.[isDelete],
        src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
    FROM [Sap_Data].[dbo].[PP_SapEcnSub_TEMP] AS src
    INNER JOIN
    (
        SELECT [GUID], ROW_NUMBER() OVER
        (
            PARTITION BY
                ISNULL([D_SAP_ZPABD_S001], N''),
                ISNULL([D_SAP_ZPABD_S002], N''),
                ISNULL([D_SAP_ZPABD_S003], N''),
                ISNULL([D_SAP_ZPABD_S004], N''),
                [D_SAP_ZPABD_S006],
                ISNULL([D_SAP_ZPABD_S007], N''),
                ISNULL([D_SAP_ZPABD_S008], N''),
                [D_SAP_ZPABD_S010],
                ISNULL([D_SAP_ZPABD_S011], N''),
                ISNULL([D_SAP_ZPABD_S012], N'')
            ORDER BY [GUID] DESC
        ) AS rn
        FROM [Sap_Data].[dbo].[PP_SapEcnSub_TEMP]
    ) AS dup ON dup.[GUID] = src.[GUID]
    WHERE dup.rn > 1
      AND NOT EXISTS
      (
          SELECT 1
          FROM [Sap_Data].[dbo].[PP_SapEcnSub_Prep] AS prep
          WHERE prep.[GUID] = src.[GUID]
      );
    SET @prep12 = @@ROWCOUNT;

    DELETE src
    FROM [Sap_Data].[dbo].[PP_SapEcnSub_TEMP] AS src
    INNER JOIN
    (
        SELECT [GUID], ROW_NUMBER() OVER
        (
            PARTITION BY
                ISNULL([D_SAP_ZPABD_S001], N''),
                ISNULL([D_SAP_ZPABD_S002], N''),
                ISNULL([D_SAP_ZPABD_S003], N''),
                ISNULL([D_SAP_ZPABD_S004], N''),
                [D_SAP_ZPABD_S006],
                ISNULL([D_SAP_ZPABD_S007], N''),
                ISNULL([D_SAP_ZPABD_S008], N''),
                [D_SAP_ZPABD_S010],
                ISNULL([D_SAP_ZPABD_S011], N''),
                ISNULL([D_SAP_ZPABD_S012], N'')
            ORDER BY [GUID] DESC
        ) AS rn
        FROM [Sap_Data].[dbo].[PP_SapEcnSub_TEMP]
    ) AS dup ON dup.[GUID] = src.[GUID]
    WHERE dup.rn > 1;
    SET @del12 = @@ROWCOUNT;

    COMMIT;
    PRINT N'02.12 PP_SapEcnSub_TEMP 按 10 列去重：Prep 写入 ' + CAST(@prep12 AS nvarchar(20)) + N' 行，删除 ' + CAST(@del12 AS nvarchar(20)) + N' 行';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO

-- 02.13 设变 TEMP 按设变号去重：重复行写入正式 Prep，备注 TEMP重复，再物理删除
BEGIN TRY
    BEGIN TRAN;

    IF OBJECT_ID(N'[Sap_Data].[dbo].[PP_SapEcn_Prep]', N'U') IS NULL
    BEGIN
        SELECT *
        INTO [Sap_Data].[dbo].[PP_SapEcn_Prep]
        FROM [Sap_Data].[dbo].[PP_SapEcn]
        WHERE 1 = 0;

        ALTER TABLE [Sap_Data].[dbo].[PP_SapEcn_Prep] ALTER COLUMN [GUID] uniqueidentifier NOT NULL;
        ALTER TABLE [Sap_Data].[dbo].[PP_SapEcn_Prep] ADD CONSTRAINT [PK_dbo.PP_SapEcn_Prep] PRIMARY KEY ([GUID]);
    END;

    DECLARE @prep13 int = 0;
    DECLARE @del13 int = 0;

    INSERT INTO [Sap_Data].[dbo].[PP_SapEcn_Prep]
    (
        [GUID], [D_SAP_ZPABD_Z001], [D_SAP_ZPABD_Z002], [D_SAP_ZPABD_Z003], [D_SAP_ZPABD_Z004],
        [D_SAP_ZPABD_Z005], [D_SAP_ZPABD_Z006], [D_SAP_ZPABD_Z007], [D_SAP_ZPABD_Z008], [D_SAP_ZPABD_Z009],
        [D_SAP_ZPABD_Z010], [D_SAP_ZPABD_Z011], [D_SAP_ZPABD_Z012], [D_SAP_ZPABD_Z013], [D_SAP_ZPABD_Z014],
        [D_SAP_ZPABD_Z015], [D_SAP_ZPABD_Z016], [D_SAP_ZPABD_Z017], [D_SAP_ZPABD_Z018], [D_SAP_ZPABD_Z019],
        [D_SAP_ZPABD_Z020], [D_SAP_ZPABD_Z021], [D_SAP_ZPABD_Z022], [D_SAP_ZPABD_Z023], [D_SAP_ZPABD_Z024],
        [D_SAP_ZPABD_Z025], [D_SAP_ZPABD_Z026], [D_SAP_ZPABD_Z027], [Remark], [isDelete],
        [Creator], [CreateTime], [Modifier], [ModifyTime]
    )
    SELECT
        src.[GUID], src.[D_SAP_ZPABD_Z001], src.[D_SAP_ZPABD_Z002], src.[D_SAP_ZPABD_Z003], src.[D_SAP_ZPABD_Z004],
        src.[D_SAP_ZPABD_Z005], src.[D_SAP_ZPABD_Z006], src.[D_SAP_ZPABD_Z007], src.[D_SAP_ZPABD_Z008], src.[D_SAP_ZPABD_Z009],
        src.[D_SAP_ZPABD_Z010], src.[D_SAP_ZPABD_Z011], src.[D_SAP_ZPABD_Z012], src.[D_SAP_ZPABD_Z013], src.[D_SAP_ZPABD_Z014],
        src.[D_SAP_ZPABD_Z015], src.[D_SAP_ZPABD_Z016], src.[D_SAP_ZPABD_Z017], src.[D_SAP_ZPABD_Z018], src.[D_SAP_ZPABD_Z019],
        src.[D_SAP_ZPABD_Z020], src.[D_SAP_ZPABD_Z021], src.[D_SAP_ZPABD_Z022], src.[D_SAP_ZPABD_Z023], src.[D_SAP_ZPABD_Z024],
        src.[D_SAP_ZPABD_Z025], src.[D_SAP_ZPABD_Z026], src.[D_SAP_ZPABD_Z027], N'TEMP重复', src.[isDelete],
        src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
    FROM [Sap_Data].[dbo].[PP_SapEcn_TEMP] AS src
    WHERE src.[GUID] NOT IN
    (
        SELECT MAX([GUID])
        FROM [Sap_Data].[dbo].[PP_SapEcn_TEMP]
        GROUP BY [D_SAP_ZPABD_Z001]
    )
      AND NOT EXISTS
      (
          SELECT 1
          FROM [Sap_Data].[dbo].[PP_SapEcn_Prep] AS prep
          WHERE prep.[GUID] = src.[GUID]
      );
    SET @prep13 = @@ROWCOUNT;

    DELETE dest
    FROM [Sap_Data].[dbo].[PP_SapEcn_TEMP] AS dest
    WHERE dest.[GUID] NOT IN
    (
        SELECT MAX([GUID])
        FROM [Sap_Data].[dbo].[PP_SapEcn_TEMP]
        GROUP BY [D_SAP_ZPABD_Z001]
    );
    SET @del13 = @@ROWCOUNT;

    COMMIT;
    PRINT N'02.13 PP_SapEcn_TEMP 去重：Prep 写入 ' + CAST(@prep13 AS nvarchar(20)) + N' 行，删除 ' + CAST(@del13 AS nvarchar(20)) + N' 行';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO

-- 02.14 有主设变 TEMP、无子设变 TEMP：删除主设变 TEMP
DELETE h
FROM [Sap_Data].[dbo].[PP_SapEcn_TEMP] AS h
WHERE NOT EXISTS
(
    SELECT 1
    FROM [Sap_Data].[dbo].[PP_SapEcnSub_TEMP] AS s
    WHERE ISNULL(s.[D_SAP_ZPABD_S001], N'') = ISNULL(h.[D_SAP_ZPABD_Z001], N'')
);
PRINT N'02.14 PP_SapEcn_TEMP 有主无子删除：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 02.15 无主设变 TEMP、有子设变 TEMP：删除子设变 TEMP
DELETE s
FROM [Sap_Data].[dbo].[PP_SapEcnSub_TEMP] AS s
WHERE NOT EXISTS
(
    SELECT 1
    FROM [Sap_Data].[dbo].[PP_SapEcn_TEMP] AS h
    WHERE ISNULL(h.[D_SAP_ZPABD_Z001], N'') = ISNULL(s.[D_SAP_ZPABD_S001], N'')
);
PRINT N'02.15 PP_SapEcnSub_TEMP 无主有子删除：' + CAST(@@ROWCOUNT AS nvarchar(20)) + N' 行';
GO

-- 02.16 物料 TEMP 按物料号去重：重复行写入正式 Prep，备注 TEMP重复，再物理删除
BEGIN TRY
    BEGIN TRAN;

    IF OBJECT_ID(N'[Sap_Data].[dbo].[PP_SapMaterial_Prep]', N'U') IS NULL
    BEGIN
        SELECT *
        INTO [Sap_Data].[dbo].[PP_SapMaterial_Prep]
        FROM [Sap_Data].[dbo].[PP_SapMaterial]
        WHERE 1 = 0;

        ALTER TABLE [Sap_Data].[dbo].[PP_SapMaterial_Prep] ALTER COLUMN [GUID] uniqueidentifier NOT NULL;
        ALTER TABLE [Sap_Data].[dbo].[PP_SapMaterial_Prep] ADD CONSTRAINT [PK_dbo.PP_SapMaterial_Prep] PRIMARY KEY ([GUID]);
    END;

    DECLARE @prep16 int = 0;
    DECLARE @del16 int = 0;

    INSERT INTO [Sap_Data].[dbo].[PP_SapMaterial_Prep]
    (
        [GUID], [D_SAP_ZCA1D_Z001], [D_SAP_ZCA1D_Z002], [D_SAP_ZCA1D_Z003], [D_SAP_ZCA1D_Z004],
        [D_SAP_ZCA1D_Z005], [D_SAP_ZCA1D_Z006], [D_SAP_ZCA1D_Z007], [D_SAP_ZCA1D_Z008], [D_SAP_ZCA1D_Z009],
        [D_SAP_ZCA1D_Z010], [D_SAP_ZCA1D_Z011], [D_SAP_ZCA1D_Z012], [D_SAP_ZCA1D_Z013], [D_SAP_ZCA1D_Z014],
        [D_SAP_ZCA1D_Z015], [D_SAP_ZCA1D_Z016], [D_SAP_ZCA1D_Z017], [D_SAP_ZCA1D_Z018], [D_SAP_ZCA1D_Z019],
        [D_SAP_ZCA1D_Z020], [D_SAP_ZCA1D_Z021], [D_SAP_ZCA1D_Z022], [D_SAP_ZCA1D_Z023], [D_SAP_ZCA1D_Z024],
        [D_SAP_ZCA1D_Z025], [D_SAP_ZCA1D_Z026], [D_SAP_ZCA1D_Z027], [D_SAP_ZCA1D_Z028], [D_SAP_ZCA1D_Z029],
        [D_SAP_ZCA1D_Z030], [D_SAP_ZCA1D_Z031], [D_SAP_ZCA1D_Z032], [D_SAP_ZCA1D_Z033], [D_SAP_ZCA1D_Z034],
        [Remark], [isDelete], [Creator], [CreateTime], [Modifier], [ModifyTime]
    )
    SELECT
        src.[GUID], src.[D_SAP_ZCA1D_Z001], src.[D_SAP_ZCA1D_Z002], src.[D_SAP_ZCA1D_Z003], src.[D_SAP_ZCA1D_Z004],
        src.[D_SAP_ZCA1D_Z005], src.[D_SAP_ZCA1D_Z006], src.[D_SAP_ZCA1D_Z007], src.[D_SAP_ZCA1D_Z008], src.[D_SAP_ZCA1D_Z009],
        src.[D_SAP_ZCA1D_Z010], src.[D_SAP_ZCA1D_Z011], src.[D_SAP_ZCA1D_Z012], src.[D_SAP_ZCA1D_Z013], src.[D_SAP_ZCA1D_Z014],
        src.[D_SAP_ZCA1D_Z015], src.[D_SAP_ZCA1D_Z016], src.[D_SAP_ZCA1D_Z017], src.[D_SAP_ZCA1D_Z018], src.[D_SAP_ZCA1D_Z019],
        src.[D_SAP_ZCA1D_Z020], src.[D_SAP_ZCA1D_Z021], src.[D_SAP_ZCA1D_Z022], src.[D_SAP_ZCA1D_Z023], src.[D_SAP_ZCA1D_Z024],
        src.[D_SAP_ZCA1D_Z025], src.[D_SAP_ZCA1D_Z026], src.[D_SAP_ZCA1D_Z027], src.[D_SAP_ZCA1D_Z028], src.[D_SAP_ZCA1D_Z029],
        src.[D_SAP_ZCA1D_Z030], src.[D_SAP_ZCA1D_Z031], src.[D_SAP_ZCA1D_Z032], src.[D_SAP_ZCA1D_Z033], src.[D_SAP_ZCA1D_Z034],
        N'TEMP重复', src.[isDelete], src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
    FROM [Sap_Data].[dbo].[PP_SapMaterial_TEMP] AS src
    WHERE src.[GUID] NOT IN
    (
        SELECT MAX([GUID])
        FROM [Sap_Data].[dbo].[PP_SapMaterial_TEMP]
        GROUP BY [D_SAP_ZCA1D_Z002]
    )
      AND NOT EXISTS
      (
          SELECT 1
          FROM [Sap_Data].[dbo].[PP_SapMaterial_Prep] AS prep
          WHERE prep.[GUID] = src.[GUID]
      );
    SET @prep16 = @@ROWCOUNT;

    DELETE dest
    FROM [Sap_Data].[dbo].[PP_SapMaterial_TEMP] AS dest
    WHERE dest.[GUID] NOT IN
    (
        SELECT MAX([GUID])
        FROM [Sap_Data].[dbo].[PP_SapMaterial_TEMP]
        GROUP BY [D_SAP_ZCA1D_Z002]
    );
    SET @del16 = @@ROWCOUNT;

    COMMIT;
    PRINT N'02.16 PP_SapMaterial_TEMP 去重：Prep 写入 ' + CAST(@prep16 AS nvarchar(20)) + N' 行，删除 ' + CAST(@del16 AS nvarchar(20)) + N' 行';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO

-- 02.17 PP_SapOrders_TEMP 按订单号+物料号去重：重复行写入正式 Prep，备注 TEMP重复，再物理删除
BEGIN TRY
    BEGIN TRAN;

    IF OBJECT_ID(N'[Sap_Data].[dbo].[PP_SapOrders_Prep]', N'U') IS NULL
    BEGIN
        SELECT *
        INTO [Sap_Data].[dbo].[PP_SapOrders_Prep]
        FROM [Sap_Data].[dbo].[PP_SapOrders]
        WHERE 1 = 0;

        ALTER TABLE [Sap_Data].[dbo].[PP_SapOrders_Prep] ALTER COLUMN [GUID] uniqueidentifier NOT NULL;
        ALTER TABLE [Sap_Data].[dbo].[PP_SapOrders_Prep] ADD CONSTRAINT [PK_dbo.PP_SapOrders_Prep] PRIMARY KEY ([GUID]);
    END;

    DECLARE @prep17 int = 0;
    DECLARE @del17 int = 0;

    INSERT INTO [Sap_Data].[dbo].[PP_SapOrders_Prep]
    (
        [GUID], [D_SAP_COOIS_C001], [D_SAP_COOIS_C002], [D_SAP_COOIS_C003], [D_SAP_COOIS_C004],
        [D_SAP_COOIS_C005], [D_SAP_COOIS_C006], [D_SAP_COOIS_C007], [D_SAP_COOIS_C008], [D_SAP_COOIS_C009],
        [Remark], [isDelete], [Creator], [CreateTime], [Modifier], [ModifyTime]
    )
    SELECT
        src.[GUID], src.[D_SAP_COOIS_C001], src.[D_SAP_COOIS_C002], src.[D_SAP_COOIS_C003], src.[D_SAP_COOIS_C004],
        src.[D_SAP_COOIS_C005], src.[D_SAP_COOIS_C006], src.[D_SAP_COOIS_C007], src.[D_SAP_COOIS_C008], src.[D_SAP_COOIS_C009],
        N'TEMP重复', src.[isDelete], src.[Creator], src.[CreateTime], src.[Modifier], src.[ModifyTime]
    FROM [Sap_Data].[dbo].[PP_SapOrders_TEMP] AS src
    INNER JOIN
    (
        SELECT [GUID], ROW_NUMBER() OVER
        (
            PARTITION BY ISNULL([D_SAP_COOIS_C002], N''), ISNULL([D_SAP_COOIS_C003], N'')
            ORDER BY [GUID] DESC
        ) AS rn
        FROM [Sap_Data].[dbo].[PP_SapOrders_TEMP]
    ) AS dup ON dup.[GUID] = src.[GUID]
    WHERE dup.rn > 1
      AND NOT EXISTS
      (
          SELECT 1
          FROM [Sap_Data].[dbo].[PP_SapOrders_Prep] AS prep
          WHERE prep.[GUID] = src.[GUID]
      );
    SET @prep17 = @@ROWCOUNT;

    DELETE src
    FROM [Sap_Data].[dbo].[PP_SapOrders_TEMP] AS src
    INNER JOIN
    (
        SELECT [GUID], ROW_NUMBER() OVER
        (
            PARTITION BY ISNULL([D_SAP_COOIS_C002], N''), ISNULL([D_SAP_COOIS_C003], N'')
            ORDER BY [GUID] DESC
        ) AS rn
        FROM [Sap_Data].[dbo].[PP_SapOrders_TEMP]
    ) AS dup ON dup.[GUID] = src.[GUID]
    WHERE dup.rn > 1;
    SET @del17 = @@ROWCOUNT;

    COMMIT;
    PRINT N'02.17 PP_SapOrders_TEMP 按订单号+物料号去重：Prep 写入 ' + CAST(@prep17 AS nvarchar(20)) + N' 行，删除 ' + CAST(@del17 AS nvarchar(20)) + N' 行';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK;
    THROW;
END CATCH;
GO
