using System.Collections.Generic;
using App.Models.Academic;

namespace App.DAL.Interfaces
{
    public interface IAcademicRepository
    {
        List<AcademicTerm> GetTerms();
        int SaveTerm(AcademicTerm term);
        void SetCurrentTerm(int termId);
    }
}
