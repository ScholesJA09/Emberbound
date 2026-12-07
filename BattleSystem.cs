using System;
using System.Threading;

namespace Emberbound
{
    public class BattleSystem
    {
        private BattleState state;
        private Player player;
        private Enemy enemy;

        //Add chance to player and enemy attacks
        private static readonly Random _random = new Random();

        //Track temporary defense boost
        private int temporaryDefenseBoost = 0;

        //Check if enemy will stunned when player is defending
        private bool isEnemyToBeStunned;

        //Check if enemy wont attack if stunned
        private bool isEnemyStunned;

        //Amount of EXP to level up
        private int expGap = 20;

        private AreaNames area;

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

        public void SetUpBattle(Player playerInstance, Enemy enemyInstance, AreaNames currentArea)
        {
            //Set up player, enemy and current area
            player = playerInstance;
            enemy = enemyInstance;
            area = currentArea;

            //Set battle state to start
            state = BattleState.Start;

            //Clean up defense boost and stunning
            CleanUpDefenseBoost();
            CleanUpEnemyStun();

            //Enemy appears
            TypeText($"\nA {enemy.Name} appeared!");

            //Determine who goes first based on agility
            DetermineTurnOrder(currentArea);
        }

        private void DetermineTurnOrder(AreaNames area)
        {
            //Loop until either player or enemy dies, or player retreats
            while (player.CurrentHealth > 0 && enemy.Health > 0 && state != BattleState.Loss)
            {
                if (player.Agility >= enemy.Agility)
                {
                    //If player's agility is greater than or equal to enemy, go first
                    PlayerTurnPrompt();
                    if (CheckBattleOver(area)) break;

                    EnemyTurn();
                    if (CheckBattleOver(area)) break;
                }

                else
                {
                    //If enemy's agility is greate than the player, go first
                    EnemyTurn();
                    if (CheckBattleOver(area)) break;

                    PlayerTurnPrompt();
                    if (CheckBattleOver(area)) break;
                }
            }
        }

        private bool CheckBattleOver(AreaNames area)
        {
            //Player dies
            if (player.CurrentHealth <= 0)
            {
                state = BattleState.Loss;
                TypeText("\nYou have been defeated...");
                return true;
            }

            //Enemy dies
            if (enemy.Health <= 0)
            {
                state = BattleState.Won;
                TypeText($"\nThe {enemy.Name} has been defeated!");

                //Determine random amount of coins and exp given to player randomized from enemy coins and exp
                int coinsGiven = _random.Next(enemy.Coins - 5, enemy.Coins + 5);
                player.Coins += coinsGiven;
                int expGiven = _random.Next(enemy.Exp - 5, enemy.Exp + 5);
                player.Exp += expGiven;
                TypeText($"\nYou received {coinsGiven} coins and {expGiven} EXP!");
                LevelUp();

                TypeText($"\nYou traverse further in the ", newLine: false);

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

                return true;
            }

            if (state == BattleState.Loss)
            {
                return true;
            }
            return false;
        }

        private void PlayerTurnPrompt()
        {
           //Check for both player and enemy health
            if (player.CurrentHealth <= 0 || enemy.Health <= 0) return;

            state = BattleState.PlayerTurn;

            //Player actions
            TypeText("\nChoose your action:");
            Console.Write($"\n==");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write($"Current Health: {player.CurrentHealth}");
            Console.ResetColor();
            Console.WriteLine($"==");
            Console.Write("1: ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Attack");
            Console.ResetColor();
            Console.Write("2: ");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Defend");
            Console.ResetColor();
            Console.Write("3: ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Use Healing Potion");
            Console.ResetColor();
            Console.Write("4: ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Scan");
            Console.ResetColor();
            Console.Write("5: ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Retreat");
            Console.ResetColor();
            Console.WriteLine("======================");

            int playerDecision = 0;

            //Input must be an int and be 1-5
            while (playerDecision < 1 || playerDecision > 5)
            {
                try
                {
                    playerDecision = int.Parse(Console.ReadLine());
                }
                catch (Exception e)
                {
                    TypeText($"[Error]: {e.Message} Please try again.");
                }
            }

            PlayerDecision(playerDecision);
        }

