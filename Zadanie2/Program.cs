using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Podaj mi swoje imię");
        string imie = Console.ReadLine();
        
        Console.WriteLine("Podaj mi liczbe otrzymanych wiadomosci");
        int liczbaWiadomosci = int.Parse(Console.ReadLine());
        
        Console.WriteLine("Użytkownik "+imie+" ma "+liczbaWiadomosci.ToString("D2") + " wiadomosci.");
        
    }
}