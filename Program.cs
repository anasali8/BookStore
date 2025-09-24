using BookStore.AppClasses;
using BookStore.BookClasses;
using BookStore.Repository;

namespace BookStore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            clsRepository<clsBook> cmdBook = new clsRepository<clsBook>();

            // register on added book event

            cmdBook.AddItems(fnInitBooks());

            // List all books
            var vAllBooks = cmdBook.GetAll();
            foreach (var book in vAllBooks)
            {
                Console.WriteLine($"Book Title: {book.GetTitle()}, Author: {book.GetAuthor()}");
            }   

            // Get highst price book
            var c = vAllBooks.GetMostExpensiveBook();
            Console.WriteLine($"Most Expensive book is: \n {c.GetInfo}\n");

        }

        public static List<clsBook> fnInitBooks()
        {
            clsRepository<clsBook> cmdBook = new clsRepository<clsBook>();

            clsBook book1 = new clsBook();
            clsBook book2 = new clsBook();
            clsBook book3 = new clsBook();
            clsBook book4 = new clsBook();
            clsBook book5 = new clsBook();

            book1.SetTitle("Title 1");
            book1.SetAuthor("Author 1");
            book1.SetPrice(150.32f);

            book2.SetTitle("Title 2");
            book2.SetAuthor("Author 2");
            book2.SetPrice(250.32f);

            book3.SetTitle("Title 2");
            book3.SetAuthor("Author 3");
            book3.SetPrice(150.35f);

            book4.SetTitle("Title 4");
            book4.SetAuthor("Author 4");
            book4.SetPrice(350.32f);

            book5.SetTitle("Title 5");
            book5.SetAuthor("Author 5");
            book5.SetPrice(450.32f);

            cmdBook.onAddedBook += new Notify(addedBook);

            cmdBook.AddItem(book1);

            cmdBook.AddItem(book2);

            cmdBook.AddItem(book3);

            cmdBook.AddItem(book4);

            cmdBook.AddItem(book5);

            return cmdBook.GetAll();
        }

        private static void addedBook(clsBook v)
        {
            Console.WriteLine("new book added: " + v.GetTitle());
        }
    }
}
