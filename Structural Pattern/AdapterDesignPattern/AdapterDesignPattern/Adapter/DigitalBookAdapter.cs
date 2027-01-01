using AdapterDesignPattern.Abstracts;

namespace AdapterDesignPattern.Adapter
{
    public class DigitalBookAdapter : IPhysicallyBook
    {
        private readonly IDigitalBook _digitalBook;
        public DigitalBookAdapter(IDigitalBook digitalBook) => _digitalBook = digitalBook;

        public void AddBook(string bookName)
        {
            _digitalBook.UploadBook(bookName);
        }

        public void DeleteBook(string bookName)
        {
            _digitalBook.RemoveBook(bookName);  
        }

        public List<string> GetBooks()
        {
            return _digitalBook.GetBooks();
        }
    }
}
