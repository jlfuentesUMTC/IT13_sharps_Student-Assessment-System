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
        public List<Subject> GetSubjects() { return repository.GetSubjects(); }
        public int SaveSubject(Subject subject)
        {
            if (subject == null) throw new ArgumentNullException("subject");
            if (string.IsNullOrWhiteSpace(subject.Code))
                throw new InvalidOperationException("Subject code is required.");
            if (string.IsNullOrWhiteSpace(subject.Title))
                throw new InvalidOperationException("Subject title is required.");
            if (subject.Units < 1 || subject.Units > 6)
                throw new InvalidOperationException("Units must be from 1 to 6.");
            return repository.SaveSubject(subject);
        }
        public void DeleteSubject(int id)
        {
            if (id <= 0) throw new InvalidOperationException("Select a subject.");
            repository.DeleteSubject(id);
        }
        public List<Section> GetSections() { return repository.GetSections(); }
        public int SaveSection(Section section)
        {
            if (section == null) throw new ArgumentNullException("section");
            if (section.SubjectId <= 0) throw new InvalidOperationException("Select a subject.");
            if (section.TermId <= 0) throw new InvalidOperationException("Select an academic term.");
            if (string.IsNullOrWhiteSpace(section.SectionName)) throw new InvalidOperationException("Section name is required.");
            return repository.SaveSection(section);
        }
        public void DeleteSection(int id)
        {
            if (id <= 0) throw new InvalidOperationException("Select a section.");
            repository.DeleteSection(id);
        }
        public List<StudentRecord> GetStudents() { return repository.GetStudents(); }
        public List<LookupItem> GetAvailableStudentUsers(int? studentId) { return repository.GetAvailableStudentUsers(studentId); }
        public int SaveStudent(StudentRecord student)
        {
            if (student == null) throw new ArgumentNullException("student");
            if (student.UserId <= 0) throw new InvalidOperationException("Select a linked Student account.");
            if (string.IsNullOrWhiteSpace(student.StudentNumber)) throw new InvalidOperationException("Student number is required.");
            if (string.IsNullOrWhiteSpace(student.FirstName) || string.IsNullOrWhiteSpace(student.LastName))
                throw new InvalidOperationException("First and last names are required.");
            return repository.SaveStudent(student);
        }
        public List<StudentRecord> GetEnrolledStudents(int sectionId) { return repository.GetEnrolledStudents(sectionId); }
        public List<StudentRecord> GetAvailableStudents(int sectionId) { return repository.GetAvailableStudents(sectionId); }
        public void EnrollStudent(int sectionId, int studentId) { repository.EnrollStudent(sectionId, studentId); }
        public void UnenrollStudent(int sectionId, int studentId) { repository.UnenrollStudent(sectionId, studentId); }
        public List<TeacherRecord> GetTeachers() { return repository.GetTeachers(); }
        public List<LookupItem> GetAvailableTeacherUsers(int? teacherId) { return repository.GetAvailableTeacherUsers(teacherId); }
        public int SaveTeacher(TeacherRecord teacher)
        {
            if (teacher == null) throw new ArgumentNullException("teacher");
            if (teacher.UserId <= 0) throw new InvalidOperationException("Select a linked Teacher account.");
            if (string.IsNullOrWhiteSpace(teacher.Department)) throw new InvalidOperationException("Department is required.");
            return repository.SaveTeacher(teacher);
        }
        public void AssignTeacher(int sectionId, int teacherId)
        {
            if (sectionId <= 0 || teacherId <= 0) throw new InvalidOperationException("Select a teacher and section.");
            repository.AssignTeacher(sectionId, teacherId);
        }
        public void UnassignTeacher(int sectionId)
        {
            if (sectionId <= 0) throw new InvalidOperationException("Select a section.");
            repository.UnassignTeacher(sectionId);
        }
    }
}
