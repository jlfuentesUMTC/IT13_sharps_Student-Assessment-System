/* Safe, non-destructive migration for the professor feedback requirements.
   Run once against an existing AssessmentDB after taking a verified backup. */

IF COL_LENGTH('dbo.Teachers', 'EmployeeNo') IS NULL
    ALTER TABLE dbo.Teachers ADD EmployeeNo NVARCHAR(20) NULL;

IF COL_LENGTH('dbo.Teachers', 'Email') IS NULL
    ALTER TABLE dbo.Teachers ADD Email NVARCHAR(100) NULL;

IF COL_LENGTH('dbo.Teachers', 'ContactNo') IS NULL
    ALTER TABLE dbo.Teachers ADD ContactNo NVARCHAR(20) NULL;
