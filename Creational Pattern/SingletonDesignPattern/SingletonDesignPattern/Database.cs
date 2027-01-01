namespace SingletenDesignPattern
{
    public class Database
    {
        private static Database? _instance;
        private static readonly object _lock = new object();
        private Database()
        {
            Console.WriteLine("Database instance created");
        }
        public static Database Instance
        {
            get
            {
                lock(_lock)
                {
                    if (_instance == null)
                        _instance = new Database();

                    return _instance;
                }
            }
        }

        public void Query(string sql)
        {
            Console.Write($"Event query {sql}");
        }
    }
}
