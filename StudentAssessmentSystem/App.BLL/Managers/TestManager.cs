using System;
using System.Collections.Generic;
using System.Linq;
using App.DAL.Interfaces;
using App.Models.Academic;
using App.Models.Tests;

namespace App.BLL.Managers
{
    public class TestManager
    {
        private readonly ITestRepository tests;
        private readonly IQuestionRepository questions;

        public TestManager(
            ITestRepository tests,
            IQuestionRepository questions)
        {
            this.tests = tests;
            this.questions = questions;
        }

        public List<Test> GetAll()
        {
            return tests.GetAll();
        }

        public List<Section> GetSections(int testId)
        {
            return tests.GetSectionsForTest(testId);
        }

        public List<MultipleChoiceQuestion> GetQuestions(int testId)
        {
            return questions.GetByTest(testId);
        }

        public List<AvailableTest> GetAvailableForStudent(int studentId)
        {
            if (studentId <= 0)
                return new List<AvailableTest>();

            return tests.GetAvailableForStudent(studentId);
        }

        public List<AvailableTest> GetAvailableTests(int studentId)
        {
            if (studentId <= 0)
                return new List<AvailableTest>();

            return tests.GetAvailableTests(studentId);
        }

        public AvailableTest GetAvailableTest(
            int studentId,
            int instanceId)
        {
            if (studentId <= 0 || instanceId <= 0)
                return null;

            return GetAvailableTests(studentId)
                .FirstOrDefault(t => t.InstanceId == instanceId);
        }

        public string GetAvailabilityStatus(AvailableTest test)
        {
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

        public bool CanStartTest(int studentId, int instanceId)
        {
            AvailableTest test =
                GetAvailableTest(studentId, instanceId);

            return GetAvailabilityStatus(test) == "Open";
        }
    }
}
