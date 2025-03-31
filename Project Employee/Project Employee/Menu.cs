using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAssignment1

{
    internal class Menu
    {
        public static List<Employee> AddEmployee(List<Employee> employeeList)
        {



            Console.WriteLine("Welcome to your new job!");
            Console.WriteLine("Please enter your name");
            var name = Console.ReadLine();

            Console.WriteLine("Please enter your birthday");
            var birthdayInput = Console.ReadLine();
            DateTime birthday;

            while (!DateTime.TryParse(birthdayInput, out birthday))

            {
                Console.WriteLine("Invalid birthday, please try again");
                birthdayInput = Console.ReadLine();
            }

            Console.WriteLine("Please enter your salary");
            var salary = Console.ReadLine();

            var employee = new Employee();
            employee.Name = name;
            employee.Birthday = birthday;
            employee.Salary = decimal.Parse(salary);

            Console.WriteLine($"Welcome to the company, {employee.Name}!"+
                $"Your salary is {employee.Salary}"+
                $"and your birthday is {employee.Birthday.ToShortDateString()}");



            var daysUntilBirthday = (employee.Birthday - DateTime.Today).Days;
            Console.WriteLine($"Your bithday will be in {daysUntilBirthday} days!");
            GetDaysUntilBirthday(employee.Birthday);


            return employeeList;
        }
        public static void DisplayEmployees(List<Employee> employeeList)
        {
            foreach (Employee employee in employeeList)
            {
                var daysUntilBirthday = GetDaysUntilBirthday(employee.Birthday);
                Console.WriteLine($"Empoyee {employee.Name} makes {employee.Salary} and was born on" +
                    $"{employee.Birthday}. It is {daysUntilBirthday}until their next birthday");


            }
        }
        public static List<Employee> RemoveEmployee(List<Employee> employeeList, string name)
        {
            var employeeToRemove = employeeList.First(item => item.Name == name);
            employeeList.Remove(employeeToRemove);
            return employeeList;
        }
        private static int GetDaysUntilBirthday(DateTime birthday)
        {
            if (birthday<DateTime.Today)
            {
                birthday = birthday.AddYears(1);
            }


            var daysUntilBirthday = (birthday - DateTime.Today).Days;
            return daysUntilBirthday;

        }
    
    }
}
