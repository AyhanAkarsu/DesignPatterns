using CompositePattern.Abstracts;

namespace CompositePattern.Concreate
{
    public class Manager : IEmployee
    {
        public string Name { get; }
        public decimal Salary { get; private set; }
        public string Position { get; private set; }

        private readonly List<IEmployee> _employees = new();

        public Manager(string name, decimal salary, string position) 
        { 
            Name = name; 
            Salary = salary; 
            Position = position; 
        }

        public void DisplayInfo(int indent = 0)
        {
            Console.WriteLine($"{new string(' ', indent)}Manager: {Name}, Position: {Position}, Salary: {Salary}$");

            foreach (var employee in _employees)
            {
                employee.DisplayInfo(indent + 4);
            }
        }

        public void PaySalary()
        {
            Console.WriteLine($"{Name} has been paid {Salary}$ salary.");

            foreach(var employee in _employees)
            {
                employee.PaySalary();
            }
        }

        public void AddEmployee(IEmployee employee)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));

            _employees.Add(employee);
        }

        public void RemoveEmployee(IEmployee employee)
        {
            _employees.Remove(employee);
        }

        public List<IEmployee> GetEmployees()
        {
            return _employees;
        }

        public void Promote(string newPosition, decimal newSalary)
        {
            Position = newPosition;
            Salary = newSalary;
        }
    }
}
