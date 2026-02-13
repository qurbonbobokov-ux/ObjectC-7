using System;

class Person
{
    public string FirstName ;
    public string LastName ;
    public int Age;

    public string GetInfo()
    {
        return $"First Name: {FirstName}, Last Name: {LastName}, Age: {Age}";
    }
}
