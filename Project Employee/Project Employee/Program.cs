// See https://aka.ms/new-console-template for more information
using System.Collections.Generic;
using System.Text.Json;
using PracticeAssignment1;
Console.WriteLine("Welcome to the program.  Please choose from the following menu options:");
Console.WriteLine("1: Add an employee");
Console.WriteLine("2: View all current employees");
Console.WriteLine("3: Remove an employee by name");

List<Employee> employees = new List<Employee>();

var options = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true
};

var fileText = File.ReadAllText( "employees.json");
var deserialized = JsonSerializer.Deserialize<List<Employee>>(fileText);
employees.AddRange(deserialized);

string userInput = Console.ReadLine();
while (userInput != "4")
{


    if (userInput == "1")
    {

        employees =  Menu.AddEmployee(employees);
    }
    else if (userInput == "2")
    {
        Menu.DisplayEmployees(employees);
    }
    else if (userInput == "3")
    {
        Console.WriteLine("Enter the name of the employee to remove");
        var name = Console.ReadLine();
        Menu.RemoveEmployee(employees, name);
    }
    else if (userInput == "4")

    {

    }
    Console.WriteLine("What next?");
    userInput = Console.ReadLine();
}
var json = JsonSerializer.Serialize(employees);
File.WriteAllText("employees.json", json);










