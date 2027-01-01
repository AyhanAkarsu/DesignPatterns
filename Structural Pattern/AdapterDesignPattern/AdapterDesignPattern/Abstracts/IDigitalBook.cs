namespace AdapterDesignPattern.Abstracts
{
    public interface IDigitalBook 
    {
        public void RemoveBook(string bookName);
        public void UploadBook(string bookName);
        public List<string> GetBooks();
    }
}
