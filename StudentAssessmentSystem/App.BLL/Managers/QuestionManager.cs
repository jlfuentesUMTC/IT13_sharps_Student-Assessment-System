using System;
using System.Collections.Generic;
using System.Linq;
using App.DAL.Interfaces;
using App.Models.Academic;
using App.Models.Tests;

namespace App.BLL.Managers
{
    public class QuestionManager
    {
        private readonly IQuestionRepository repository;

        public QuestionManager(IQuestionRepository repository)
        {
            this.repository = repository;
        }

        public List<MultipleChoiceQuestion> GetAll()
        {
            return repository.GetAll();
        }

        public MultipleChoiceQuestion GetById(int questionId)
        {
            return repository.GetById(questionId);
        }

        public List<LookupItem> GetTopics()
        {
            return repository.GetTopics();
        }

        public List<TopicRecord> GetTopics(int subjectId)
        {
            return subjectId <= 0 ? new List<TopicRecord>() : repository.GetTopics(subjectId);
        }

        public int SaveTopic(TopicRecord topic)
        {
            if (topic == null) throw new System.ArgumentNullException("topic");
            if (topic.SubjectId <= 0) throw new System.InvalidOperationException("Select a subject.");
            if (string.IsNullOrWhiteSpace(topic.Name)) throw new System.InvalidOperationException("Topic name is required.");
            return repository.SaveTopic(topic);
        }

        public void DeleteTopic(int topicId)
        {
            if (topicId <= 0) throw new System.InvalidOperationException("Select a topic.");
            repository.DeleteTopic(topicId);
        }

        public int Save(MultipleChoiceQuestion question, int createdBy)
        {
            if (question == null)
                throw new ArgumentNullException("question");
            if (createdBy <= 0)
                throw new InvalidOperationException("A valid signed-in user is required.");
            if (question.TopicId <= 0)
                throw new InvalidOperationException("Select a topic.");
            if (string.IsNullOrWhiteSpace(question.QuestionText))
                throw new InvalidOperationException("Question text is required.");
            if (question.Points <= 0)
                throw new InvalidOperationException("Points must be greater than zero.");
            if (question.Choices.Count != 4 ||
                question.Choices.Any(c => string.IsNullOrWhiteSpace(c.ChoiceText)))
                throw new InvalidOperationException("Enter all four answer choices.");
            if (question.Choices.Count(c => c.IsCorrect) != 1)
                throw new InvalidOperationException("Select exactly one correct answer.");

            return repository.Save(question, createdBy);
        }

        public void Deactivate(int questionId)
        {
            if (questionId <= 0)
                throw new InvalidOperationException("Select a question.");
            repository.Deactivate(questionId);
        }
    }
}
