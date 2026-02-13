using System;

class Employee
{
    public string FirstName;
    public string LastName;
    public int Age;
    public string Position;
    public int Salary;

    public void SetSalary(int salary)
    {
        Salary = salary;
    }

    public int GetSalary()
    {
        return Salary;
    }

    public string GetInfo()
    {
        return $"FirstName: {FirstName}\nLastName: {LastName}\nAge: {Age}\nPosition: {Position}\nSalary: {Salary}";
    }
}
