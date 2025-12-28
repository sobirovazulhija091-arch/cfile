using Domain;

public interface IStudentService
{
void AddStudent(Student student);
void GetStudents();
string Update(int courseId, int newPrice);
string Delete(int courseId);
}