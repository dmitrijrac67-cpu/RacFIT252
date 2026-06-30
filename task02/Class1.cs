namespace task02
{
    public class Student
    {
        public string Name { get; set; }
        public string Faculty { get; set; }
        public List<int> Grades { get; set; }
    }

    public class StudentService
    {
        private readonly List<Student> _students;

        public StudentService(List<Student> students) => _students = students;

        // 1. Возвращает студентов указанного факультета
        public IEnumerable<Student> GetStudentsByFaculty(string faculty)
        {
            var result = _students.Where(x => x.Faculty == faculty);

            return result;
        }


        // 2. Возвращает студентов со средним баллом >= minAverageGrade
        public IEnumerable<Student> GetStudentsWithMinAverageGrade(double minAverageGrade)
        {
            var result = _students.Where(x => x.Grades.Average() >= minAverageGrade);

            return result;
        }

        // 3. Возвращает студентов, отсортированных по имени (A-Z)
        public IEnumerable<Student> GetStudentsOrderedByName()
        {
            var res = _students.OrderBy(x => x.Name);

            return res;
        }

        // 4. Группировка по факультету
        public ILookup<string, Student> GroupStudentsByFaculty()
        {
            var res = _students.ToLookup(x => x.Faculty);

            return res;
        }

        // 5. Находит факультет с максимальным средним баллом
        public string GetFacultyWithHighestAverageGrade()
        {
            var temp = _students
                .Select(x => new { Fac = x.Faculty, AverageStudent = x.Grades.Average(x => x) })
                .GroupBy(x => x.Fac)
                .Select(x => new { res = x.Key, AverageFac = x.Average(g => g.AverageStudent) });

            var result = temp
                .Where(x => x.AverageFac == temp.Max(y => y.AverageFac))
                .First();

            return result.res;
        }
    }
}
