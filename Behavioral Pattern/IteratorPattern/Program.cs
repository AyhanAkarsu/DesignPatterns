// Koleksiyonun iç temsilini açığa çıkarmadan öğeleri sırayla dolaşır.
var shelf = new BookShelf();
shelf.Add("C#"); shelf.Add("Tasarım kalıpları");
if (!shelf.SequenceEqual(new[] { "C#", "Tasarım kalıpları" })) throw new Exception("Sıra hatası");
Console.WriteLine("Iterator: OK");

sealed class BookShelf : IEnumerable<string>
{
    private readonly List<string> _books = new();
    public void Add(string book) => _books.Add(book);
    public IEnumerator<string> GetEnumerator()
    {
        foreach (var book in _books) yield return book;
    }
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}
