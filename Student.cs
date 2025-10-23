using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__CLASS
{
    public class Student
    {
        string firstName = "John";
        string lastName = "Doe";
        DateTime doj = DateTime.Now;

        public void PrintUser()
            {
            Console.WriteLine("Welcome to c# class");
        }
        public static void Main(string[] args)
        {
            Student student = new Student();
            Console.WriteLine($"FirstName{student.firstName}\n LastName{student.lastName}\n Registration: {student.doj}");
        }

    }
}
