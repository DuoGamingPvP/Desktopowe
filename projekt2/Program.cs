using System;

class Kalkulator
{
    static void Main()
    {
        Console.WriteLine("Kalkulator w C#");
        Console.WriteLine("---------------------");

        Console.Write("Podaj pierwszą liczbę: ");
        double liczba1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Podaj operator (+, -, *, /): ");
        string operacja = Console.ReadLine();

        Console.Write("Podaj drugą liczbę: ");
        double liczba2 = Convert.ToDouble(Console.ReadLine());

        double wynik;

        switch (operacja)
        {
            case "+":
                wynik = liczba1 + liczba2;
                Console.WriteLine($"Wynik: {liczba1} + {liczba2} = {wynik}");
                break;
            case "-":
                wynik = liczba1 - liczba2;
                Console.WriteLine($"Wynik: {liczba1} - {liczba2} = {wynik}");
                break;
            case "*":
                wynik = liczba1 * liczba2;
                Console.WriteLine($"Wynik: {liczba1} * {liczba2} = {wynik}");
                break;
            case "/":
                if (liczba2 != 0)
                {
                    wynik = liczba1 / liczba2;
                    Console.WriteLine($"Wynik: {liczba1} / {liczba2} = {wynik}");
                }
                else
                {
                    Console.WriteLine("Błąd: Nie można dzielić przez zero!");
                }
                break;
            default:
                Console.WriteLine("Nieprawidłowy operator.");
                break;
        }

        Console.WriteLine("\nNaciśnij dowolny klawisz, aby zakończyć...");
        Console.ReadKey();
    }
}
