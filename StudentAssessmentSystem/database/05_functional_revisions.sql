-- Existing database migration. Explicitly select the intended database (-d).
-- Back up first; close app and keep other users out while migrating.
-- Does NOT create/delete a database or delete records. Safe to rerun.
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF DB_NAME() IN ('master','model','msdb','tempdb')
    THROW 50001, 'Select an existing application database.', 1;
IF OBJECT_ID(N'dbo.Users',N'U') IS NULL OR OBJECT_ID(N'dbo.Students',N'U') IS NULL
    OR OBJECT_ID(N'dbo.Questions',N'U') IS NULL OR OBJECT_ID(N'dbo.Topics',N'U') IS NULL
    OR OBJECT_ID(N'dbo.Subjects',N'U') IS NULL
    THROW 50002, 'Required application tables not found.', 1;

BEGIN TRY
    BEGIN TRANSACTION;
    IF COL_LENGTH('dbo.Teachers','EmployeeNo') IS NULL
        ALTER TABLE dbo.Teachers ADD EmployeeNo NVARCHAR(20) NULL;
    IF COL_LENGTH('dbo.Teachers','Email') IS NULL
        ALTER TABLE dbo.Teachers ADD Email NVARCHAR(100) NULL;
    IF COL_LENGTH('dbo.Teachers','ContactNo') IS NULL
        ALTER TABLE dbo.Teachers ADD ContactNo NVARCHAR(20) NULL;

    IF COL_LENGTH('dbo.Users','FirstName') IS NULL
        ALTER TABLE dbo.Users ADD FirstName NVARCHAR(50) NULL;
    IF COL_LENGTH('dbo.Users','LastName') IS NULL
        ALTER TABLE dbo.Users ADD LastName NVARCHAR(50) NULL;
    IF COL_LENGTH('dbo.Users','MiddleInitial') IS NULL
        ALTER TABLE dbo.Users ADD MiddleInitial NVARCHAR(1) NULL;

    IF COL_LENGTH('dbo.Students','MiddleInitial') IS NULL
    BEGIN
        ALTER TABLE dbo.Students ADD MiddleInitial NVARCHAR(1) NULL;
        EXEC(N'UPDATE dbo.Students SET MiddleInitial=UPPER(LEFT(LTRIM(MiddleName),1))
            WHERE LEN(LTRIM(RTRIM(MiddleName))) > 0;');
    END;

    -- Authoritative components are already stored for linked students.
    -- Never guess compound surnames, titles, or middle names of legacy staff.
    -- FullName is retained verbatim; legacy accounts remain usable.
    EXEC(N'UPDATE u SET FirstName=st.FirstName, LastName=st.LastName, MiddleInitial=st.MiddleInitial
        FROM dbo.Users u JOIN dbo.Students st ON st.UserId=u.UserId
        WHERE u.FirstName IS NULL AND u.LastName IS NULL;');

    IF OBJECT_ID(N'dbo.StudentNumberSequence',N'SO') IS NULL
        EXEC(N'CREATE SEQUENCE dbo.StudentNumberSequence AS BIGINT
            START WITH 1 INCREMENT BY 1 MINVALUE 1 MAXVALUE 9999999999 NO CYCLE CACHE 20;');

    -- Backfill direct subject identity from every existing topic.
    IF COL_LENGTH('dbo.Questions','SubjectId') IS NULL
        ALTER TABLE dbo.Questions ADD SubjectId INT NULL;
    EXEC(N'UPDATE q SET q.SubjectId=t.SubjectId FROM dbo.Questions q
        JOIN dbo.Topics t ON t.TopicId=q.TopicId WHERE q.SubjectId IS NULL;
        IF EXISTS (SELECT 1 FROM dbo.Questions WHERE SubjectId IS NULL)
            THROW 50003, ''Cannot determine a subject for all questions; migration stopped.'', 1;');
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.Questions')
        AND name=N'SubjectId' AND is_nullable=1)
        EXEC(N'ALTER TABLE dbo.Questions ALTER COLUMN SubjectId INT NOT NULL;');
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.Questions')
        AND name=N'TopicId' AND is_nullable=0)
        ALTER TABLE dbo.Questions ALTER COLUMN TopicId INT NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id=OBJECT_ID(N'dbo.Questions')
        AND name=N'FK_Questions_Subject')
        EXEC(N'ALTER TABLE dbo.Questions WITH CHECK ADD CONSTRAINT FK_Questions_Subject
            FOREIGN KEY (SubjectId) REFERENCES dbo.Subjects(SubjectId);');
    IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE parent_object_id=OBJECT_ID(N'dbo.Topics')
        AND name=N'UQ_Topics_TopicSubject')
        ALTER TABLE dbo.Topics ADD CONSTRAINT UQ_Topics_TopicSubject UNIQUE (TopicId,SubjectId);
    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id=OBJECT_ID(N'dbo.Questions')
        AND name=N'FK_Questions_TopicSubject')
        EXEC(N'ALTER TABLE dbo.Questions WITH CHECK ADD CONSTRAINT FK_Questions_TopicSubject
            FOREIGN KEY (TopicId,SubjectId) REFERENCES dbo.Topics(TopicId,SubjectId);');
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.Questions') AND name=N'IX_Questions_Subject')
        EXEC(N'CREATE INDEX IX_Questions_Subject ON dbo.Questions(SubjectId);');

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
SELECT DB_NAME() AS MigratedDatabase, 'Migration completed successfully' AS Status;
EXEC(N'SELECT COUNT(*) AS LegacyAccountsNeedingNameReview FROM dbo.Users
   WHERE FirstName IS NULL OR LastName IS NULL;
   SELECT COUNT(*) AS QuestionsWithDirectSubject FROM dbo.Questions WHERE SubjectId IS NOT NULL;');
