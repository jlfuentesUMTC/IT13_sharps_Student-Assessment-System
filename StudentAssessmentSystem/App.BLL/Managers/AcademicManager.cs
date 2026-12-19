using System;
using System.Collections.Generic;
using App.DAL.Interfaces;
using App.Models.Academic;
using App.Models.Users;

namespace App.BLL.Managers
{
    // Manage academic operations.
    public class AcademicManager
    {
        // Keep the required values and services.
        private readonly IAcademicRepository repository;

        // Set up the academic manager.
        public AcademicManager(IAcademicRepository repository)
        {
            this.repository = repository;
        }

        // Get terms.
        public List<AcademicTerm> GetTerms()
        {
            return repository.GetTerms();
        }

        // Save term.
        public int SaveTerm(AcademicTerm term)
        {
            // Handle a missing term.
            if (term == null)
                throw new ArgumentNullException("term");
            if (!AcademicTerm.IsValidTermName(term.Name))
                throw new InvalidOperationException("Select a valid term name.");
            term.AcademicYear = AcademicTerm.AcademicYearFor(term.StartDate, term.EndDate);
            return repository.SaveTerm(term);
        }

        // Set current term.
        public void SetCurrentTerm(int id)
        {
            if (id <= 0)
                throw new InvalidOperationException("Select a term.");
            repository.SetCurrentTerm(id);
        }

        // Get subjects.
        public List<Subject> GetSubjects()
        {
            return repository.GetSubjects();
        }

        // Save subject.
        public int SaveSubject(Subject subject)
        {
            // Handle a missing subject.
            if (subject == null)
                throw new ArgumentNullException("subject");
            // Check for missing input.
            if (string.IsNullOrWhiteSpace(subject.Code))
                throw new InvalidOperationException("Subject code is required.");
            // Check for missing input.
            if (string.IsNullOrWhiteSpace(subject.Title))
                throw new InvalidOperationException("Subject title is required.");
            if (subject.Units < 1 || subject.Units > 6)
                throw new InvalidOperationException("Units must be from 1 to 6.");
            return repository.SaveSubject(subject);
        }

        // Delete subject.
        public void DeleteSubject(int id)
        {
            if (id <= 0)
                throw new InvalidOperationException("Select a subject.");
            repository.DeleteSubject(id);
        }

        // Get sections.
        public List<Section> GetSections()
        {
            return repository.GetSections();
        }

        // Save section.
        public int SaveSection(Section section)
        {
            // Handle a missing section.
            if (section == null)
                throw new ArgumentNullException("section");
            if (section.SubjectId <= 0)
                throw new InvalidOperationException("Select a subject.");
            if (section.TermId <= 0)
                throw new InvalidOperationException("Select an academic term.");
            // Check for missing input.
            if (string.IsNullOrWhiteSpace(section.SectionName))
                throw new InvalidOperationException("Section name is required.");

            // New sections must belong to the current academic term.
            if (section.SectionId == 0)
            {
                List<AcademicTerm> currentTerms = repository.GetTerms().FindAll(term => term.IsCurrent);
                if (currentTerms.Count != 1)
                    throw new InvalidOperationException("Set one academic term as Current before adding a section.");
                if (section.TermId != currentTerms[0].TermId)
                    throw new InvalidOperationException("The academic term has changed. Reopen Add Section and try again.");
            }

            return repository.SaveSection(section);
        }

        // Delete section.
        public void DeleteSection(int id)
        {
            if (id <= 0)
                throw new InvalidOperationException("Select a section.");
            repository.DeleteSection(id);
        }

        // Get students.
        public List<StudentRecord> GetStudents()
        {
            return repository.GetStudents();
        }

        // Get available student users.
        public List<LookupItem> GetAvailableStudentUsers(int? studentId)
        {
            return repository.GetAvailableStudentUsers(studentId);
        }

        // Save student.
        public int SaveStudent(StudentRecord student)
        {
            // Handle a missing student.
            if (student == null)
                throw new ArgumentNullException("student");
            if (student.UserId <= 0)
                throw new InvalidOperationException("Select a linked Student account.");
            student.FullName = PersonName.Format(student.FirstName, student.LastName, student.MiddleInitial);
            student.FirstName = student.FirstName.Trim();
            student.LastName = student.LastName.Trim();
            student.MiddleInitial = PersonName.NormalizeInitial(student.MiddleInitial);
            return repository.SaveStudent(student);
        }

        // Get enrolled students.
        public List<StudentRecord> GetEnrolledStudents(int sectionId)
        {
            return repository.GetEnrolledStudents(sectionId);
        }

        // Get available students.
        public List<StudentRecord> GetAvailableStudents(int sectionId)
        {
            return repository.GetAvailableStudents(sectionId);
        }

        // Enroll student.
        public void EnrollStudent(int sectionId, int studentId)
        {
            repository.EnrollStudent(sectionId, studentId);
        }

        // Remove student.
        public void UnenrollStudent(int sectionId, int studentId)
        {
            repository.UnenrollStudent(sectionId, studentId);
        }

        // Get teachers.
        public List<TeacherRecord> GetTeachers()
        {
            return repository.GetTeachers();
        }

        // Get available teacher users.
        public List<LookupItem> GetAvailableTeacherUsers(int? teacherId)
        {
            return repository.GetAvailableTeacherUsers(teacherId);
        }

        // Save teacher.
        public int SaveTeacher(TeacherRecord teacher)
        {
            // Handle a missing teacher.
            if (teacher == null)
                throw new ArgumentNullException("teacher");
            if (teacher.UserId <= 0)
                throw new InvalidOperationException("Select a linked Teacher account.");
            // Check for missing input.
            if (string.IsNullOrWhiteSpace(teacher.Department))
                throw new InvalidOperationException("Department is required.");
            return repository.SaveTeacher(teacher);
        }

        // Assign teacher.
        public void AssignTeacher(int sectionId, int teacherId)
        {
            if (sectionId <= 0 || teacherId <= 0)
                throw new InvalidOperationException("Select a teacher and section.");
            repository.AssignTeacher(sectionId, teacherId);
        }

        // Unassign teacher.
        public void UnassignTeacher(int sectionId)
        {
            if (sectionId <= 0)
                throw new InvalidOperationException("Select a section.");
            repository.UnassignTeacher(sectionId);
        }
    }
}
