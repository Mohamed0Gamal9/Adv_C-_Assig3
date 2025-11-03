namespace Adv_C__Assig3
{
    //public delegate string BookDelegate(Book B);
    //BookDelegate? bookfunc;
    //bookfunc =BookFunctions.GetTitle;

    internal class Program
    {
        public delegate string BookDelegate(Book B);
        //BookDelegate? bookfunc = BookFunctions.GetTitle;
        public static BookDelegate bookfunc = BookFunctions.GetTitle;

        static void Main(string[] args)
        {
            #region Assig

            List<Book> books = new List<Book>
            {
                new Book("12345", "Database_Route", "mohamed gamal" , new DateTime(2003, 2, 3), 150.5),
                new Book("5678910", "C#_Route", "bodey ahmed" , new DateTime(2005, 2, 3), 200.5),
                new Book("54321", "AdvC#_Route","hamada omar" , new DateTime(2006, 2, 3), 250.5)
            };

            LibraryEngine.ProcessBooks(books, bookfunc);

            Console.WriteLine("-------------------------");

            Func<Book, string> fanc = BookFunctions.GetAuthors;
            LibraryEngine.ProcessBooks(books, fanc);

            Console.WriteLine("-------------------------");

            Func<Book, string> fanc2 = delegate (Book b) { return b.isbn; };
            LibraryEngine.ProcessBooks(books, fanc2);

            Console.WriteLine("-------------------------");

            Func<Book, string> fanc3 = (x) => x.PublicationDate.ToString();
            LibraryEngine.ProcessBooks(books, fanc3);



        }
    }
}
