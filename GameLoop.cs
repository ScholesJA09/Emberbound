using System;
using System.Threading;

namespace Emberbound
{
    public class GameLoop
    {
        private Player player;
        private BattleSystem battleSystem;
        private const int totalAreas = 3;
        private const int encountersPerArea = 5;

        public GameLoop(Player playerInstance)
        {
            player = playerInstance;
            battleSystem = new BattleSystem();
        }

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

        public void StartJourney()
        {
            //Loop for total amount of areas
            for (int i = 1; i <= totalAreas; i++)
            {
                player.CurrentArea = i;
                //Announce area name
                AnnounceArea(i);

                //Number of encounters per area
                for (int j = 1; j <= encountersPerArea; j++)
                {
                    //Determine if boss enemy or not
                    Enemy enemy = GenerateEnemyForArea(i, j);
                    //Set up enemy encounter
                    AreaNames currentArea = (AreaNames)(i - 1);
                    battleSystem.SetUpBattle(player, enemy, currentArea);

                    //Game Over Screen if player is defeated
                    if (player.CurrentHealth <= 0)
                    {
                        TypeText("\n=== ", newLine: false);
                        Console.ForegroundColor = ConsoleColor.Red;
                        TypeText("GAME OVER", newLine: false);
                        Console.ResetColor();
                        TypeText(" ===");
                        return;
                    }
                }

                //Player completes area
                AreaNames area = (AreaNames)i;
                TypeText($"\nYou make it past the ", newLine: false);

                //Areanames colors
                switch (area - 1)
                {
                    case AreaNames.WhisperingWoods:
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        break;
                    case AreaNames.MistyMountains:
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        break;
                    case AreaNames.FrozenFortress:
                        Console.ForegroundColor = ConsoleColor.DarkBlue;
                        break;
                }
                TypeText($"{GetFormattedAreaName(area - 1)}", newLine: false);
                Console.ResetColor();

                //Player finds camp if not in last area
                if (i != totalAreas)
                {
                    TypeText(" and find a camp.");

                    //Player goes to shop
                    OpenShop(i);

                    //Player rests, gaining small amount of health before going to next area
                    //Checks to make sure restHeal doesn't go above maxHealth
                    int restHeal = 10;
                    if (player.MaxHealth - player.CurrentHealth < 10)
                    {
                        int restSmallerHeal = player.MaxHealth - player.CurrentHealth;
                        TypeText($"\nYou settle in for the night, recovering {restSmallerHeal} Health.");
                        player.CurrentHealth += restSmallerHeal;

                    }
                    else
                    {
                        TypeText($"\nYou settle in for the night, recovering {restHeal} Health.");
                        player.CurrentHealth += restHeal;
                    }
                }

                //Player complets last area and completes game (epilogue)
                else
                {
                    TypeText(" and make it to the ", newLine: false);
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    TypeText("Beacon of Solitude");
                    Console.ResetColor();
                }
                
            }
        }

        private void AnnounceArea(int currentArea)
        {
            AreaNames area = (AreaNames)(currentArea - 1);
            TypeText($"\nEntering the ", newLine: false);

            //Areanames colors
            switch (area)
            {
                case AreaNames.WhisperingWoods:
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    break;
                case AreaNames.MistyMountains:
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    break;
                case AreaNames.FrozenFortress:
                    Console.ForegroundColor = ConsoleColor.DarkBlue;
                    break;
            }

            TypeText($"{GetFormattedAreaName(area)}");
            Console.ResetColor();
        }

        private Enemy GenerateEnemyForArea(int area, int encounter)
        {
            //Make last encounter of each area a mini boss
            bool isAreaBoss = (encounter == encountersPerArea);

            //Whispering Woods
            if (area == 1)
            {
                if (isAreaBoss)
                {
                    return new Enemy("Forest Troll", 1, 6, 4, 7, 25, 25); //Health=20
                }
                return new Enemy("Goblin Scout", 1, 3, 2, 3, 10, 12); //Health=5
            }

            //Misty Mountains
            else if (area == 2)
            {
                if (isAreaBoss)
                {
                    return new Enemy("Magma Golem", 1, 11, 8, 9, 40, 40); //Health=42
                }
                return new Enemy("Cinder Skeleton", 1, 8, 4, 6, 15, 17); //Health=22
            }

            //Frozen Fortress
            else
            {
                if (isAreaBoss)
                {
                    return new Enemy("Glacial Sentinal", 1, 15, 10, 10, 70, 65); //Health=65
                }
                return new Enemy("Frozen Knight", 1, 12, 8, 9, 20, 22); //Health=38
            }
        }

