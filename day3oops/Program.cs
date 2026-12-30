using System;
class Program
{
    static void Main()
    {
        Developer dev1 = new Developer();
        Console.WriteLine("Enter First Developer Details");

        Console.Write("Enter Name: ");
        dev1.name = Console.ReadLine();

        Console.Write("Enter Employee ID: ");
        dev1.employeeId = Convert.ToInt32(Console.ReadLine());

        Console.Write("Employee Salary: ");
        dev1.salary=Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Programming Language: ");
        dev1.programmingLang = Console.ReadLine();

        Console.Write("Enter Project Name: ");
        dev1.projectName = Console.ReadLine();


        Developer dev2 = new Developer();

        Console.WriteLine("\nEnter Second Developer Details");

        Console.Write("Enter Name: ");
        dev2.name = Console.ReadLine();

        Console.Write("Enter Employee ID: ");
        dev2.employeeId = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Salary: ");
        dev2.salary = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Programming Language: ");
        dev2.programmingLang = Console.ReadLine();

        Console.Write("Enter Project Name: ");
        dev2.projectName = Console.ReadLine();

        dev1.DisplayDeveloperDetails();
        dev2.DisplayDeveloperDetails();

    }
}