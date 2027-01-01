using CompositePattern.Abstracts;

namespace CompositePattern.Concreate
{
    public class Employee : IEmployee
    {
        public string Name { get; }
        public decimal Salary { get; private set; }
        public string Position { get; private set; }

        public Employee(string name, string position, decimal salary) 
        {
            Name = name;
            Position = position;
            Salary = salary;
        }

        public void DisplayInfo(int indent = 0)
        {
            Console.WriteLine($"{new string(' ', indent)}Employee: {Name}, Position: {Position}, Salary: {Salary}$");
        }

        public void PaySalary()
        {
            Console.WriteLine($"{Name} has been paid {Salary}$ salary.");
        }

        public void Promote(string newPosition, decimal newSalary)
        {
            Position = newPosition;
            Salary = newSalary;
        }
    }
}
