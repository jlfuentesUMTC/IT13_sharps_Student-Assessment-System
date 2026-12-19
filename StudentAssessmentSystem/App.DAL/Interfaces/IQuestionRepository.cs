using System.Collections.Generic;
using App.Models.Tests;
using App.Models.Academic;

namespace App.DAL.Interfaces
{
    // Define the question repository operations.
    public interface IQuestionRepository
    {
        List<MultipleChoiceQuestion> GetAll();                 // whole question bank
        List<MultipleChoiceQuestion> GetByTest(int testId);    // in test order, Points from the test
        // Find the record by ID.
        MultipleChoiceQuestion GetById(int questionId);
        // Get topics.
        List<LookupItem> GetTopics();
        // Get topics.
        List<TopicRecord> GetTopics(int subjectId);
        // Save topic.
        int SaveTopic(TopicRecord topic);
        // Delete topic.
        void DeleteTopic(int topicId);
        // Validate and save the record.
        int Save(MultipleChoiceQuestion question, int createdBy);
        // Deactivate the selected record.
        void Deactivate(int questionId);
    }
}
