using System;
using System.Security.Policy;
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

            //Ask player if they want to read prologue
            TypeText("\nWould you like to read the prologue? (Y/N)");
            string decision = Console.ReadLine();

            while (decision != "Y" && decision != "N")
            {
                TypeText("\nInvalid input. Must be either Y or N.");
                decision = Console.ReadLine();
            }

            //Player decides to read prologue
            if (decision == "Y")
            {
                Prologue(player.Name);
            }

            //Ask player if they want to read the combat/action rules
            TypeText("\nWould you like to view the Combat Field Guide before setting out? (Y/N)");
            decision = Console.ReadLine();

            while (decision != "Y" && decision != "N")
            {
                TypeText("\nInvalid input. Must be either Y or N.");
                decision = Console.ReadLine();
            }

            //Player decides to read combat/action rules
            if (decision == "Y")
            {
                CombatRules();
            }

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

        static void CombatRules()
        {
            Console.WriteLine("\n================ COMBAT FIELD GUIDE ================");
            TypeText("When you face an enemy on the trail, whoever has higher Agility strikes first.");
            TypeText("\nOn your turn, choose one of five actions to survive:");

            Console.Write("1. ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Attack");
            Console.ResetColor();
            Console.WriteLine(" - Strike with your weapon (10% miss / 10% crit for 2x damage).");
            Console.Write("2. ");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("Defend");
            Console.ResetColor();
            Console.WriteLine(" - Raise your shield (+50% Defense) with a 50% chance to counter-stun the enemy's next turn.");
            Console.Write("3. ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Use Healing Potion");
            Console.ResetColor();
            Console.WriteLine(" - Drink a healing potion to restore 10 HP (max 3 carried).");
            Console.Write("4. ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Scan");
            Console.ResetColor();
            Console.WriteLine(" - Reveal the enemy's Health, Damage, Defense, and Agility.");
            Console.Write("5. ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Retreat");
            Console.ResetColor();
            Console.WriteLine(" - Attempt to flee the battle (50% success rate).");
            Console.WriteLine("====================================================");

            TypeText("\nPress Enter when you are ready to begin...");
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