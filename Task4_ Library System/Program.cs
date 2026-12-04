
namespace Library_System
{
    class Book
    {
        private int _copies; // private: hidden copies in outside,, only change in class
        public string Author { get; set; }  // can read and change Author
        public string Title { get; set; }    // can read and change Title
        public int Copies { get { return _copies; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine($"Error: copies cannot be negative ({value}). Value ignored.");
                    return;
                }
                _copies = value;
            }
        }
              
        public Book()    //Constructors
        {
            Title = "Unknown";
            Author = "Unknown";
            _copies = 0;
            TotalBooks++;
        }
        public Book(string title, string author, int copies)    //Constructors
        {
            Title = title;
            Author = author;
            Copies = copies;
            TotalBooks++;
        }
        public void Borrow()
        {
            if (_copies <= 0) {Console.WriteLine($"No copies left of '{Title}'"); return; }
             _copies--;  Console.WriteLine($"borrowed '{Title}'.Copies left:{_copies}");
        }
        public void Return()
        {
            _copies++;
            Console.WriteLine($"You returned \"{Title}\". Copies now: {_copies}");
        }
        public static int TotalBooks;
        public static void ShowTotal()
        {
            Console.WriteLine($"Total Book: {TotalBooks}");
        }
        protected string GetBookSummary()     // can used in cladd Book and child class but not in main
        {
            return ($"title: '{Title}'. Author: '{Author}'");
        }
        public void ShowInfo()
        {
            Console.WriteLine($"{GetBookSummary()}| Copies: {_copies}");
        }
        public static  void ret()
        {
            Console.WriteLine("---------------------");
        }
    }
    class Library
    {
        private List<Book> _books = new List<Book>();
        public void AddBook(Book book)
        {
            _books.Add( book );
        }
        public List<Book> SearchByTitle(string title)
        {
            List<Book> results = new List<Book>();
            foreach (Book book in _books)
            {
                if (string.Equals(book.Title, title, StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(book);
                }
            }

            return results;
        }
    }
    class EBook:Book
    {
        public double FileSizeMB { get; set; }
        public EBook() : base()
        {
            FileSizeMB = 0;
        }
        public EBook(string title, string author, int copies, double fileSizeMB):base(title,author,copies)
        {
            FileSizeMB = fileSizeMB;
        }
        public void Download()
        {
            Console.WriteLine($"Downloading '{Title}' ({FileSizeMB}MB)");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Book b1 = new Book();
            Book b2 = new Book("Clean Code","Ahmed",2);
            Book b3 = new Book("Algorithms", "mohamed", 1);
            Book b4 = new Book("data structure", "Amr", 3);
            EBook e1 = new EBook("C# in Depth","Abdalrahman",1,12);
            Library library = new Library();
            library.AddBook(b1);
            library.AddBook(b2);
            library.AddBook(b3);
            library.AddBook(e1);
            library.AddBook(b4);

            b1.ShowInfo();
            b2.ShowInfo();
            b3.ShowInfo();
            b4.ShowInfo();
            e1.ShowInfo();
            Book.ret();
            b1.Borrow();
            b2.Borrow();
            b3.Borrow();
            b3.Borrow();
            b3.Return();
            b4.Borrow();
            Book.ret();
            b2.Title = "oop";
            b2.Borrow();
            Book.ret();
            e1.Borrow();
            e1.Download();
            Book.ShowTotal();
            PrintSearch(library , "oop");
            PrintSearch(library, "data structure");
            void PrintSearch(Library lib, string title)
            {
                Console.WriteLine($"Searching for \"{title}\":");
                List<Book> found = lib.SearchByTitle(title);
                if (found.Count == 0)
                {
                    Console.WriteLine("No book found with this title.");
                }
                else
                {
                    foreach (Book b in found)
                    {
                        b.ShowInfo();
                    }
                }
            }
        }
    }
}
