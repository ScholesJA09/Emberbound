using System;
using System.Threading;

//NOTES
//Instead of Spell Book, you have healing potions that heal you a certain amount
//3 at most, get more from shop (DONE)
//When stats go above a certain limit, you change clothing name (DONE)
//Shield to have 50% to stun enemy for next turn (DONE)
//XP, gain a certain stat when level up (DONE)
//Fix entering area name being always WisperingWoods (DONE)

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
            Console.WriteLine("========================================");
            TypeText("          WELCOME TO EMBERBOUND         ");
            Console.WriteLine("========================================");

            Player player = new Player();
            bool isValidName = false;

            //Loop until user gives valid name
            while (!isValidName)
            {
                TypeText("\nEnter your name, traveler: ");
                string input = Console.ReadLine();

                try
                {
                    player = new Player(input, 30, 5, 5, 5, 0, 25, 0, "Leather Tunic", "Rusty Dagger", "Wooden Shield", "Leather Boots", 3, 1);
                    isValidName = true;
                }
                catch (Exception e)
                {
                    TypeText($"[Error]: {e.Message} Please try again.");
                }
            }

            TypeText($"\nGreetings {player.Name}, your jouney awaits...");
            Prologue(player.Name);

            //Temperary showing stats
            //player.ShowStats();

            //Create GameLoop
            GameLoop gameLoop = new GameLoop(player);

            //Start Game
            gameLoop.StartJourney();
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
    }
}