using System.Collections.Generic;
using App.Models.Academic;

namespace App.DAL.Interfaces
{
    // Define the academic repository operations.
    public interface IAcademicRepository
    {
        // Get terms.
        List<AcademicTerm> GetTerms();
        // Save term.
        int SaveTerm(AcademicTerm term);
        // Set current term.
        void SetCurrentTerm(int termId);
        // Get subjects.
        List<Subject> GetSubjects();
        // Save subject.
        int SaveSubject(Subject subject);
        // Delete subject.
        void DeleteSubject(int subjectId);
        // Get sections.
        List<Section> GetSections();
        // Save section.
        int SaveSection(Section section);
        // Delete section.
        void DeleteSection(int sectionId);
        // Get students.
        List<StudentRecord> GetStudents();
        // Get available student users.
        List<LookupItem> GetAvailableStudentUsers(int? studentId);
        // Save student.
        int SaveStudent(StudentRecord student);
        // Get enrolled students.
        List<StudentRecord> GetEnrolledStudents(int sectionId);
        // Get available students.
        List<StudentRecord> GetAvailableStudents(int sectionId);
        // Enroll student.
        void EnrollStudent(int sectionId, int studentId);
        // Remove student.
        void UnenrollStudent(int sectionId, int studentId);
        // Get teachers.
        List<TeacherRecord> GetTeachers();
        // Get available teacher users.
        List<LookupItem> GetAvailableTeacherUsers(int? teacherId);
        // Save teacher.
        int SaveTeacher(TeacherRecord teacher);
        // Assign teacher.
        void AssignTeacher(int sectionId, int teacherId);
        // Unassign teacher.
        void UnassignTeacher(int sectionId);
    }
}
