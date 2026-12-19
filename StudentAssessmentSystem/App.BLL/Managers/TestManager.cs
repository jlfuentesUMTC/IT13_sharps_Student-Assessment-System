using System;
using System.Collections.Generic;
using System.Linq;
using App.DAL.Interfaces;
using App.Models.Academic;
using App.Models.Tests;

namespace App.BLL.Managers
{
    // Manage test operations.
    public class TestManager
    {
        // Keep the required values and services.
        private readonly ITestRepository tests;
        private readonly IQuestionRepository questions;

        // Set up the test manager.
        public TestManager(
            ITestRepository tests,
            IQuestionRepository questions)
        {
            this.tests = tests;
            this.questions = questions;
        }

        // Load all records.
        public List<Test> GetAll()
        {
            return tests.GetAll();
        }

        // Get sections.
        public List<Section> GetSections(int testId)
        {
            return tests.GetSectionsForTest(testId);
        }

        // Get questions.
        public List<MultipleChoiceQuestion> GetQuestions(int testId)
        {
            return questions.GetByTest(testId);
        }

        // Get available for student.
        public List<AvailableTest> GetAvailableForStudent(int studentId)
        {
            if (studentId <= 0)
                return new List<AvailableTest>();

            return tests.GetAvailableForStudent(studentId);
        }

        // Get available tests.
        public List<AvailableTest> GetAvailableTests(int studentId)
        {
            if (studentId <= 0)
                return new List<AvailableTest>();

            return tests.GetAvailableTests(studentId);
        }

        // Get available test.
        public AvailableTest GetAvailableTest(
            int studentId,
            int instanceId)
        {
            if (studentId <= 0 || instanceId <= 0)
                return null;

            return GetAvailableTests(studentId)
                .FirstOrDefault(t => t.InstanceId == instanceId);
        }

        // Get availability status.
        public string GetAvailabilityStatus(AvailableTest test)
        {
            // Handle a missing test.
            if (test == null)
                return "Unavailable";

            if (test.IsCompleted)
                return "Completed";

            DateTime now = DateTime.Now;

            if (test.Status == "Closed" || now >= test.EndTime)
                return "Missed";

            if (now < test.StartTime)
                return "Upcoming";

            if (test.ItemCount <= 0 ||
                test.DurationMinutes <= 0 ||
                test.TotalPoints <= 0)
            {
                return "Unavailable";
            }

            if (test.CanStart)
                return "Open";

            return "Unavailable";
        }

        // Check start test.
        public bool CanStartTest(int studentId, int instanceId)
        {
            AvailableTest test =
                GetAvailableTest(studentId, instanceId);

            return GetAvailabilityStatus(test) == "Open";
        }

        // Get subjects.
        public List<LookupItem> GetSubjects()
        {
            return tests.GetSubjects();
        }

        // Get sections by subject.
        public List<Section> GetSectionsBySubject(int subjectId)
        {
            return tests.GetSectionsBySubject(subjectId);
        }

        // Validate and save the record.
        public int Save(Test test, IList<int> questionIds, int createdBy)
        {
            // Handle a missing test.
            if (test == null)
                throw new ArgumentNullException("test");
            if (createdBy <= 0)
                throw new InvalidOperationException("A valid signed-in user is required.");
            if (test.SubjectId <= 0)
                throw new InvalidOperationException("Select a subject.");
            // Check for missing input.
            if (string.IsNullOrWhiteSpace(test.Title))
                throw new InvalidOperationException("Test title is required.");
            if (test.DurationMinutes <= 0)
                throw new InvalidOperationException("Time limit must be greater than zero.");
            if (test.PassingScore < 0 || test.PassingScore > 100)
                throw new InvalidOperationException("Passing score must be from 0 to 100.");
            if (questionIds == null || questionIds.Count == 0)
                throw new InvalidOperationException("Select at least one question.");
            // Process each question ID.
            foreach (int questionId in questionIds.Distinct())
            {
                MultipleChoiceQuestion question = questions.GetById(questionId);
                if (question == null || question.SubjectId != test.SubjectId)
                    throw new InvalidOperationException("All selected questions must belong to the test subject.");
            }
            return tests.Save(test, questionIds, createdBy);
        }

        // Assign the data.
        public void Assign(int testId, IList<TestInstance> instances)
        {
            if (testId <= 0)
                throw new InvalidOperationException("Select a test.");
            if (instances == null || instances.Count == 0)
                throw new InvalidOperationException("Select at least one section.");
            if (instances.Any(i => i.EndTime <= i.StartTime))
                throw new InvalidOperationException("End time must be after start time.");
            tests.Assign(testId, instances);
        }

        // Get schedules for creator.
        public List<TestScheduleSummary> GetSchedulesForCreator(int userId)
        {
            return userId < 0 ? new List<TestScheduleSummary>() : tests.GetSchedulesForCreator(userId);
        }

        // Get session students.
        public List<TestSessionStudent> GetSessionStudents(int instanceId)
        {
            return instanceId <= 0 ? new List<TestSessionStudent>() : tests.GetSessionStudents(instanceId);
        }

        // Set instance status.
        public void SetInstanceStatus(int instanceId, string status)
        {
            if (instanceId <= 0)
                throw new InvalidOperationException("Select a scheduled test session.");
            if (status != "Open" && status != "Closed")
                throw new InvalidOperationException("The session status must be Open or Closed.");
            tests.SetInstanceStatus(instanceId, status);
        }
    }
}
