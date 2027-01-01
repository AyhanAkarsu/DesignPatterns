using CompositePattern.Concreate;

namespace CompositePattern.Abstracts.Services
{
    public interface IEmployeeService
    {
        void AddEmployee(Manager manager);
        void AddManager(Manager manager);
        void RemoveEmployee(Manager manager);
        void PromoteEmployee(Manager manager);
    }
}
