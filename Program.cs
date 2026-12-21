using System;

namespace flowControl
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Håller programmet igång tills användaren väljer att avsluta
            bool running = true;

            while (running)
            {
                // Visar programmets huvudmeny
                Console.WriteLine("\n======== HUVUDMENY ========");
                Console.WriteLine("Välkommen! Välj ett alternativ genom att skriva en siffra.");
                Console.WriteLine("1. Ungdom eller pensionär");
                Console.WriteLine("2. Bio för ett helt sällskap");
                Console.WriteLine("3. Upprepa text tio gånger");
                Console.WriteLine("4. Det tredje ordet");
                Console.WriteLine("0. Avsluta programmet");

                Console.Write("\nDitt val: ");
                string choice = Console.ReadLine();

                // Hanterar användarens val i menyn
                switch (choice)
                {
                    case "0":
                        // Avslutar programmet
                        running = false;
                        Console.WriteLine("Programmet avslutas. Hej då!");
                        break;

                    case "1":
                        // Kontrollerar biljettpris baserat på ålder
                        Console.Write("Ange din ålder: ");
                        int age = int.Parse(Console.ReadLine());

                        // Bestämmer biljettpriset beroende på ålder
                        if (age < 20)
                        {
                            Console.WriteLine("Ungdomspris: 80kr");
                        }
                        else
                        {
                            if (age > 64)
                            {
                                Console.WriteLine("Pensionärspris: 90kr");
                            }
                            else
                            {
                                Console.WriteLine("Standardpris: 120kr");
                            }
                        }
                        break;

                    case "2":
                        // Beräknar biljettkostnaden för hela sällskapet
                        Console.Write("Hur många personer ska gå på bio? ");
                        int people = int.Parse(Console.ReadLine());

                        int totalCost = 0;

                        // Går igenom varje person och räknar ut biljettpriset
                        for (int i = 1; i <= people; i++)
                        {
                            Console.Write($"Ange ålder för person {i}: ");
                            int personAge = int.Parse(Console.ReadLine());

                            if (personAge < 20)
                            {
                                totalCost += 80;
                            }
                            else if (personAge > 64)
                            {
                                totalCost += 90;
                            }
                            else
                            {
                                totalCost += 120;
                            }
                        }

                        // Visar sammanfattningen för hela sällskapet
                        Console.WriteLine("\n===== SAMMANFATTNING =====");
                        Console.WriteLine($"Antal personer: {people}");
                        Console.WriteLine($"Totalkostnad: {totalCost}kr");
                        break;

                    case "3":
                        // Skriver ut användarens text tio gånger
                        Console.Write("Skriv en valfri text: ");
                        string input = Console.ReadLine();

                        for (int i = 1; i <= 10; i++)
                        {
                            Console.Write($"{i}. {input} ");
                        }

                        Console.WriteLine();
                        break;

                    case "4":
                        // Delar upp meningen och hämtar det tredje ordet
                        Console.Write("Skriv en mening med minst tre ord: ");
                        string sentence = Console.ReadLine();

                        var words = sentence.Split(' ');

                        // Kontrollerar att det finns minst tre ord
                        if (words.Length >= 3)
                        {
                            Console.WriteLine($"Det tredje ordet är: {words[2]}");
                        }
                        else
                        {
                            Console.WriteLine("Du måste skriva minst tre ord!");
                        }
                        break;

                    default:
                        // Meddelar om användaren har gjort ett ogiltigt menyval
                        Console.WriteLine("Felaktigt val! Försök igen.");
                        break;
                }

                // Pausar innan menyn visas igen
                if (running)
                {
                    Console.WriteLine("\nTryck på valfri tangent för att fortsätta...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }
    }
}