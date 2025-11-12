using System.Net;
using System.Linq;
using System.Globalization;
class Program1
{
    //static void Main(string[] args)
    //{
        //Arena arena = new();
        //arena.AddUnit(new Warrior("Ragnar"));
        //arena.AddUnit(new Mage("Gendalf"));
        //arena.AddUnit(new Archer("Legolas"));
        //arena.StartBattle();
        //var monster = new
        //{
        //    Name = "Дракон",
        //    Damage = 50,
        //    IsBoss = true,
        //    Description = "Древний огнедышащий змей"
        //};
        //Console.WriteLine(monster.Description);

        //var products = new[]
        //{
        //    new { Name = "Молоко", Price = 59.99, Category = "Продукты" },
        //    new { Name = "Ноутбук", Price = 49990.00, Category = "Электроника" },
        //    new { Name = "Щётка для зубов", Price = 120.50, Category = "Гигиена" },
        //};
        //Console.WriteLine("Список товаров:");
        //foreach (var product in products)
        //{
        //    Console.WriteLine($"{product.Name} ({product.Category}) - {product.Price} P");
        //}
        //Student student = new Student();
        //student.Name = "Rinat";
        //student.University = "VF VolGU";
        //student.SayHello();
        //Console.WriteLine($"Учится в: {student.University}");

        //Person student2 = new Person();
        //student2.Name = "Rinat";
        //student2.SayHello();
        //Dog dog = new Dog { Name = "Bobik" };
        //Cat cat = new Cat { Name = "Murka" };
        //dog.Info();
        //dog.MakeSound();
        //cat.Info();
        //cat.MakeSound();

        //int Square(int x)
        //{
        //    return x * x;
        //}
        //Console.WriteLine(Square(5));
        //Func<int, int> square = x => x * x;
        //Console.WriteLine(Square(5));

        //Button button = new Button();
        //button.OnClick += () => Console.WriteLine("Кнопка нажата!");
        //button.Click();

        //List<ISound> sounds = new List<ISound>
        //{
        //    new Bird(),
        //    new Phone()
        //};
        //foreach(var sound in sounds)
        //{
        //    sound.MakeSound();
        //}

        //Book book = new Book { Name = "Война и мир"};
        //Console.WriteLine(book.Name);

        //Duck duck = new Duck();
        //((IFlier)duck).Fly();
        //((ISwimmer)duck).Swim();

        //Animal[] animals =
        //{
        //    new Dog { Name = "Bobik"},
        //    new Dog { Name = "Bobik"},
        //};
        //foreach(var animal in animals)
        //{
        //    animal.Info();
        //    animal.MakeSound();
        //}

        //foreach(int number in GenerateNumbers())
        //{
        //    Console.WriteLine($"Получено число: {number}");
        //}
        //List<int> numbers = new List<int> { 5, 2, 3, 7, 12, 432, 634, 2, 12, 5, 344 };
        //List<int> evenNumbers = new List<int>();
        //foreach (var num in numbers)
        //{
        //    if (num % 2 == 0)
        //        evenNumbers.Add(num);
        //}
        //List<int> multiplied = new List<int>();
        //foreach (var num in evenNumbers)
        //{
        //    multiplied.Add(num * 10);
        //}
        //multiplied.Sort((a, b) => b.CompareTo(a));
        //Console.WriteLine("Результаты (без LINQ):");
        //foreach(var num in multiplied)
        //{
        //    Console.WriteLine(num);
        //}
        //var result = numbers
        //    .Where(n => n % 2 == 0)
        //    .Select(n => n * 10)
        //    .OrderByDescending(n => n);
        //Console.WriteLine("Результаты (с LINQ)");
        //foreach (var num in result)
        //{
        //    Console.WriteLine(num);
        //}

        //int min = numbers[0];
        //foreach(var num in numbers)
        //{
        //    if (num < min)
        //        min = num;
        //}
        //Console.WriteLine($"Минимальное число (без LINQ) {min}");

        //int linqMin = numbers.Min();
        //Console.WriteLine($"Минимальное число (с LINQ): {linqMin}");



        //static async Task Main()
        //    {
        //        Console.WriteLine("1. Включили чайник...");
        //        await BoilWaterAsync();
        //        Console.WriteLine("3. Завариваем чай!");
        //    }
        //static async Task BoilWaterAsync()
        //{
        //    Console.WriteLine("2. Кипятим воду (ждём 3 секунды)...");
        //    await Task.Delay(3000);
        //    Console.WriteLine("....вода закипела!");
        //}
        //static IEnumerable<int> GenerateNumbers()
        //{
        //    Console.WriteLine("Начинаем генерацию...");
        //    yield return 1;
        //    Console.WriteLine("Пауза...");
        //    yield return 2;
        //    Console.WriteLine("И ещё раз...");
        //    yield return 3;
        //    Console.WriteLine("Готово!");

        //List<Student> students = new()
        //{
        //    new Student{ Name = "Andrey", Score = 90},
        //    new Student{ Name = "Vika", Score = 78},
        //    new Student{ Name = "Denis", Score = 84},
        //    new Student{ Name = "Lena", Score = 95},
        //    new Student{ Name = "Oleg", Score = 65},
        //};
        //List<Student> goodStudents = new List<Student>();
        //int total = 0;
        //foreach (var s in students)
        //{
        //    total += s.Score;
        //    if (s.Score > 80)
        //        goodStudents.Add(s);
        //}
        //goodStudents.Sort((a, b) => a.Name.CompareTo(b.Name));
        //Console.WriteLine("Студенты с баллом выше 80:");
        //foreach(var s in goodStudents)
        //{
        //    Console.WriteLine($"{s.Name} - {s.Score}");
        //}
        //Console.WriteLine($"Средний балл: {(double)total / students.Count:F1}");

        //var goodStudents = students
        //    .Where(s => s.Score > 80)
        //    .OrderBy(s => s.Name);
        //var averageScore = students.Average(s => s.Score);
        //Console.WriteLine("Студенты с баллом больше 80:");
        //foreach (var s in goodStudents)
        //    Console.WriteLine($"{s.Name} - {s.Score}");
        //Console.WriteLine($"Средний балл: {averageScore:F1}");
    }
//}
//class Student
//{
//    public string Name;
//    public int Score;
//}

//public class Button
//{
//    public event Action OnClick;
//    public void Click()
//    {
//        OnClick?.Invoke();
//    }
//}

//class Person
//{
//    public string? Name { get; set; }
//    public virtual void SayHello()
//    {
//        Console.WriteLine($"Привет, меня зовут {Name}!");
//    }
//}
//class Student : Person
//{
//    public string? University { get; set; }
//    public override void SayHello()
//    {
//        base.SayHello();

//        Console.WriteLine($"Привет! Я {Name}, учусь в {University}.");
//    }

//}
