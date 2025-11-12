//using System.Collections.Generic;
class Program
{
    /*
    * ZAD1
    */
    //static void Main()
    //{
    //    var student = new { Name = "Иван", Age = 20, Group = "ИКТ-221" };

    //    Console.WriteLine($"Имя: {student.Name}, Возраст: {student.Age}, Группа: {student.Group}");

    //    var students = new[]
    //    {
    //        new { Name = "Иван",    Age = 20, Group = "ИКТ-221" },
    //        new { Name = "Мария",   Age = 19, Group = "ИКТ-222" },
    //        new { Name = "Павел",   Age = 21, Group = "ИКТ-221" },
    //        new { Name = "Ольга",   Age = 20, Group = "ИКТ-223" },
    //        new { Name = "Дмитрий", Age = 18, Group = "ИКТ-222" }
    //    };

    //    Console.WriteLine("\nИмя\t  Возраст\t  Группа");
    //    foreach (var st in students)
    //    {
    //        Console.WriteLine($"{st.Name}\t  {st.Age}\t\t  {st.Group}");
    //    }
    //}
    /*
     * ZAD2
     */
    //static void Main()
    //{
    //    List<int> numbers = new List<int>();
    //    for (int i = 1; i <= 20; i++)
    //        numbers.Add(i);

    //    List<int> evens = numbers.FindAll(x => x % 2 == 0);

    //    List<int> divBy3 = numbers.FindAll(x => x % 3 == 0);

    //    Console.WriteLine("Чётные числа:");
    //    foreach (var n in evens)
    //        Console.Write(n + " ");
    //    Console.WriteLine();

    //    Console.WriteLine("Числа, кратные 3:");
    //    foreach (var n in divBy3)
    //        Console.Write(n + " ");
    //    Console.WriteLine();
    //}
    /*
     * ZAD3
     */
    //public interface IPrintable
    //{
    //    void PrintInfo();
    //}
    //public class Book : IPrintable
    //{
    //    public string Title { get; set; }
    //    public string Author { get; set; }

    //    public void PrintInfo()
    //    {
    //        Console.WriteLine($"Книга: \"{Title}\", автор: {Author}");
    //    }
    //}
    //public class Magazine : IPrintable
    //{
    //    public string Title { get; set; }
    //    public int Issue { get; set; }

    //    public void PrintInfo()
    //    {
    //        Console.WriteLine($"Журнал: \"{Title}\", выпуск {Issue}");
    //    }
    //}

    //static void Main()
    //{
    //    var items = new List<IPrintable>
    //    {
    //    new Book { Title = "Война и мир", Author = "Л. Толстой" },
    //    new Book { Title = "1984", Author = "Дж. Оруэлл" },
    //    new Magazine { Title = "Наука и жизнь", Issue = 7 },
    //    new Magazine { Title = "Популярная механика", Issue = 3 }
    //    };

    //    foreach (var item in items)
    //    {
    //        item.PrintInfo();
    //    }
    //}
    /*
     * ZAD4
     */
    //static void Main()
    //{
    //    string[] cities = { "Курск", "Воронеж", "Волгоград", "Волжский", "Москва", "Казань",
    //        "Омск", "Калуга", "Саратов", "Кемерово", "Пенза", "Севастополь" };

    //    var citiesK = cities.Where(c => c.StartsWith("К")).ToArray();
    //    Console.WriteLine("Города на К:");
    //    foreach (var city in citiesK)
    //        Console.WriteLine(city);

    //    var sortedByLength = cities.OrderBy(c => c.Length).ToArray();
    //    Console.WriteLine("\nСортировка по длине:");
    //    foreach (var city in sortedByLength)
    //        Console.WriteLine(city);

    //    var longCities = cities.Where(c => c.Length > 6).ToArray();
    //    Console.WriteLine("\nГорода длиннее 6 символов:");
    //    foreach (var city in longCities)
    //        Console.WriteLine(city);
    //}
    /*
     * ZAD5
     */
    //static async Task<int> GetDataAsync()
    //{
    //    await Task.Delay(2000);
    //    return 52;
    //}
    //static async Task Main()
    //{
    //    Console.WriteLine("Ждём данные...");

    //    int result = await GetDataAsync();

    //    Console.WriteLine("Данные получены!");
    //    Console.WriteLine($"Результат: {result}");
    //}
    /*
     * ZAD6
     */
    public interface IPerson
    {
        string Name { get; }
        int Age { get; }
        string GetDescription();
    }

    public class Student : IPerson
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Group { get; set; }
        public string GetDescription() => $"Студент: {Name}, возраст {Age}, группа {Group}";
    }

    public class Teacher : IPerson
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Department { get; set; }
        public string GetDescription() => $"Преподаватель: {Name}, кафедра {Department}";
    }

    public static class Loader
    {
        public static async Task<List<Student>> LoadStudentsAsync()
        {
            await Task.Delay(1500); 
            return new List<Student>
            {
            new Student { Name = "Иван", Age = 21, Group = "ИСП-221" },
            new Student { Name = "Мария", Age = 19, Group = "ИСП-222" },
            new Student { Name = "Дмитрий", Age = 23, Group = "ИСП-223" }
            };
        }
    }
    static async Task Main()
    {
        var teachers = new List<Teacher>
        {
            new Teacher { Name = "Смирнов", Age = 45, Department = "Кафедра математики" },
            new Teacher { Name = "Петрова", Age = 38, Department = "Кафедра физики" },
            new Teacher { Name = "Сидоров", Age = 41, Department = "Кафедра математики" }
        };

        Console.WriteLine("Загружаем студентов...");
        var students = await Loader.LoadStudentsAsync();
        Console.WriteLine("Студенты загружены!\n");

        var studentsOver20 = students.Where(s => s.Age > 20).ToList();
        Console.WriteLine("Студенты старше 20 лет:");
        foreach (var s in studentsOver20)
            Console.WriteLine(s.GetDescription());

        var mathTeachers = teachers.Where(t => t.Department.Contains("математики")).ToList();
        Console.WriteLine("\nУчителя кафедры математики:");
        foreach (var t in mathTeachers)
            Console.WriteLine(t.GetDescription());

        var sortedPeople = students.Cast<IPerson>().Concat(teachers.Cast<IPerson>())
                           .OrderBy(p => p.Name).ToList();

        Console.WriteLine("\nВсе люди (отсортировано по имени):");
        foreach (var person in sortedPeople)
            Console.WriteLine(person.GetDescription());
    }
}







