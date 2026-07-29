namespace G_NET_87_CS04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task 1
            //Write a method called PrintWelcomeMessage that takes no parameters and prints "Welcome to the Library!".Call it from Main
            PrintWelcomeMessage();
        }
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }
            #endregion

            #region Task 2
            //Write a method PrintBookTitle(string title) that prints "Book title: " + title. Call it with "Clean Code"
        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }
            #endregion
    }
}
