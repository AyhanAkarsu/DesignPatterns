using CompositePattern.Abstracts.Services;
using CompositePattern.Concreate;

namespace CompositePattern.Services
{
    public class EmployeeService : IEmployeeService
    {
        public void AddEmployee(Manager manager)
        {
            Console.WriteLine("Employee Name: ");
            string? employeeName = Console.ReadLine();

            Console.WriteLine("Position: ");
            string? position = Console.ReadLine();

            Console.WriteLine("Salary: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal salary))
            {
                manager.AddEmployee(new Employee(employeeName, position, salary));

                Console.WriteLine("Employee Added!");
            }
            else
            {
                Console.WriteLine("Invalid salary input!");
            }
        }

        public void AddManager(Manager manager)
        {
            Console.WriteLine("Manager Name: ");
            string? managerName = Console.ReadLine();

            Console.WriteLine("Position: ");
            string? position = Console.ReadLine();

            Console.WriteLine("Salary: ");
            if(decimal.TryParse(Console.ReadLine(), out decimal salary))
            {
                manager.AddEmployee(new Manager(managerName, salary, position));

                Console.WriteLine("Manager Added!");
            }
            else
            {
                Console.WriteLine("Invalid salary input!");
            }
        }

        public void PromoteEmployee(Manager manager)
        {
            Console.WriteLine("Person to be Promoted:");
            string? employeeName = Console.ReadLine();

            var employee = manager.GetEmployees().FirstOrDefault(name => name.Name == employeeName);

            if (employee != null)
            {
                Console.WriteLine("New Position: ");
                string? newPosition = Console.ReadLine();

                Console.WriteLine("New Salary");
                if (!decimal.TryParse(Console.ReadLine(), out decimal newSalary) || newSalary < 0)
                {
                    Console.WriteLine("Invalid salary input!");
                    return;
                }

                if(employee is Employee emp)
                {
                    emp.Promote(newPosition, newSalary);
                    Console.WriteLine("Employee has been promoted!");
                }
                else if(employee is Manager mng)   
                {
                    mng.Promote(newPosition, newSalary);
                    Console.WriteLine("Manager has been promoted!");
                }
            }
            else 
            {
                Console.WriteLine("Not Found!!");
            }
        }

        public void RemoveEmployee(Manager manager)
        {
            Console.WriteLine("Name of the person to be removed: ");
            string? employeeName = Console.ReadLine();

            var employee = manager.GetEmployees().FirstOrDefault(name => name.Name == employeeName);

            if (employee != null)
            {
                manager.RemoveEmployee(employee);
                Console.WriteLine("Person Removed!");
            }
            else
            {
                Console.WriteLine("Not Found!!");
            }
        }

    }
}
