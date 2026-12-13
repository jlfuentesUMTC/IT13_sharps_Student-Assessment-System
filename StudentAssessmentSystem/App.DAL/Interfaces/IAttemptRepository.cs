using System.Collections.Generic;
using App.Models.Results;

namespace App.DAL.Interfaces
{
    public interface IAttemptRepository
    {
        // Saves the result and all answers in ONE transaction. Returns the new ResultId.
        List<StudentAnswer> GetReviewAnswers(int studentId, int resultId);

        int SaveAttempt(TestResult result, IList<StudentAnswer> answers);

        // Every answer of every student for one test (sectionId = null means all sections).
        List<ItemResponse> GetResponses(int testId, int? sectionId);

        List<TestResult> GetResults(int testId, int? sectionId);
        List<TestResult> GetResultsForStudent(int studentId);
        List<TopicPerformance> GetTopicPerformanceForStudent(int studentId);
    }
}