        private void OpenShop(int area)
        {
            bool shopping = true;

            //Loop until player selects to stop shopping
            while(shopping)
            {
                Console.WriteLine($"\n--- WANDERING MERCHANT (Coins: {player.Coins}) ---");
                Console.Write("1: Consume Vitality Pill (");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("+10 Max Health");
                Console.ResetColor();
                Console.WriteLine(") - 20 Coins");
                Console.Write("2: Sharpen Weapon (");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("+3 Damage");
                Console.ResetColor();
                Console.WriteLine(") - 15 Coins");
                Console.Write("3: Reinforce Shield (");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("+2 Defense");
                Console.ResetColor();
                Console.WriteLine(") - 15 Coins");
                Console.Write("4: Enchant Boots (");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("+2 Agility");
                Console.ResetColor();
                Console.WriteLine(") - 10 Coins");
                Console.Write("5: Buy Healing Potion (");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write("3 Max");
                Console.ResetColor();
                Console.WriteLine(") - 10 Coins");
                Console.WriteLine("6: Show Stats");
                Console.WriteLine("7: Leave Shop and Continue Journey");

                //Loop until user selects valid number
                int choice = 0;
                while(choice < 1 || choice > 7)
                {
                    string input = Console.ReadLine();
                    try
                    {
                        choice = int.Parse(input);
                    }
                    catch (Exception e)
                    {
                        TypeText($"\n[Error]: {e.Message} Please try again.");
                    }
                }

                //Effects for each shop decision
                switch (choice)
                {
                    //Upgrading Max Health
                    case 1:
                        if (player.Coins >= 20)
                        {
                            player.MaxHealth += 10;
                            player.CurrentHealth += 10;
                            player.Coins -= 20;
                            TypeText($"\nYou took the pill! Your max health is now {player.MaxHealth}!");
                            if (player.MaxHealth >= 60 && player.EquippedArmor != "Obsidian Plate")
                            {
                                player.EquippedArmor = "Obsidian Plate";
                                TypeText($"\nArmor upgraded into {player.EquippedArmor}!");
                            }
                            else if (player.MaxHealth >= 45 && player.EquippedArmor != "Reinforced Chainmail" && player.EquippedArmor != "Obsidian Plate")
                            {
                                player.EquippedArmor = "Reinforced Chainmail";
                                TypeText($"\nArmor upgraded into {player.EquippedArmor}!");
                            }
                        }
                        else
                        {
                            TypeText("\nNot enough coins!");
                        }
                        break;
                    //Upgrading Damage
                    case 2:
                        if (player.Coins >= 15)
                        {
                            player.Damage += 3;
                            player.Coins -= 15;
                            TypeText($"\nWeapon Upgraded! Your damage is now {player.Damage}!");
                            if (player.Damage >= 25 && player.EquippedWeapon != "Enforced Steelblade")
                            {
                                player.EquippedWeapon = "Enforced Steelblade";
                                TypeText($"\nWeapon forged into {player.EquippedWeapon}!");
                            }
                            else if (player.Damage >= 12 && player.EquippedWeapon != "Iron Sword" && player.EquippedWeapon != "Enforced Steelblade")
                            {
                                player.EquippedWeapon = "Iron Sword";
                                TypeText($"\nWeapon forged into {player.EquippedWeapon}!");
                            }
                        }
                        else
                        {
                            TypeText("\nNot enough coins!");
                        }
                        break;
                    //Upgrading Defense
                    case 3:
                        if (player.Coins >= 15)
                        {
                            player.Defense += 2;
                            player.Coins -= 15;
                            TypeText($"\nShield Upgraded! Your defense is now {player.Defense}!");
                            if (player.Defense >= 25 && player.EquippedShield != "Obsidian Bulwark")
                            {
                                player.EquippedShield = "Obsidian Bulwark";
                                TypeText($"\nShield reinforced into {player.EquippedShield}!");
                            }
                            else if (player.Defense >= 12 && player.EquippedShield != "Iron Shield" && player.EquippedShield != "Obsidian Bulwark")
                            {
                                player.EquippedShield = "Iron Shield";
                                TypeText($"\nShield reinforced into {player.EquippedShield}!");
                            }
                        }
                        else
                        {
                            TypeText("\nNot enough coins!");
                        }
                        break;
                    //Upgrading Agility
                    case 4:
                        if (player.Coins >= 10)
                        {
                            player.Agility += 2;
                            player.Coins -= 10;
                            TypeText($"\nBoots Enchanted! Your agility is now {player.Agility}!");
                            if (player.Agility >= 25 && player.EquippedShoes != "Swiftstrider Treads")
                            {
                                player.EquippedShoes = "Swiftstrider Treads";
                                TypeText($"\nBoots upgraded into {player.EquippedShoes}!");
                            }
                            else if (player.Agility >= 12 && player.EquippedShoes != "Iron Boots" && player.EquippedShoes != "Swiftstrider Treads")
                            {
                                player.EquippedShoes = "Iron Boots";
                                TypeText($"\nBoots upgraded into {player.EquippedShoes}!");
                            }
                        }
                        else
                        {
                            TypeText("\nNot enough coins!");
                        }
                        break;
                    //Purchasing Healing Potion
                    case 5:
                        if (player.EquippedHealingPotions >= 3)
                        {
                            TypeText("\nYou already have the maxxed amount of healing potions!");
                            break;
                        }

                        if (player.Coins >= 10)
                        {
                            player.EquippedHealingPotions++;
                            player.Coins -= 10;
                            TypeText("\nYou purchased a healing potion!");
                        }
                        else
                        {
                            TypeText("\nNot enough coins!");
                        }
                        break;
                    //Showing player stats
                    case 6:
                        player.ShowStats();
                        break;
                    //Leaving Shop
                    case 7:
                        TypeText("\nYou pack your gear and leave the merchant.");
                        shopping = false;
                        break;
                }
            }
        }

        //Formatted area names
        private string GetFormattedAreaName(AreaNames currentArea)
        {
            switch (currentArea)
            {
                case AreaNames.WhisperingWoods:
                    return "Whispering Woods";
                case AreaNames.MistyMountains:
                    return "Misty Mountains";
                case AreaNames.FrozenFortress:
                    return "Frozen Fortress";
                default:
                    return currentArea.ToString();
            }
        }
    }
}