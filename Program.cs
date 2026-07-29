using System.Diagnostics;
using static System.Runtime.InteropServices.JavaScript.JSType;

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

        #region Task 3
        //Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable int pages = 400; and print pages afterward.What do you expect to see, and why?
        //static void Main()
        //{
        //int pages = 400;

        //AddBonusPages(pages);

        // Console.WriteLine(pages);
        //}
        //static void AddBonusPages(int pages)
        //{
        //pages += 50;
        //}
        #endregion

        #region Task 4
        //Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0]. Call it with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward.What do you expect to see, and why?
        //static void Main()
        //{
        //double[] prices = { 25.5, 40.0 };

        // ApplyDiscount(prices);

        // Console.WriteLine(prices[0]);
        // }

        //static void ApplyDiscount(double[] prices)
        // {
        // prices[0] -= 5;
        // }
        #endregion

        #region Task 5
        //Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.Call it and print pages afterward.How is the result different from question 5?
        //static void Main()
        //{
        //AddBonusPagesByRef(ref pages);

        // Console.WriteLine(pages);
        // }
        // static void AddBonusPagesByRef(ref int pages)
        //  {
        //  pages += 50;
        //  }
        #endregion

        #region Task 6
        //Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a new array { 10.0, 12.5, 15.0 }. Call it with your prices array and print prices.Length afterward.
        static void Main()
        {
            double[] prices = {25.5, 40.0};

            ReplaceArray(ref prices);

            Console.WriteLine(prices.Length);
        }
        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] {10.0, 12.5, 15.0};
        }
        #endregion
    }
}