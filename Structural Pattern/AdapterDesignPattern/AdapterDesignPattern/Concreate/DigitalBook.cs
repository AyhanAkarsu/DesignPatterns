using AdapterDesignPattern.Abstracts;

namespace AdapterDesignPattern.Concreate
{
    public class DigitalBook : IDigitalBook
    {
        private readonly List<string> _books = new List<string>();

        public void RemoveBook(string bookName)
        {
            _books.Remove(bookName);
            Console.WriteLine("Digital book " + $"{bookName} + deleted");
        }

        public void UploadBook(string bookName)
        {
            _books.Add(bookName);
            Console.WriteLine("Digital book " + $"{bookName} added");
        }

        public List<string> GetBooks()
        {
            return _books;
        }
    }
}
