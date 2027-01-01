namespace CompositePattern.Abstracts
{
    public interface IEmployee
    {
        void DisplayInfo(int indent = 0);
        void PaySalary();
        void Promote(string newPosition, decimal newSalary);
        string Name { get; }
    }
}
