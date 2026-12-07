
-- Student Assessment System
-- 03_checks.sql

USE AssessmentDB;
GO

-- 1. Verify database records

SELECT
    (SELECT COUNT(*) FROM Users) AS Users,
    (SELECT COUNT(*) FROM Students) AS Students,
    (SELECT COUNT(*) FROM Teachers) AS Teachers,
    (SELECT COUNT(*) FROM Questions) AS Questions,
    (SELECT COUNT(*) FROM QuestionChoices) AS Choices,
    (SELECT COUNT(*) FROM TestResults) AS Results,
    (SELECT COUNT(*) FROM StudentAnswers) AS Answers;

-- 2. Students per section and score range

SELECT
    sec.SectionName,
    COUNT(*) AS Students,
    MIN(tr.Percentage) AS Lowest,
    MAX(tr.Percentage) AS Highest,
    AVG(tr.Percentage) AS Average
FROM TestResults tr
JOIN TestInstances ti
    ON ti.InstanceId = tr.InstanceId
JOIN Sections sec
    ON sec.SectionId = ti.SectionId
GROUP BY sec.SectionName;

-- 3. Difficulty (P) and discrimination (D)

;WITH S AS (
    SELECT
        tr.ResultId,
        tr.StudentId,
        tr.RawScore,
        ROW_NUMBER() OVER (
            ORDER BY tr.RawScore DESC, tr.StudentId ASC
        ) AS rk,
        COUNT(*) OVER () AS N
    FROM TestResults tr
),
G AS (
    SELECT
        ResultId,
        CASE
            WHEN rk <= CAST(ROUND(0.27 * N, 0) AS INT)
                THEN 'U'
            WHEN rk > N - CAST(ROUND(0.27 * N, 0) AS INT)
                THEN 'L'
        END AS Grp
    FROM S
)
SELECT
    a.QuestionId,
    AVG(CAST(a.IsCorrect AS FLOAT)) AS P,
    AVG(
        CASE WHEN g.Grp = 'U'
        THEN CAST(a.IsCorrect AS FLOAT) END
    )
    -
    AVG(
        CASE WHEN g.Grp = 'L'
        THEN CAST(a.IsCorrect AS FLOAT) END
    ) AS D
FROM StudentAnswers a
JOIN G g ON g.ResultId = a.ResultId
GROUP BY a.QuestionId
ORDER BY a.QuestionId;
GO
