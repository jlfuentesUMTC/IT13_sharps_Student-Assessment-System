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
        List<StudentRecord> GetStudents();
        List<LookupItem> GetAvailableStudentUsers(int? studentId);
        int SaveStudent(StudentRecord student);
        List<StudentRecord> GetEnrolledStudents(int sectionId);
        List<StudentRecord> GetAvailableStudents(int sectionId);
        void EnrollStudent(int sectionId, int studentId);
        void UnenrollStudent(int sectionId, int studentId);
        List<TeacherRecord> GetTeachers();
        List<LookupItem> GetAvailableTeacherUsers(int? teacherId);
        int SaveTeacher(TeacherRecord teacher);
        void AssignTeacher(int sectionId, int teacherId);
        void UnassignTeacher(int sectionId);
    }
}
