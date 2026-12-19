using System;
using System.Collections.Generic;
using System.Linq;
using App.DAL.Interfaces;
using App.Models.Academic;
using App.Models.Tests;

namespace App.BLL.Managers
{
    // Manage question operations.
    public class QuestionManager
    {
        // Keep the required values and services.
        private readonly IQuestionRepository repository;

        // Set up the question manager.
        public QuestionManager(IQuestionRepository repository)
        {
            this.repository = repository;
        }

        // Load all records.
        public List<MultipleChoiceQuestion> GetAll()
        {
            return repository.GetAll();
        }

        // Find the record by ID.
        public MultipleChoiceQuestion GetById(int questionId)
        {
            return repository.GetById(questionId);
        }

        // Get topics.
        public List<LookupItem> GetTopics()
        {
            return repository.GetTopics();
        }

        // Get topics.
        public List<TopicRecord> GetTopics(int subjectId)
        {
            return subjectId <= 0 ? new List<TopicRecord>() : repository.GetTopics(subjectId);
        }

        // Save topic.
        public int SaveTopic(TopicRecord topic)
        {
            // Handle a missing topic.
            if (topic == null)
                throw new System.ArgumentNullException("topic");
            if (topic.SubjectId <= 0)
                throw new System.InvalidOperationException("Select a subject.");
            // Check for missing input.
            if (string.IsNullOrWhiteSpace(topic.Name))
                throw new System.InvalidOperationException("Topic name is required.");
            return repository.SaveTopic(topic);
        }

        // Delete topic.
        public void DeleteTopic(int topicId)
        {
            if (topicId <= 0)
                throw new System.InvalidOperationException("Select a topic.");
            repository.DeleteTopic(topicId);
        }

        // Validate and save the record.
        public int Save(MultipleChoiceQuestion question, int createdBy)
        {
            // Handle a missing question.
            if (question == null)
                throw new ArgumentNullException("question");
            if (createdBy <= 0)
                throw new InvalidOperationException("A valid signed-in user is required.");
            if (question.SubjectId <= 0)
                throw new InvalidOperationException("Select a subject.");
            // Check for missing input.
            if (string.IsNullOrWhiteSpace(question.QuestionText))
                throw new InvalidOperationException("Question text is required.");
            if (question.Points <= 0)
                throw new InvalidOperationException("Points must be greater than zero.");
            if (question.Choices.Count != 4 ||
                question.Choices.Any(c => string.IsNullOrWhiteSpace(c.ChoiceText)))
                throw new InvalidOperationException("Enter all four answer choices.");
            if (question.Choices.Any(c => c.ChoiceText.Length > 500))
                throw new InvalidOperationException("Each answer choice must be 500 characters or fewer.");
            if (question.Choices.Count(c => c.IsCorrect) != 1)
                throw new InvalidOperationException("Select exactly one correct answer.");

            return repository.Save(question, createdBy);
        }

        // Deactivate the selected record.
        public void Deactivate(int questionId)
        {
            if (questionId <= 0)
                throw new InvalidOperationException("Select a question.");
            repository.Deactivate(questionId);
        }
    }
}
