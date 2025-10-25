using System;

class Program
{
    static void Main(string[] args)
    {
        Random random = new Random();

        int wynik = random.Next(0, 2);
        
        Console.WriteLine(wynik == 0 ? "Orzeł" : "Reszka");
    }
}