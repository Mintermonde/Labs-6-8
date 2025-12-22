Console.Write("Введите количество сотрудников: ");
int n = int.Parse(Console.ReadLine()!);

Employee[] staff = new Employee[n];

for (int i = 0; i < n; i++)
{
    Console.WriteLine($"\nСотрудник #{i + 1}");

    Console.Write("Фамилия: ");
    staff[i].LastName = Console.ReadLine()!;

    Console.Write("Имя: ");
    staff[i].FirstName = Console.ReadLine()!;

    Console.Write("Отчество: ");
    staff[i].MiddleName = Console.ReadLine()!;

    Console.Write("Должность: ");
    staff[i].Position = Console.ReadLine()!;

    Console.Write("Пол (М/Ж): ");
    staff[i].Gender = Console.ReadLine()!;

    Console.Write("Дата приёма (дд.ММ.гггг): ");
    staff[i].HireDate = DateTime.Parse(Console.ReadLine()!);
}

double[] exp = new double[staff.Length];
double sumExp = 0;

for (int i = 0; i < staff.Length; i++)
{
    exp[i] = staff[i].GetExperienceYears();
    sumExp += exp[i];
}

double avgExp = sumExp / staff.Length;
Console.WriteLine("\nСредний стаж работы: {0:F2} лет\n", avgExp);

Console.WriteLine("Сотрудники со стажем выше среднего:\n");

for (int i = 0; i < staff.Length; i++)
{
    if (exp[i] > avgExp)
    {
        Employee e = staff[i];
        Console.WriteLine(
            $"ФИО: {e.LastName} {e.FirstName} {e.MiddleName}\n" +
            $"Должность: {e.Position}\n" +
            $"Пол: {e.Gender}\n" +
            $"Дата приёма: {e.HireDate:dd.MM.yyyy}\n" +
            $"Стаж: {exp[i]:F1} лет\n");
    }
}

struct Employee
{
    public string LastName;
    public string FirstName;
    public string MiddleName;
    public string Position;
    public string Gender;
    public DateTime HireDate;

    public double GetExperienceYears()
    {
        DateTime now = DateTime.Today;
        int years = now.Year - HireDate.Year;
        if (HireDate.Date > now.AddYears(-years))
            years--;
        return years;
    }
}
