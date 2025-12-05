using System;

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
