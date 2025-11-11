namespace LINQ_1___G1
{
    class Program
    {
        static void Main()
        {
            RestrictionTasks restriction = new RestrictionTasks();
            restriction.Run();

            OrderingTasks ordering = new OrderingTasks();
            ordering.Run();

            TransformationTasks transformation = new TransformationTasks();
            transformation.Run();
        }
    }

    public class RestrictionTasks
    {
        public void Run()
        {
            int[] numbers = { 5, 10, 15, 20, 25, 30 };
            var evenNumbers = numbers.Where(n => n % 2 == 0);
            Console.WriteLine("Even Numbers:");
            foreach (var num in evenNumbers)
                Console.WriteLine(num);

            string[] words = { "apple", "banana", "cherry", "date", "fig" };
            var longWords = words.Where(w => w.Length > 4);
            Console.WriteLine("Words with length > 4:");
            foreach (var word in longWords)
                Console.WriteLine(word);

            List<Student> students = new List<Student>
            {
                new Student { Name = "Ali", Grade = 90 },
                new Student { Name = "Omar", Grade = 60 },
                new Student { Name = "Sara", Grade = 80 }
            };
            var highGrades = students.Where(s => s.Grade > 70);
            Console.WriteLine("Students with Grade > 70:");
            foreach (var s in highGrades)
                Console.WriteLine($"{s.Name} - {s.Grade}");
        }
    }

    public class OrderingTasks
    {
        public void Run()
        {
            int[] numbers = { 10, 3, 5, 8, 2 };
            var sortedNumbers = numbers.OrderBy(n => n);
            Console.WriteLine("Sorted Numbers:");
            foreach (var num in sortedNumbers)
                Console.WriteLine(num);

            string[] names = { "Omar", "Ali", "Hassan", "Youssef" };
            var sortedNames = names.OrderBy(n => n);
            Console.WriteLine("Sorted Names:");
            foreach (var name in sortedNames)
                Console.WriteLine(name);

            List<Student> students = new List<Student>
            {
                new Student { Name = "Ali", Grade = 85 },
                new Student { Name = "Omar", Grade = 90 },
                new Student { Name = "Sara", Grade = 70 }
            };
            var sortedStudents = students.OrderByDescending(s => s.Grade);
            Console.WriteLine("Students sorted by Grade descending:");
            foreach (var s in sortedStudents)
                Console.WriteLine($"{s.Name} - {s.Grade}");
        }
    }

    public class TransformationTasks
    {
        public void Run()
        {
            int[] numbers = { 1, 2, 3, 4, 5 };
            var squares = numbers.Select(n => n * n);
            Console.WriteLine("Squares:");
            foreach (var square in squares)
                Console.WriteLine(square);

            string[] names = { "ali", "omar", "sara" };
            var capitalizedNames = names.Select(n => char.ToUpper(n[0]) + n.Substring(1));
            Console.WriteLine("Capitalized Names:");
            foreach (var name in capitalizedNames)
                Console.WriteLine(name);

            List<Student> students = new List<Student>
            {
                new Student { Name = "Ali", Grade = 85 },
                new Student { Name = "Omar", Grade = 92 },
                new Student { Name = "Sara", Grade = 78 }
            };
            var namesOnly = students.Select(s => s.Name);
            Console.WriteLine("Student Names:");
            foreach (var name in namesOnly)
                Console.WriteLine(name);
        }
    }

    public class Student
    {
        public string Name { get; set; }
        public int Grade { get; set; }
    }
}
}
