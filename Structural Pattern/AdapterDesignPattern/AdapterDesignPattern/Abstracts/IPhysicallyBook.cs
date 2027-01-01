namespace AdapterDesignPattern.Abstracts
{
    internal interface IPhysicallyBook
    {
        public void DeleteBook(string bookName);
        public void AddBook(string bookName);
        public List<string> GetBooks();
    }
}
