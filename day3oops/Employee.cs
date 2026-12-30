using System;
using System.Security.Cryptography.X509Certificates;

//parent class
class Employee
{
    public string name;
    public int employeeId;
    public double salary;
    public void DisplayEmployeeDetails()
    {
        Console.WriteLine("Employee Name: "+name);
        Console.WriteLine("Employee ID: "+employeeId);
        Console.WriteLine("Employee Salary: "+salary);

    }

}
//chile class
class Developer : Employee
{
    public string programmingLang;
    public string projectName;
    public void DisplayDeveloperDetails()
    {
        DisplayEmployeeDetails();
        Console.WriteLine("Programming Language: " + programmingLang);
        Console.WriteLine("Project Name: " + projectName);
    }
}