using PrototypePattern.Abstracts;

namespace PrototypePattern.Concreta
{
    public class DocumentDeep : IPrototype
    {
        private readonly string _name;
        private readonly string _description;
        public DocumentDeep(string name, string description, List<string> authors) 
        {
            _description = description;
            Authors = new List<string>(authors);
            _name = name;
        }
        public IPrototype Clone()
        {
            List<string> copyAuthors = new List<string>(Authors);
            return new DocumentDeep(_name, _description, copyAuthors);
        }

        public List<string> Authors { get; }

    }
}
