using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotnetAssignment8_LINQ_Aggregation
{
    public class Program
    {   //using collection
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "Alice", Department = "HR", Salary = 50000, Age = 30 },
                new Employee { Id = 2, Name = "Bob", Department = "IT", Salary = 80000, Age = 40 },
                new Employee { Id = 3, Name = "Charlie", Department = "Finance", Salary = 60000, Age = 35 },
                new Employee { Id = 4, Name = "David", Department = "HR", Salary = 35000, Age = 22 },
                new Employee { Id = 5, Name = "John", Department = "IT", Salary = 110000, Age = 50 },
                new Employee { Id = 6, Name = "Mercy", Department = "Finance", Salary = 90000, Age = 45 },
                new Employee { Id = 7, Name = "Ram", Department = "HR", Salary = 70000, Age = 38 },
                new Employee { Id = 8, Name = "Ganesh", Department = "IT", Salary = 55000, Age = 29 },
                new Employee { Id = 9, Name = "Jerry", Department = "Finance", Salary = 40000, Age = 26 },
                new Employee { Id = 10, Name = "Tom", Department = "IT", Salary = 75000, Age = 33 },
                
            };

            // Company-wide stats
            int totalEmployees = employees.Count();
            decimal totalSalaryPayout = employees.Sum(e => e.Salary);
            decimal averageSalary = employees.Average(e => e.Salary);
            int youngestAge = employees.Min(e => e.Age);
            int oldestAge = employees.Max(e => e.Age);

            Console.WriteLine($"Total Employees: {totalEmployees}");
            Console.WriteLine($"Total Salary Payout: Rs.{totalSalaryPayout:N0} ");
            Console.WriteLine($"Average Salary: Rs.{averageSalary:N0} ");
            Console.WriteLine($"Youngest Employee Age: {youngestAge}");
            Console.WriteLine($"Oldest Employee Age: {oldestAge}");
            Console.WriteLine();
            Console.WriteLine("Department-wise Summary:");
            Console.WriteLine("----------------------------------------");

            var deptGroups = employees.GroupBy(e => e.Department);

            foreach (var group in deptGroups)
            {
                var count = group.Count();
                var avgSalary = group.Average(e => e.Salary);
                var minSalary = group.Min(e => e.Salary);
                var maxSalary = group.Max(e => e.Salary);

                Console.WriteLine($"{group.Key}\t  Count: {count}, Avg Salary: Rs.{avgSalary:N0}, Min: Rs.{minSalary:N0}, Max: Rs.{maxSalary:N0}");
            }
        }

    }
}
