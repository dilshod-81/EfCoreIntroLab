namespace EfCoreIntroLab;

public class Student
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string GroupCode { get; set; } = string.Empty;
    public int CourseYear { get; set; }
}