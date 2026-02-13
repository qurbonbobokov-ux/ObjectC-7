using System;

namespace oop;

public class Student
{
    
        public string FirstName;

        public string LastName;


        public DateTime BirthDate;

        public string Gender;

        public double[] Grades;

        public int GetBirthYear()
        {
            return BirthDate.Year;
        }

        public double GetAverage()
        {
            // double sum = 0;
            // foreach (var grade in Grades)
            // {
            //     sum+=grade;
            // }
            // return sum/Grades.Length;

            return Grades.Average();
        }
    
}
