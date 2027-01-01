using PrototypePattern.Abstracts;

namespace PrototypePattern.Concreta
{
    public class DocumentShallow : IPrototype
    {
        private readonly string _name;
        private readonly string _description;
        public DocumentShallow(string name, string description, List<string> authors) 
        {
            Authors = authors;
            _name = name;
            _description = description;
        }
        public IPrototype Clone()
        {
            return new DocumentShallow(_description, _name, Authors);
        }

        public List<string> Authors { get; }

    }
}
