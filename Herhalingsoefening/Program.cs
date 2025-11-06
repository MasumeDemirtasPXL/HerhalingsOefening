using System;
using System.Text;

namespace Parkeermeter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DateTime? startTime = null;
            DateTime? endTime = null;

            bool running = true;

            while (running)
            {
                ShowTitle();
                int choice = ShowMenu();

                switch (choice)
                {
                    case 1: // Start sessie
                        if (startTime != null)
                        {
                            ShowError("Er is al een parkeersessie gestart!");
                        }
                        else
                        {
                            startTime = StartSession();
                        }
                        break;

                    case 2: // Stop sessie
                        if (startTime == null)
                        {
                            ShowError("Je kan geen sessie stoppen zonder gestart te zijn!");
                        }
                        else if (endTime != null)
                        {
                            ShowError("De sessie is al gestopt!");
                        }
                        else
                        {
                            endTime = StopSession(startTime.Value);
                        }
                        break;

                    case 3: // Ticket tonen
                        if (startTime == null || endTime == null)
                        {
                            ShowError("Ticket kan niet getoond worden: sessie niet volledig!");
                        }
                        else
                        {
                            PrintTicket(startTime.Value, endTime.Value);
                        }
                        break;

                    case 4: // Exit
                        running = false;
                        break;

                    default:
                        ShowError("Ongeldige keuze!");
                        break;
                }
            }
        }

        // --------------------------
        // Titel
        // --------------------------
        static void ShowTitle()
        {
            Console.Clear();
            Console.WriteLine("+-------------+");
            Console.WriteLine("| P(arking)XL |");
            Console.WriteLine("+-------------+");
            Console.WriteLine();
        }

        // --------------------------
        // Menu
        // --------------------------
        static int ShowMenu()
        {
            Console.WriteLine("1. Start parkeersessie");
            Console.WriteLine("2. Stop parkeersessie");
            Console.WriteLine("3. Toon ticket");
            Console.WriteLine("4. Afsluiten");
            Console.Write("Maak een keuze: ");

            string input = Console.ReadLine();

            if (int.TryParse(input, out int keuze))
            {
                return keuze;
            }

            return -1;
        }

        // --------------------------
        // Errors rood
        // --------------------------
        static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nERROR: " + message);
            Console.ResetColor();
            Console.WriteLine("Druk op enter om verder te gaan...");
            Console.ReadLine();
        }

        // --------------------------
        // Start sessie
        // --------------------------
        static DateTime StartSession()
        {
            DateTime inputTime;

            while (true)
            {
                Console.Clear();
                ShowTitle();
                Console.Write("Geef starttijd (dd/MM/yyyy HH:mm): ");
                string input = Console.ReadLine();

                if (DateTime.TryParse(input, out inputTime))
                {
                    if (inputTime <= DateTime.Now)
                    {
                        Console.WriteLine("Sessie gestart! Druk op enter om verder te gaan...");
                        Console.ReadLine();
                        return inputTime;
                    }
                    else
                    {
                        ShowError("Tijdstip mag niet in de toekomst liggen.");
                    }
                }
                else
                {
                    ShowError("Ongeldig formaat!");
                }
            }
        }

        // --------------------------
        // Stop sessie
        // --------------------------
        static DateTime StopSession(DateTime startTime)
        {
            DateTime inputTime;

            while (true)
            {
                Console.Clear();
                ShowTitle();
                Console.Write("Geef eindtijd (dd/MM/yyyy HH:mm): ");
                string input = Console.ReadLine();

                if (DateTime.TryParse(input, out inputTime))
                {
                    if (inputTime >= startTime)
                    {
                        Console.WriteLine("Sessie gestopt! Druk op enter om verder te gaan...");
                        Console.ReadLine();
                        return inputTime;
                    }
                    else
                    {
                        ShowError("Eindtijd mag niet vroeger zijn dan starttijd!");
                    }
                }
                else
                {
                    ShowError("Ongeldig formaat!");
                }
            }
        }

        // --------------------------
        // Prijs berekening
        // --------------------------
        static decimal CalculatePrice(double minutes)
        {
            if (minutes <= 15)
                return 0m;

            double paidMinutes = minutes - 15;

            int halfHours = (int)Math.Ceiling(paidMinutes / 30.0);

            decimal price = halfHours * 0.6m;

            if (price > 8m)
                price = 8m;

            return price;
        }

        // --------------------------
        // Ticket
        // --------------------------
        static void PrintTicket(DateTime start, DateTime end)
        {
            Console.Clear();
            ShowTitle();

            double minutes = (end - start).TotalMinutes;
            decimal price = CalculatePrice(minutes);

            StringBuilder sb = new StringBuilder();

            sb.AppendLine("+-----------------------+");
            sb.AppendLine("|     PXL PARKING       |");
            sb.AppendLine("+-----------------------+");
            sb.AppendLine();
            sb.AppendLine($"Starttijd:     {start,20:dd/MM/yyyy HH:mm}");
            sb.AppendLine($"Eindtijd:      {end,20:dd/MM/yyyy HH:mm}");
            sb.AppendLine($"Duur (min):    {minutes,20:F0}");
            sb.AppendLine($"Prijs (€):     {price,20:F2}");
            sb.AppendLine();
            sb.AppendLine("-------------------------");

            Console.WriteLine(sb.ToString());
            Console.WriteLine("Druk op enter om verder te gaan...");
            Console.ReadLine();
        }
    }
}
