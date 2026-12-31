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
