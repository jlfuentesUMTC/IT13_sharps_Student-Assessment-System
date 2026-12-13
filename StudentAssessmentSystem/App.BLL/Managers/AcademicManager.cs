using System;
using System.Collections.Generic;
using App.DAL.Interfaces;
using App.Models.Academic;

namespace App.BLL.Managers
{
    public class AcademicManager
    {
        private readonly IAcademicRepository repository;
        public AcademicManager(IAcademicRepository repository) { this.repository = repository; }
        public List<AcademicTerm> GetTerms() { return repository.GetTerms(); }
        public int SaveTerm(AcademicTerm term)
        {
            if (term == null) throw new ArgumentNullException("term");
            if (string.IsNullOrWhiteSpace(term.Name) || string.IsNullOrWhiteSpace(term.AcademicYear)) throw new InvalidOperationException("Term name and academic year are required.");
            if (term.EndDate <= term.StartDate) throw new InvalidOperationException("End date must be after start date.");
            return repository.SaveTerm(term);
        }
        public void SetCurrentTerm(int id) { if (id <= 0) throw new InvalidOperationException("Select a term."); repository.SetCurrentTerm(id); }
    }
}
