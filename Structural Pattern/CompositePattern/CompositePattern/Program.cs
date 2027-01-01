// Çalışan ve yönetici hiyerarşisini ortak bir arayüzle yönetir. Çıkış için 7 girin.
using CompositePattern.Concreate;
using CompositePattern.Services;

Manager manager = new("Ace", 7000, "General Manager");

EmployeeService employeeService = new();

bool running = true;

while (running)
{
    Console.WriteLine("--------Company Simulation-----------------");
    Console.WriteLine("1. Add Employee");
    Console.WriteLine("2. Add Manager");
    Console.WriteLine("3. Remove Employee/Manager");
    Console.WriteLine("4. Employee Info");
    Console.WriteLine("5. Pay Salary");
    Console.WriteLine("6. Promote");
    Console.WriteLine("7. Exit");
    Console.WriteLine("--------------------------------------------");

    string? choice = Console.ReadLine();
    if (choice is null) break; // Girdi kapatılırsa döngüyü sonlandır.

    switch(choice)
    {
        case "1":
            employeeService.AddEmployee(manager);
            break;
        case "2":
            employeeService.AddManager(manager);
            break;
        case "3":
            employeeService.RemoveEmployee(manager);
            break;
        case "4":
            manager.DisplayInfo();
            break;
        case "5":
            manager.PaySalary();
            break;
        case "6":
            employeeService.PromoteEmployee(manager);
            break;
        case "7":
            running = false;    
            break;
        default:
            Console.WriteLine("Invalid Selection!");
            break;
    }
}