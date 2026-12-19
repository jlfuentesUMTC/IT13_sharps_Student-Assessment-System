-- Student Assessment System
-- 03_checks.sql
-- Database and statistical verification

-- Connect explicitly to the desired database before running these read-only checks.

SET NOCOUNT ON;

-- =====================================================
-- 1. DATABASE RECORD COUNTS
-- =====================================================

SELECT
    (SELECT COUNT(*) FROM Users) AS Users,
    (SELECT COUNT(*) FROM Students) AS Students,
    (SELECT COUNT(*) FROM Teachers) AS Teachers,
    (SELECT COUNT(*) FROM Questions) AS Questions,
    (SELECT COUNT(*) FROM QuestionChoices) AS Choices,
    (SELECT COUNT(*) FROM Tests) AS Tests,
    (SELECT COUNT(*) FROM TestInstances) AS TestInstances,
    (SELECT COUNT(*) FROM TestResults) AS Results,
    (SELECT COUNT(*) FROM StudentAnswers) AS Answers;

-- =====================================================
-- 2. STUDENTS PER TEST AND SECTION
-- =====================================================

SELECT
    t.Title,
    sec.SectionName,
    COUNT(DISTINCT tr.StudentId) AS Students,
    MIN(tr.Percentage) AS Lowest,
    MAX(tr.Percentage) AS Highest,
    AVG(tr.Percentage) AS Average,
    CASE
        WHEN COUNT(DISTINCT tr.StudentId) < 30
            THEN 'Insufficient sample size'
        ELSE 'Reliable sample size'
    END AS SampleStatus
FROM TestResults tr
JOIN TestInstances ti
    ON ti.InstanceId = tr.InstanceId
JOIN Tests t
    ON t.TestId = ti.TestId
JOIN Sections sec
    ON sec.SectionId = ti.SectionId
GROUP BY t.Title, sec.SectionName
ORDER BY t.Title, sec.SectionName;

-- =====================================================
-- 3. DIFFICULTY (P) AND DISCRIMINATION (D)
-- =====================================================

DECLARE @TestId INT;
DECLARE @SectionId INT = NULL;

-- NULL = All Sections
-- Set @SectionId to a specific section when needed.

SELECT @TestId = TestId
FROM Tests
WHERE Title = 'Midterm Exam - C# Fundamentals';

;WITH S AS (
    SELECT
        tr.ResultId,
        tr.StudentId,
        tr.RawScore,
        ROW_NUMBER() OVER (
            ORDER BY tr.RawScore DESC,
                     tr.StudentId ASC,
                     tr.ResultId ASC
        ) AS rk,
        COUNT(*) OVER () AS N
    FROM TestResults tr
    JOIN TestInstances ti
        ON ti.InstanceId = tr.InstanceId
    WHERE ti.TestId = @TestId
      AND (
          @SectionId IS NULL
          OR ti.SectionId = @SectionId
      )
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
),
ItemStats AS (
    SELECT
        tq.DisplayOrder AS QuestionNo,
        a.QuestionId,
        COUNT(*) AS Responses,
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
    JOIN G g
        ON g.ResultId = a.ResultId
    JOIN TestQuestions tq
        ON tq.QuestionId = a.QuestionId
        AND tq.TestId = @TestId
    GROUP BY tq.DisplayOrder, a.QuestionId
)
SELECT
    QuestionNo,
    QuestionId,
    Responses,
    CAST(P AS DECIMAL(6,3)) AS P,
    CASE
        WHEN P > 0.75 THEN 'Easy'
        WHEN P >= 0.25 THEN 'Average'
        ELSE 'Difficult'
    END AS Difficulty,
    CAST(D AS DECIMAL(6,3)) AS D,
    CASE
        WHEN D IS NULL THEN 'No data'
        WHEN D >= 0.40 THEN 'Very Good'
        WHEN D >= 0.30 THEN 'Good'
        WHEN D >= 0.20 THEN 'Marginal'
        ELSE 'Poor'
    END AS Interpretation,
    CASE
        WHEN D IS NULL THEN 'No data'
        WHEN D >= 0.30 THEN '-'
        WHEN D >= 0.20 THEN 'Revise'
        ELSE 'Discard'
    END AS Flag
FROM ItemStats
ORDER BY QuestionNo;

-- =====================================================
-- 4. LIVE DEMO QUIZ CONFIGURATION
-- =====================================================

SELECT
    t.TestId,
    ti.InstanceId,
    t.Title,
    s.SectionName,
    t.DurationMinutes,
    t.PassingScore,
    ti.StartTime,
    ti.EndTime,
    ti.Status,
    COUNT(tq.QuestionId) AS TotalQuestions,
    SUM(tq.Points) AS TotalPoints
