using System.Collections.Generic;
using App.Models.Tests;
using App.Models.Academic;

namespace App.DAL.Interfaces
{
    public interface IQuestionRepository
    {
        List<MultipleChoiceQuestion> GetAll();                 // whole question bank
        List<MultipleChoiceQuestion> GetByTest(int testId);    // in test order, Points from the test
        MultipleChoiceQuestion GetById(int questionId);
        List<LookupItem> GetTopics();
        List<TopicRecord> GetTopics(int subjectId);
        int SaveTopic(TopicRecord topic);
        void DeleteTopic(int topicId);
        int Save(MultipleChoiceQuestion question, int createdBy);
        void Deactivate(int questionId);
    }
}
