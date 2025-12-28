using System.Diagnostics;
using Dapper;
using Domain;
using Infrastructure;
using Npgsql;
public class  CourseServices:ICourseService
{    
private string connString = "Host=localhost;Port=5432;Database=newlesson;Username=postgres;Password=1234";
public void AddCourses(Course course)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = $"insert into courses(name, price, activities) values(@name, @activities,@price)";
        conn.Execute(query ,new{name=course.Name,activities=course.Activities,price=course.Price});
       
    }
public void GetCourses()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = "select * from courses";
       var course = conn.Query<Course>(query);
         foreach (var item in course)
        {
            Console.WriteLine(item.Id + " " + item.Name + " " + item.Price+" "+item.PeopleInGroup);
        }
    }
 public string Update(int courseId, int newPrice)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = $"update courses set price=@NewPrice where id=@CourseId"; 
         var result = conn.Execute(query, new{NewPrice=newPrice,CourseId=courseId});
        // var result = cmd.ExecuteNonQuery();
        return result==0 ? "can not update courses": "courses updated successfully";
    }
 public string Delete(int courseId)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = $"delete from students where id=@CourseId";
        var result = conn.Execute(query,new {CourseId=courseId});
        return result==0? "Can not delete course": "Deleted successfully!";
    }

}
