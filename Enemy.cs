namespace Emberbound
{
    public class Enemy : IEnemy
    {
        protected string name;
        protected int health;
        protected int maxHealth;
        protected int damage;
        protected int defense;
        protected int agility;
        protected int coins;
        protected int exp;

        public Enemy(string name, int health, int maxHealth, int damage, int defense, int agility, int coins, int exp)
        {
            Name = name;
            Health = health;
            MaxHealth = maxHealth;
            Damage = damage;
            Defense = defense;
            Agility = agility;
            Coins = coins;
            Exp = exp;
        }

        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new System.Exception("Player name cannot be empty.");
                }
                name = value;
            }
        }

        public int Health
        {
            get => health;
            set
            {
                health = value;
            }
        }

        public int MaxHealth
        {
            get => maxHealth;
            set
            {
                if (value < 0)
                {
                    throw new System.Exception("Max Health cannot be negative.");
                }
                maxHealth = value;
            }
        }

        public int Damage
        {
            get => damage;
            set
            {
                if (value < 0)
                {
                    throw new System.Exception("Damage cannot be negative.");
                }
                damage = value;
            }
        }

        public int Defense
        {
            get => defense;
            set
            {
                if (value < 0)
                {
                    throw new System.Exception("Defense cannot be negative.");
                }
                defense = value;
            }
        }

        public int Agility
        {
            get => agility;
            set
            {
                if (value < 0)
                {
                    throw new System.Exception("Agility cannot be negative.");
                }
                agility = value;
            }
        }

        public int Coins
        {
            get => coins;
            set
            {
                if (value < 0)
                {
                    throw new System.Exception("Coins cannot be negative.");
                }
                coins = value;
            }
        }

        public int Exp
        {
            get => exp;
            set
            {
                if (value < 0)
                {
                    throw new System.Exception("EXP cannot be negative.");
                }
                exp = value;
            }
        }
    }
}