using System;
using System.Collections.Generic;
using System.Linq;
using App.BLL.Strategies;
using App.DAL.Interfaces;
using App.Models.Results;
using App.Models.Tests;

namespace App.BLL.Managers
{
    // Manage scoring operations.
    public class ScoringManager
    {
        // Keep the required values and services.
        private readonly IQuestionRepository questions;
        private readonly IAttemptRepository attempts;
        private readonly AssessmentConfigurationManager configuration;

        private readonly ScoreCalculator calculator =
            new ScoreCalculator();

        // Set up the scoring manager.
        public ScoringManager(
            IQuestionRepository questions,
            IAttemptRepository attempts,
            AssessmentConfigurationManager configuration = null)
        {
            this.questions = questions;
            this.attempts = attempts;
            this.configuration = configuration;
        }

        // Get student results.
        public List<TestResult> GetStudentResults(int studentId)
        {
            if (studentId <= 0)
                return new List<TestResult>();

            return attempts.GetResultsForStudent(studentId)
            ?? new List<TestResult>();
        }

        // Get student result.
        public TestResult GetStudentResult(
            int studentId,
            int resultId)
        {
            if (studentId <= 0 || resultId <= 0)
                return null;

            return GetStudentResults(studentId)
                .FirstOrDefault(r =>
                r.ResultId == resultId &&
                r.StudentId == studentId);
        }

        // Get review answers.
        public List<StudentAnswer> GetReviewAnswers(int studentId, int resultId)
        {
            if (GetStudentResult(studentId, resultId) == null)
                return new List<StudentAnswer>();
            return attempts.GetReviewAnswers(studentId, resultId);
        }

        // Get topic performance.
        public List<TopicPerformance> GetTopicPerformance(int studentId)
        {
            if (studentId <= 0)
                return new List<TopicPerformance>();
            return attempts.GetTopicPerformanceForStudent(studentId) ?? new List<TopicPerformance>();
        }

        // Build answers.
        public List<StudentAnswer> BuildAnswers(
            IList<MultipleChoiceQuestion> testQuestions,
            IDictionary<int, int> chosen)
        {
            var answers = new List<StudentAnswer>();

            // Process each q.
            foreach (MultipleChoiceQuestion q in testQuestions)
            {
                int? choiceId = chosen.ContainsKey(q.QuestionId)
                    ? chosen[q.QuestionId]
                    : (int?)null;

                bool correct = q.IsCorrect(choiceId);

                answers.Add(new StudentAnswer
                {
                    QuestionId = q.QuestionId,
                    ChoiceId = choiceId,
                    IsCorrect = correct,
                    PointsEarned = correct ? q.Points : 0
                });
            }

            return answers;
        }

        // Submit attempt.
        public TestResult SubmitAttempt(
            int testId,
            int instanceId,
            int studentId,
            IDictionary<int, int> chosen,
            DateTime startedAt,
            double passingPercent)
        {
            List<MultipleChoiceQuestion> testQuestions =
                questions.GetByTest(testId);

            List<StudentAnswer> answers =
                BuildAnswers(testQuestions, chosen);

            double raw = answers.Sum(a => a.PointsEarned);

            double total = testQuestions.Sum(q => q.Points);

            ScoreResult score = calculator.Calculate(
                raw,
                total,
                passingPercent,
                configuration == null ? GradeScale.Default() : configuration.BuildGradeScale());

            var result = new TestResult
            {
                InstanceId = instanceId,
                StudentId = studentId,
                RawScore = score.RawScore,
                TotalPoints = score.TotalPoints,
                Percentage = score.Percentage,
                LetterGrade = score.LetterGrade,
                Passed = score.Passed,
                StartedAt = startedAt,
                SubmittedAt = DateTime.Now
            };

            result.ResultId =
                attempts.SaveAttempt(result, answers);

            return result;
        }
    }
}
