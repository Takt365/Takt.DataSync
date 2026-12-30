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
