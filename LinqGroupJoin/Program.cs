using LinqGroupJoin;

class Program
{
    static void Main()
    {
        // Öğrenciler listesi
        List<Student> students = new List<Student>()
            {
                new Student { StudentId = 1, StudentName = "Ali", ClassId = 1 },
                new Student { StudentId = 2, StudentName = "Ayşe", ClassId = 2 },
                new Student { StudentId = 3, StudentName = "Mehmet", ClassId = 1 },
                new Student { StudentId = 4, StudentName = "Fatma", ClassId = 3 },
                new Student { StudentId = 5, StudentName = "Ahmet", ClassId = 2 }
            };

        // Sınıflar listesi
        List<Class> classes = new List<Class>()
            {
                new Class { ClassId = 1, ClassName = "Matematik" },
                new Class { ClassId = 2, ClassName = "Türkçe" },
                new Class { ClassId = 3, ClassName = "Kimya" }
            };

        // Group Join LINQ sorgusu
        var query = from c in classes
                    join s in students
                    on c.ClassId equals s.ClassId into studentGroup
                    select new
                    {
                        ClassName = c.ClassName,
                        Students = studentGroup
                    };

        // Tablo başlıkları
        Console.WriteLine("{0,-15} {1}", "Sınıf Adı", "Öğrenciler");
        Console.WriteLine(new string('-', 40));

        // Sonuçları yazdırma
        foreach (var group in query)
        {
            Console.WriteLine($"{group.ClassName,-15} {string.Join(", ", group.Students.Select(s => s.StudentName))}");
        }
    }
}
