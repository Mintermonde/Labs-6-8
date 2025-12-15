double[] exp = new double[staff.Length];
double sumExp = 0;
for (int i = 0; i < staff.Length; i++)
{
    exp[i] = staff[i].GetExperienceYears();
    sumExp += exp[i];
}
double avgExp = sumExp / staff.Length;
Console.WriteLine("Средний стаж работы: {0:F2} лет\n", avgExp);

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

Employee[] staff =
{
            new Employee
            {
                LastName = "Иванов",
                FirstName = "Иван",
                MiddleName = "Иванович",
                Position = "Инженер",
                Gender = "М",
                HireDate = new DateTime(2015, 3, 10)
            },
            new Employee
            {
                LastName = "Петрова",
                FirstName = "Анна",
                MiddleName = "Сергеевна",
                Position = "Бухгалтер",
                Gender = "Ж",
                HireDate = new DateTime(2018, 7, 1)
            },
            new Employee
            {
                LastName = "Сидоров",
                FirstName = "Олег",
                MiddleName = "Павлович",
                Position = "Менеджер",
                Gender = "М",
                HireDate = new DateTime(2012, 11, 25)
            }
 };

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