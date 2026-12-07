using System.Collections.Generic;
using App.Models.Tests;

namespace App.DAL.Interfaces
{
    public interface IQuestionRepository
    {
        List<MultipleChoiceQuestion> GetAll();                 // whole question bank
        List<MultipleChoiceQuestion> GetByTest(int testId);    // in test order, Points from the test
    }
}
