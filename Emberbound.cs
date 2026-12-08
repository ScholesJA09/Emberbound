using System;
using System.Threading;

namespace Emberbound
{
    class Emberbound
    {
        //Allow slow text output
        private static void TypeText(string text, int delayMilliseconds = 50, bool newLine = true)
        {
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(delayMilliseconds);
            }
            if (newLine)
            {
                Console.WriteLine();
            }
        }

        static void Main()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("========================================");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            TypeText("          WELCOME TO EMBERBOUND         ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("========================================");
            Console.ResetColor();

            Player player = new Player();
            bool isValidName = false;

            //Loop until user gives valid name
            while (!isValidName)
            {
                TypeText("\nEnter your name, traveler: ");
                string input = Console.ReadLine();

                try
                {
                    player = new Player(input, 30, 5, 5, 5, 0, 30, 0, "Leather Tunic", "Rusty Dagger", "Wooden Shield", "Leather Boots", 3, 1);
                    isValidName = true;
                }
                catch (Exception e)
                {
                    TypeText($"[Error]: {e.Message} Please try again.");
                }
            }

            TypeText($"\nGreetings {player.Name}, your jouney awaits...");
            Prologue(player.Name);

            //Create GameLoop
            GameLoop gameLoop = new GameLoop(player);

            //Start Game
            gameLoop.StartJourney();

            //After player completes all areas, end game
            if (player.CurrentHealth > 0)
            {
                Epilogue(player.Name);
            }
        }

        static void Prologue(string name)
        {
            TypeText($"\nAn unnatural winter known as the ", newLine: false);
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            TypeText($"Gloom-Frost ", newLine: false);
            Console.ResetColor();
            TypeText($"has swept across the realm.");

            TypeText("Rivers have frozen solid, crops have turned to black ice, and frost-born beasts stalk the blizzards.");
            TypeText($"\nAs a former trail guide, {name}, you have been entrusted with humanity's last hope:");
            TypeText($"a brass lantern housing the ", newLine: false);
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            TypeText($"Eternal Ember ", newLine: false);
            Console.ResetColor();
            TypeText($"— a holy flame that refuses to die.");

            TypeText("\nYour mission: cross the frozen wilds and rekindle the ", newLine: false);
            Console.ForegroundColor = ConsoleColor.Cyan;
            TypeText("Beacon of Solitude ", newLine: false);
            Console.ResetColor();
            TypeText("before the cold consumes everything.");
            TypeText("\nPress Enter to step out into the snow...");
            Console.ReadLine();
        }

        static void Epilogue(string name)
        {
            TypeText("\nWith the final guardian shattered, you approach the cold, unlit hearth at the summit.");
            TypeText("You unlatch your brass lantern and pour the ", newLine: false);
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            TypeText("Eternal Ember ", newLine: false);
            Console.ResetColor();
            TypeText("into the ancient furnace.");

            TypeText("\nWith a deafening roar, golden fire erupts skyward—the ", newLine: false);
            Console.ForegroundColor = ConsoleColor.Cyan;
            TypeText("Beacon of Solitude ", newLine: false);
            Console.ResetColor();
            TypeText("blazes back to life!");

            TypeText("\nAcross the realm, the ", newLine: false);
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            TypeText("Gloom-Frost ", newLine: false);
            Console.ResetColor();
            TypeText("shatters before the spreading warmth.");

            TypeText("Black ice melts from the fields, frozen rivers rush once more, and the frost-born beasts flee back into the dark.");
            TypeText($"\nYour trail ends here, {name}. Spring has returned to the realm.");
            TypeText("\nPress Enter to complete your journey...");
            Console.ReadLine();
        }
    }
}