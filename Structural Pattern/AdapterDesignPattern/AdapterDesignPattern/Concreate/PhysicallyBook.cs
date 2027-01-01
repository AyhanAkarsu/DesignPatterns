using AdapterDesignPattern.Abstracts;

namespace AdapterDesignPattern.Concreate
{
    public class PhysicallyBook : IPhysicallyBook
    {
        private readonly List<string> _books = new List<string>();
        public void DeleteBook(string bookName)
        {
            _books.Remove(bookName);
            Console.WriteLine("Physically book " + $"{bookName} + deleted");
        }

        public void AddBook(string bookName) 
        { 
            _books.Add(bookName);
            Console.WriteLine("Physically book " + $"{bookName} added"); 
        }  
        
        public List<string> GetBooks()
        {
            return _books;
        }
    }
}
