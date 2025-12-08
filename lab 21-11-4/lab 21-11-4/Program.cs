using System;

class Program
{
    void DisplayEmployeeInfo(Employee[] staff)
    {
        Console.WriteLine("Возраст и стаж (в днях):\n");

        foreach (var e in staff)
        {
            int age = e.GetAgeYears();
            int workDays = e.GetWorkDays();

            Console.WriteLine(
                $"Таб.№ {e.Id}, {e.FullName}\n" +
                $"Должность: {e.Position}, пол: {e.Gender}\n" +
                $"Возраст: {age} лет, стаж: {workDays} дней\n");
        }
    }

    void DisplayPensioners(Employee[] staff)
    {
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
    }

        Program program = new Program();

        Employee[] staff =
        {
            new Employee
            {
                Id = 1,
                FullName = "Иванов Иван Иванович",
                BirthDate = new DateTime(1960, 5, 10),
                Gender = 'M',
                HireDate = new DateTime(1990, 3, 1),
                Position = "Инженер",
                Salary = 60000m
            },
            new Employee
            {
                Id = 2,
                FullName = "Петрова Анна Сергеевна",
                BirthDate = new DateTime(1972, 9, 20),
                Gender = 'F',
                HireDate = new DateTime(2005, 7, 15),
                Position = "Бухгалтер",
                Salary = 55000m
            },
            new Employee
            {
                Id = 3,
                FullName = "Сидоров Олег Павлович",
                BirthDate = new DateTime(1958, 1, 3),
                Gender = 'M',
                HireDate = new DateTime(1988, 11, 5),
                Position = "Мастер",
                Salary = 62000m
            }
        };
        program.DisplayEmployeeInfo(staff);
        program.DisplayPensioners(staff);
}