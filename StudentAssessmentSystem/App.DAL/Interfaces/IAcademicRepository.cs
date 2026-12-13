using System.Collections.Generic;
using App.Models.Academic;

namespace App.DAL.Interfaces
{
    public interface IAcademicRepository
    {
        List<AcademicTerm> GetTerms();
        int SaveTerm(AcademicTerm term);
        void SetCurrentTerm(int termId);
        List<Subject> GetSubjects();
        int SaveSubject(Subject subject);
        void DeleteSubject(int subjectId);
        List<Section> GetSections();
        int SaveSection(Section section);
        void DeleteSection(int sectionId);
    }
}
