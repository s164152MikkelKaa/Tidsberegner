namespace Tidsberegner
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool running = true;
            while(running)
            {
                FullClearConsole();
                Console.WriteLine("Vælg en funktion:");
                Console.WriteLine("1. Beregn tid");
                Console.WriteLine("2. Afslut");
                string choice = Console.ReadLine() ?? "";
                switch (choice)
                {
                    case "1":
                        BeregnTid();
                        break;
                    case "2":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Ugyldigt valg. Prøv igen.");
                        break;
                }
            }
            Console.WriteLine();
            Console.WriteLine("Programmet er afsluttet, tryk på en tast for at lukke vinduet.");
            Console.ReadKey(true);
        }

        static void FullClearConsole()
        {
            Console.Clear();
            Console.Write("\x1b[3J");
        }

        static void BeregnTid()
        {
            bool watingForInput = true;
            bool haveFirstInput = false;
            DateTime theFirstInput = DateTime.Today;// Skal initialiseres for at undgå fejl, men vil blive overskrevet af brugerinput.
            DateTime theSecondInput = DateTime.Today.AddDays(1);// Skal initialiseres for at undgå fejl, men vil blive overskrevet af brugerinput.
            while (watingForInput)
            {
                FullClearConsole();
                Console.WriteLine();
                Console.Write("Indtast startdatoen (format: dd-MM-yyyy): ");
                if (haveFirstInput)
                {
                    Console.WriteLine(theFirstInput.ToString("dd-MM-yyyy"));
                }
                else
                {
                    string firstInput = Console.ReadLine() ?? "";
                    if (DateTime.TryParseExact(firstInput, "dd-MM-yyyy", null, System.Globalization.DateTimeStyles.None, out theFirstInput))
                    {
                        haveFirstInput = true;
                    }
                    else
                    {
                        Console.WriteLine("Ugyldigt format. Prøv igen.");
                        Console.ReadKey(true);
                        continue;
                    }
                }
                Console.WriteLine();
                Console.Write("Indtast slutdatoen (format: dd-MM-yyyy): ");
                string secondInput = Console.ReadLine() ?? "";
                if (DateTime.TryParseExact(secondInput, "dd-MM-yyyy", null, System.Globalization.DateTimeStyles.None, out theSecondInput))
                {
                    watingForInput = false;
                }
                else
                {
                    Console.WriteLine("Ugyldigt format. Prøv igen.");
                    Console.ReadKey(true);
                }
            }
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Tiden mellem de to datoer er: {0} dage", (theSecondInput - theFirstInput).Days);
            // ToDo: Beregn og udskriv tidsperioden angivet i år, måneder og dage, tilføjelse til bare at angive tiden i rå dage.
            Console.Write("Tryk på en tast for at fortsætte. ");
            Console.ReadKey(true);
        }
    }
}