FROM Tests t
JOIN TestInstances ti
    ON ti.TestId = t.TestId
JOIN Sections s
    ON s.SectionId = ti.SectionId
JOIN TestQuestions tq
    ON tq.TestId = t.TestId
WHERE t.Title = 'Quiz - Live Demo'
GROUP BY
    t.TestId,
    ti.InstanceId,
    t.Title,
    s.SectionName,
    t.DurationMinutes,
    t.PassingScore,
    ti.StartTime,
    ti.EndTime,
    ti.Status;

-- =====================================================
-- 5. LIVE DEMO SUBMISSION RESULTS
-- =====================================================

SELECT
    tr.ResultId,
    t.Title,
    st.StudentNumber,
    st.FirstName,
    st.LastName,
    tr.RawScore,
    tr.TotalPoints,
    tr.Percentage,
    tr.LetterGrade,
    tr.Passed,
    tr.StartedAt,
    tr.SubmittedAt,
    DATEDIFF(
        SECOND,
        tr.StartedAt,
        tr.SubmittedAt
    ) AS TimeSpentSeconds
FROM TestResults tr
JOIN TestInstances ti
    ON tr.InstanceId = ti.InstanceId
JOIN Tests t
    ON ti.TestId = t.TestId
JOIN Students st
    ON tr.StudentId = st.StudentId
WHERE t.Title = 'Quiz - Live Demo';

-- =====================================================
-- 6. LIVE DEMO STUDENT ANSWERS
-- =====================================================

SELECT
    sa.AnswerId,
    sa.ResultId,
    st.StudentNumber,
    tq.DisplayOrder AS QuestionNo,
    q.QuestionText,
    qc.ChoiceText AS SelectedAnswer,
    sa.IsCorrect,
    sa.PointsEarned
FROM StudentAnswers sa
JOIN TestResults tr
    ON sa.ResultId = tr.ResultId
JOIN TestInstances ti
    ON tr.InstanceId = ti.InstanceId
JOIN Tests t
    ON ti.TestId = t.TestId
JOIN Students st
    ON tr.StudentId = st.StudentId
JOIN Questions q
    ON sa.QuestionId = q.QuestionId
JOIN TestQuestions tq
    ON tq.TestId = ti.TestId
    AND tq.QuestionId = sa.QuestionId
LEFT JOIN QuestionChoices qc
    ON sa.ChoiceId = qc.ChoiceId
WHERE t.Title = 'Quiz - Live Demo'
ORDER BY sa.ResultId, tq.DisplayOrder;

-- =====================================================
-- 7. SAVED SCORE VERIFICATION
-- =====================================================

SELECT
    tr.ResultId,
    st.StudentNumber,
    COUNT(sa.AnswerId) AS TotalAnswers,
    SUM(
        CASE WHEN sa.IsCorrect = 1
        THEN 1 ELSE 0 END
    ) AS CorrectAnswers,
    SUM(
        CASE WHEN sa.IsCorrect = 0
                  AND sa.ChoiceId IS NOT NULL
        THEN 1 ELSE 0 END
    ) AS IncorrectAnswers,
    SUM(
        CASE WHEN sa.AnswerId IS NOT NULL
                  AND sa.ChoiceId IS NULL
        THEN 1 ELSE 0 END
    ) AS Unanswered,
    COALESCE(SUM(sa.PointsEarned), 0) AS CalculatedScore,
    tr.RawScore AS SavedScore,
    CASE
        WHEN COUNT(sa.AnswerId) =
            (
                SELECT COUNT(*)
                FROM TestQuestions tq
                WHERE tq.TestId = ti.TestId
            )
        AND COALESCE(SUM(sa.PointsEarned), 0) = tr.RawScore
            THEN 'MATCH'
        ELSE 'MISMATCH'
    END AS Verification
FROM TestResults tr
JOIN TestInstances ti
    ON tr.InstanceId = ti.InstanceId
JOIN Tests t
    ON ti.TestId = t.TestId
JOIN Students st
    ON tr.StudentId = st.StudentId
LEFT JOIN StudentAnswers sa
    ON tr.ResultId = sa.ResultId
WHERE t.Title = 'Quiz - Live Demo'
GROUP BY
    tr.ResultId,
    st.StudentNumber,
    tr.RawScore,
    ti.TestId;

-- =====================================================
-- 8. SQL SERVER VERSION
-- =====================================================

SELECT
    DB_NAME() AS DatabaseName,
    @@VERSION AS SQLServerVersion;

GO