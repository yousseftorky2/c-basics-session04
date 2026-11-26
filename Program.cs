using System;

class Program
{
    static void Main()
    {
        // Q1:
        double[] prices = { 25.5, 40.0, 33.75 };
        Console.WriteLine("Q1 - Second price: " + prices[1]);          

        // Q2: 
        int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
        Console.WriteLine("Q2 - Shelf 1, slot 0: " + shelfCopies[1, 0]); 

        // Q3
        PrintWelcomeMessage();

        // Q4
        PrintBookTitle("Clean Code");

        // Q5: 
        int pages = 400;
        AddBonusPages(pages);
        Console.WriteLine("Q5 - pages: " + pages);
        // Expected: 400. int is a value type, so the method receives a COPY.
        // The +50 changes only the copy; the original variable is untouched.

        // Q6: 
        double[] discountPrices = { 25.5, 40.0 };
        ApplyDiscount(discountPrices);
        Console.WriteLine("Q6 - prices[0]: " + discountPrices[0]);
        // Expected: 20.5. The array is a reference type; the method receives a copy
        // of the REFERENCE, which still points to the same array in memory.
        // Changing an element through it changes the caller's array.

        // Q7: 
        int pagesRef = 400;
        AddBonusPagesByRef(ref pagesRef);
        Console.WriteLine("Q7 - pages: " + pagesRef);
        // Expected: 450. With ref, the method works on the original variable itself,
        // not a copy. Difference from Q5: 450 instead of 400.

        // Q8: 
        ReplaceArray(ref prices);
        Console.WriteLine("Q8 - prices.Length: " + prices.Length);
        // The original array had 3 elements too, so the length looks the same, but
        // prices now points to a brand new array { 10.0, 12.5, 15.0 }.
        // Without ref, the caller's prices would still be the old array.

        // Q9: 
        if (TryGetPrice("Clean Code", out double foundPrice))
        {
            Console.WriteLine("Q9 - Price found: " + foundPrice);
        }

        // Q10: 
        PrintBookInfo("Clean Code");           // uses default pages = 300
        PrintBookInfo("Clean Code", 464);      // passes both

        // Q11:
        PrintBookInfo(pages: 250, title: "Refactoring");

        // Q12: 
        PrintAllTitles("Clean Code", "Refactoring", "The Pragmatic Programmer");
    }

    // Q3
    static void PrintWelcomeMessage()
    {
        Console.WriteLine("Welcome to the Library!");
    }

    // Q4
    static void PrintBookTitle(string title)
    {
        Console.WriteLine("Book title: " + title);
    }

    // Q5
    static void AddBonusPages(int pages)
    {
        pages += 50;
    }

    // Q6
    static void ApplyDiscount(double[] prices)
    {
        prices[0] -= 5;
    }

    // Q7
    static void AddBonusPagesByRef(ref int pages)
    {
        pages += 50;
    }

    // Q8
    static void ReplaceArray(ref double[] prices)
    {
        prices = new double[] { 10.0, 12.5, 15.0 };
    }

    // Q9
    static bool TryGetPrice(string title, out double price)
    {
        if (title == "Clean Code")
        {
            price = 25.5;
            return true;
        }
        price = 0;
        return false;
    }

    // Q10
    static void PrintBookInfo(string title, int pages = 300)
    {
        Console.WriteLine($"Title: {title}, Pages: {pages}");
    }

    // Q12
    static void PrintAllTitles(params string[] titles)
    {
        foreach (string t in titles)
        {
            Console.WriteLine(t);
        }
    }
}
