using DapperDemo.Models;

namespace DapperDemo.Repositories
{
    public interface IStudentRepo
    {
        IEnumerable<Student> GetAllStudents();
        Student GetStudentById(int id);
        Student UpdateStudent(Student student);
        void AddStudent (Student student);
        bool DeleteStudent (int id);
    }
}
