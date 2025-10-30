using DapperDemo.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Http.HttpResults;
namespace DapperDemo.Repositories
{
    public class StudentService : IStudentRepo
    {
        static string connstr = "Data Source=ENCDAPHYDLT0173; Initial Catalog=NewStudentDb; User Id=sa; Password=Prime@2019; Connect Timeout=30; Encrypt=False; TrustServerCertificate=False; ApplicationIntent=ReadWrite; MultiSubnetFailover=False;";
        public SqlConnection con = new SqlConnection(connstr);


        public StudentService() { }

        public IEnumerable<Student> GetAllStudents()
        {
            try
            {
                return con.Query<Student>("Select * from Students").ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public Student GetStudentById(int id)
        {
            //con.Open();
            return con.QueryFirstOrDefault<Student>("Select * from Students where Id = @Id", new { Id = id });
        }
        public Student UpdateStudent(Student student)
        {
            var stud = GetStudentById(student.Id);
            //if (stud != null)
            //{
            //    stud.Id = student.Id;
            //    stud.Name = student.Name;
            //    stud.Email = student.Email;
            //    stud.Department = student.Department;
            //}
            if (stud != null)
            {
                con.Query<Student>("Update students set Name=@name, Email=@email, Department=@depart", new { name = student.Name, email = student.Email, depart = student.Department });
            }
            
                return stud;
        }

        public void AddStudent(Student student)
        {
            con.Query<Student>("Insert into students values(@id,@name,@email,@depart)", new {id=student.Id, name=student.Name, email=student.Email, depart=student.Department});
        }
        public bool DeleteStudent(int id) {
            bool IsDeleted = false;
            var stud = GetStudentById(id);
            if(stud != null)
            {
                con.Query<Student>("Delete students where Id = @id", new { Id = id });
                IsDeleted = true;
            }
            return IsDeleted;
        }

    }
}
