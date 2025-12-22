Console.Write("Введите количество сотрудников: ");
int n = int.Parse(Console.ReadLine()!);

Employee[] staff = new Employee[n];

for (int i = 0; i < n; i++)
{
    Console.WriteLine($"\nСотрудник #{i + 1}");

    Console.Write("Табельный номер (Id): ");
    staff[i].Id = int.Parse(Console.ReadLine()!);

    Console.Write("ФИО целиком: ");
    staff[i].FullName = Console.ReadLine()!;

    Console.Write("Дата рождения (дд.ММ.гггг): ");
    staff[i].BirthDate = DateTime.Parse(Console.ReadLine()!);

    Console.Write("Пол (M/Ж): ");
    staff[i].Gender = char.Parse(Console.ReadLine()!);

    Console.Write("Дата приёма на работу (дд.ММ.гггг): ");
    staff[i].HireDate = DateTime.Parse(Console.ReadLine()!);

    Console.Write("Должность: ");
    staff[i].Position = Console.ReadLine()!;

    Console.Write("Оклад: ");
    staff[i].Salary = decimal.Parse(Console.ReadLine()!);
}

Console.WriteLine("\nВозраст и стаж (в днях):\n");

foreach (var e in staff)
{
    int age = e.GetAgeYears();
    int workDays = e.GetWorkDays();

    Console.WriteLine(
        $"Таб.№ {e.Id}, {e.FullName}\n" +
        $"Должность: {e.Position}, пол: {e.Gender}\n" +
        $"Возраст: {age} лет, стаж: {workDays} дней\n");
}

Console.WriteLine("Сотрудники пенсионного возраста со стажем > 30 лет:\n");

foreach (var e in staff)
{
    int age = e.GetAgeYears();
    int workYears = e.GetWorkYears();

    int pensionAge = (e.Gender == 'M') ? 60 : 55;
    bool isPension = age >= pensionAge;
    bool longWork = workYears > 30;

    if (isPension && longWork)
    {
        Console.WriteLine(
            $"Таб.№ {e.Id}, {e.FullName}\n" +
            $"Должность: {e.Position}, оклад: {e.Salary}\n" +
            $"Возраст: {age} лет, стаж: {workYears} лет\n");
    }
}

struct Employee
{
    public int Id;
    public string FullName;
    public DateTime BirthDate;
    public char Gender;
    public DateTime HireDate;
    public string Position;
    public decimal Salary;

    public int GetAgeYears()
    {
        DateTime today = DateTime.Today;
        int years = today.Year - BirthDate.Year;
        if (today < BirthDate.AddYears(years))
            years--;
        return years;
    }

    public int GetWorkDays()
    {
        return (DateTime.Today - HireDate.Date).Days;
    }

    public int GetWorkYears()
    {
        DateTime today = DateTime.Today;
        int years = today.Year - HireDate.Year;
        if (today < HireDate.AddYears(years))
            years--;
        return years;
    }
}