        private void PlayerDecision(int playerDecision)
        {
            //Casting integer input to PlayerAction enum
            PlayerAction action = (PlayerAction)(playerDecision - 1);

            //Call each action method in switch statement
            switch (action)
            {
                case PlayerAction.Attack:
                    OnPlayerAttack();
                    break;
                case PlayerAction.Defend:
                    OnPlayerDefend();
                    break;
                case PlayerAction.UseHealingPotion:
                    OnPlayerUseHealingPotion();
                    break;
                case PlayerAction.Scan:
                    OnPlayerScan();
                    break;
                case PlayerAction.Retreat:
                    OnPlayerRetreat();
                    break;
                default:
                    TypeText("Unsupported action selected.");
                    PlayerTurnPrompt(); //Prompt again for unsupported selection
                    break;
            }
        }

        private void EnemyTurn()
        {
            //Check for both player and enemy health
            if (player.CurrentHealth <= 0 || enemy.Health <= 0) return;

            state = BattleState.EnemyTurn;

            if (isEnemyStunned)
            {
                TypeText($"\nThe {enemy.Name} cannot attack because it is stunned!");
                CleanUpEnemyStun();
                CleanUpDefenseBoost();
                return;
            }

            TypeText($"\nThe {enemy.Name} attacked!");

            //10% chance for the enemy to miss their attack
            if (_random.Next(0, 100) < 10)
            {
                TypeText($"\nThe {enemy.Name}'s attack missed!");
                CleanUpDefenseBoost();
                return;
            }

            //Enemy damage to player based on damage stat, 10% for a critical hit (2x Damage)
            if (_random.Next(0, 100) < 10)
            {
                int damageTaken = Math.Max(1, (enemy.Damage * 2) - (player.Defense / 2));
                player.CurrentHealth -= damageTaken;
                TypeText("\nCritical Hit!");
                TypeText($"\nThe {enemy.Name} hit you for {damageTaken} damage!");
            }
            else
            {
                int damageTaken = Math.Max(1, enemy.Damage - (player.Defense / 2));
                player.CurrentHealth -= damageTaken;
                TypeText($"\nThe {enemy.Name} hit you for {damageTaken} damage!");
            }

            //If player triggered stun
            if (isEnemyToBeStunned && player.CurrentHealth > 0)
            {
                TypeText($"\nYou bashed the {enemy.Name} with your {player.EquippedShield}, stunning it!");
                isEnemyStunned = true;
                isEnemyToBeStunned = false;
            }

            //Revert tmeperary defense boost if player choose to defend
            CleanUpDefenseBoost();
        }

        private void OnPlayerAttack()
        {
            //Console out player attack
            TypeText($"\n{player.Name} attacked with the {player.EquippedWeapon}!");

            //10% chance for the player to miss their attack
            if(_random.Next(0, 100) <  10)
            {
                TypeText($"\nYou swung at the {enemy.Name}, but missed!");
                return;
            }

            //Do damage to enemy based on damage stat, 10% for a critical hit (2x Damage)
            if (_random.Next(0, 100) < 10)
            {
                int damageDealt = Math.Max(1, (player.Damage * 2) - (enemy.Defense / 2));
                enemy.Health -= damageDealt;
                TypeText("\nCritical Hit!");
                TypeText($"\nYou hit the {enemy.Name} for {damageDealt} damage!");
            }
            else
            {
                int damageDealt = Math.Max(1, player.Damage - (enemy.Defense / 2));
                enemy.Health -= damageDealt;
                TypeText($"\nYou hit the {enemy.Name} for {damageDealt} damage!");
            }
        }

        private void OnPlayerDefend()
        {
            TypeText($"\nYou raised the {player.EquippedShield}, increasing your defense.");

            //Clear previous defense/stun effects
            CleanUpDefenseBoost();
            isEnemyToBeStunned = false;

            //Increase player defense by 50%
            temporaryDefenseBoost = (int)(player.Defense * .50);
            player.Defense += temporaryDefenseBoost;

            //Chance to stun enemy by 50%
            if (_random.Next(0, 100) < 50)
            {
                isEnemyToBeStunned = true;
            }
        }

