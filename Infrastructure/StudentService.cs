namespace Infrastructure;

using Dapper;
using Domain;
using Npgsql;
public class StudentService:IStudentService
{
   private string connString = "Host=localhost;Port=5432;Database=newlesson;Username=postgres;Password=1234";
   public void AddStudent(Student student)
{
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        string query = $"insert into students(name, age) values(@name,@age)";
        conn.Execute(query , new{name=student.Name,age=student.Age});
}
    public void GetStudents()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = "select * from students";
        var student = conn.Query<Student>(query);
         foreach (var item in student)
        {
            Console.WriteLine(item.Id + " " + item.Name + " " + item.Activities);
        }
    }
    public string Update(int studentId, int newAge)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = $"update students set age=@NewAge where id=@StudentId"; 
         var result = conn.Execute(query, new{NewAge=newAge,StudentId=studentId});
        // var result = cmd.ExecuteNonQuery();
        return result==0 ? "can not update student": "student updated successfully";
    }
    public string Delete(int studentId)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = $"delete from students where id=@StudentId";
     var res = conn.Execute(query,new {StudentId=studentId});
        return res==0? "Can not delete student": "Deleted successfully!";
    }   
}