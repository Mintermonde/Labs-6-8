using System;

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