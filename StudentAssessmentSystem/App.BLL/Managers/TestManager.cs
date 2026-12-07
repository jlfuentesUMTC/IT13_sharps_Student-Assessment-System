
using System.Collections.Generic;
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
    }
}