        private void CleanUpDefenseBoost()
        {
            if (temporaryDefenseBoost > 0)
            {
                player.Defense -= temporaryDefenseBoost;
                temporaryDefenseBoost = 0;
            }
        }

        private void CleanUpEnemyStun()
        {
            isEnemyToBeStunned = false;
            isEnemyStunned = false;
        }

        private void OnPlayerUseHealingPotion()
        {
            //Player has no healing potions
            if (player.EquippedHealingPotions == 0)
            {
                TypeText($"\nYou have no healing potions equipped, you did nothing!");
            }
            //Player is at max health
            else if(player.MaxHealth == player.CurrentHealth)
            {
                TypeText($"\nYou are at max health, you did nothing!");
            }
            else
            {
                //Player uses a healing potion, checks so that it does not go above max health
                TypeText($"\nYou drank a healing potion!");
                if (player.MaxHealth - player.CurrentHealth < 10)
                {
                    int smallHealthGained = player.MaxHealth - player.CurrentHealth;
                    player.CurrentHealth += smallHealthGained;
                    TypeText($"\nRestored {smallHealthGained} Health! Current Health: {player.CurrentHealth}");
                }
                else
                {
                    player.CurrentHealth += 10;
                    TypeText($"\nRestored 10 Health! Current Health: {player.CurrentHealth}");
                }
                
                player.EquippedHealingPotions--;
            }
        }

        private void OnPlayerScan()
        {
            //See enemy stats
            TypeText($"\nScanning {enemy.Name}...");

            Console.WriteLine("\n==========");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write($"Health: ");
            Console.ResetColor();
            Console.WriteLine($"{enemy.Health}");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($"Damage: ");
            Console.ResetColor();
            Console.WriteLine($"{enemy.Damage}");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write($"Defense: ");
            Console.ResetColor();
            Console.WriteLine($"{enemy.Defense}");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"Agility: ");
            Console.ResetColor();
            Console.WriteLine($"{enemy.Agility}");
            Console.WriteLine("==========");
        }

        private void OnPlayerRetreat()
        {
            //50% to flee from battle
            if (_random.Next(0, 100) < 50)
            {
                TypeText($"\nYou successfully fleed from the {enemy.Name}.");
                state = BattleState.Loss;
            }
            else
            {
                TypeText($"\nYou were unable to get away.");
            }
        }

        private void LevelUp()
        {
            //Player levels up, choosing certain stat upgrade and increasing level up gap
            if (player.Exp > expGap)
            {
                TypeText("\nYou have gained enough EXP to level up! Choose your upgrade:");
                Console.WriteLine("\n========================");
                Console.Write($"1: ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write($"Max Health");
                Console.ResetColor();
                Console.WriteLine($" ({player.MaxHealth}) - +10");
                Console.Write($"2: ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write($"Damage");
                Console.ResetColor();
                Console.WriteLine($" ({player.Damage}) - +3");
                Console.Write($"3: ");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write($"Defense");
                Console.ResetColor();
                Console.WriteLine($" ({player.Defense}) - +2");
                Console.Write($"4: ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"Agility");
                Console.ResetColor();
                Console.WriteLine($" ({player.Agility}) - +2");
                Console.WriteLine("========================");

                //Loop until user selects valid number
                int choice = 0;
                while (choice < 1 || choice > 4)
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

                //Effects for each level upgrade decision
                switch (choice)
                {
                    //Upgrading Max Health
                    case 1:
                            player.MaxHealth += 10;
                            player.CurrentHealth += 10;
                            TypeText($"\nYour max health is now {player.MaxHealth}!");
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
                        break;
                    //Upgrading Damage
                    case 2:
                            player.Damage += 3;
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
                        break;
                    //Upgrading Defense
                    case 3:
                            player.Defense += 2;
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
                        break;
                    //Upgrading Agility
                    case 4:
                            player.Agility += 2;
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
                        break;
                }

                //Reset level gap
                player.Exp -= expGap;
                expGap = (int)(expGap * 1.2);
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