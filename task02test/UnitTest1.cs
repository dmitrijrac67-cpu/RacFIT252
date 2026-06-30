using Xunit;
using task02;

public class StudentServiceTests
{
    private List<Student> _testStudents;
    private StudentService _service;

    public StudentServiceTests()
    {
        _testStudents = new List<Student>
        {
            new() { Name = "Иван", Faculty = "ФИТ", Grades = new List<int> { 5, 4, 5 } },
            new() { Name = "Анна", Faculty = "ФИТ", Grades = new List<int> { 3, 4, 3 } },
            new() { Name = "Петр", Faculty = "Экономика", Grades = new List<int> { 5, 5, 5 } }
        };
        _service = new StudentService(_testStudents);
    }

    [Fact]
    public void GetStudentsByFaculty_ReturnsCorrectStudents() //1
    {
        var result = _service.GetStudentsByFaculty("ФИТ").ToList();
        Assert.Equal(2, result.Count);
        Assert.True(result.All(s => s.Faculty == "ФИТ"));
    }

    [Fact]
    public void GetFacultyWithHighestAverageGrade_ReturnsCorrectFaculty() //5
    {
        var result = _service.GetFacultyWithHighestAverageGrade();
        Assert.Equal("Экономика", result);
    }

    [Fact]
    public void GetStudentsOrderedByName_ReturnCorrectStudents() //3
    {
        var res = _service.GetStudentsOrderedByName()
            .Skip(1)
            .First();
        Assert.True(res.Name == "Иван");
    }
    [Fact]
    public void GetStudentsWithMinAverageGrade_ReturnCorrectStudents() //2
    {
        var res = _service.GetStudentsWithMinAverageGrade(4);
        Assert.Equal(2, res.ToList().Count);
    }

    [Fact]
    public void GroupStudentsByFaculty_ReturnCorrectFacults() //4
    {
        var temp = _service.GroupStudentsByFaculty();

        Assert.Equal(2, temp.Count);
    }
}
