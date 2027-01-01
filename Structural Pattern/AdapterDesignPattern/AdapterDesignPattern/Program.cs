// Dijital kitap arayüzünü fiziksel kitap arayüzüne uyarlar.
using AdapterDesignPattern.Abstracts;
using AdapterDesignPattern.Adapter;
using AdapterDesignPattern.Concreate;

IPhysicallyBook physicallyBook = new PhysicallyBook();

physicallyBook.AddBook("Lord Of The Rings");
physicallyBook.AddBook("Harry Potter");

physicallyBook.DeleteBook("Harry Potter");

List<string> physicallyBooks = physicallyBook.GetBooks();
Console.WriteLine("************************");

IDigitalBook digitalBook = new DigitalBook();
IPhysicallyBook digitalBookAdapter = new DigitalBookAdapter(digitalBook);

digitalBookAdapter.AddBook("Lord Of The Rings");
digitalBookAdapter.AddBook("Harry Potter");

digitalBookAdapter.DeleteBook("Lord Of The Rings");

List<string> digitalBooks = digitalBookAdapter.GetBooks();

Console.WriteLine("************************");

Console.WriteLine("Physically Books:");

physicallyBooks.ForEach(book => Console.WriteLine(book));
Console.WriteLine("****************************************");
Console.WriteLine("Digital Books:");
digitalBooks.ForEach(book => Console.WriteLine(book));


if (!physicallyBooks.SequenceEqual(new[] { "Lord Of The Rings" }) || !digitalBooks.SequenceEqual(new[] { "Harry Potter" }))
    throw new Exception("Adapter işlemi hatalı.");
Console.WriteLine("Adapter: OK");
