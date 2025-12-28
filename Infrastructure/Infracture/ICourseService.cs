public interface ICourseService
{
void AddCourses(Course course);
void GetCourses();
string Update(int courseId, int newPrice);
string Delete(int courseId);
}