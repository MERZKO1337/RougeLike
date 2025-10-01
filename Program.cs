using System;
using System.Collections.Generic;

namespace RoguelikeGame
{
    // Оружие
    public class Weapon
    {
        public string Name { get; set; }
        public int Damage { get; set; }
        public int Durability { get; set; }
       

        public Weapon(string name, int damage, int durability)
        {
            Name = name;
            Damage = damage;
            Durability = durability;
        }

        public int Attack()
        {
            if (Durability > 0)
            {
                Durability--;
                return Damage;
            }
            return 0; // Оружие сломалось
        }

        public override string ToString()
        {
            return $"{Name} ({Damage})";
        }
    }
   
    

    // Аптечка
    public class Aid
    {
        public string Name { get; set; }
        public int HealAmount { get; set; }

        public Aid(string name, int healAmount)
        {
            Name = name;
            HealAmount = healAmount;
        }

        public override string ToString()
        {
            return $"{Name} ({HealAmount}hp)";
        }
    }

    // все персонажи
    public abstract class Character
    {
        public string Name { get; set; }
        public int CurrentHealth { get; set; }
        public int MaxHealth { get; set; }
        public Weapon Weapon { get; set; }

        protected Character(string name, int maxHealth, Weapon weapon)
        {
            Name = name;
            MaxHealth = maxHealth;
            CurrentHealth = maxHealth;
            Weapon = weapon;
        }

        public virtual int Attack()
        {
            return Weapon?.Attack() ?? 5; // Базовый урон, если оружия нет
        }

        public void TakeDamage(int damage)
        {
            CurrentHealth -= damage;
            if (CurrentHealth < 0) CurrentHealth = 0;
        }

        public void Heal(int amount)
        {
            CurrentHealth += amount;
            if (CurrentHealth > MaxHealth) CurrentHealth = MaxHealth;
        }

        public bool IsAlive => CurrentHealth > 0;
    }

    // Игрок
    public class Player : Character
    {
        public Aid AidKit { get; set; }
        public int Score { get; set; }

        public Player(string name, int maxHealth, Weapon weapon, Aid aidKit)
            : base(name, maxHealth, weapon)
        {
            AidKit = aidKit;
            Score = 0;
        }

        public void UseAidKit()
        {
            if (AidKit != null)
            {
                Heal(AidKit.HealAmount);
                AidKit = null; // Аптечка используется один раз
            }
        }

        public bool HasAidKit => AidKit != null;

        public override string ToString()
        {
            return $"{Name} ({CurrentHealth}hp)";
        }
    }

    // Противник
    public class Enemy : Character
    {
        public Enemy(string name, int maxHealth, Weapon weapon)
            : base(name, maxHealth, weapon)
        {
        }

        public override string ToString()
        {
            return $"{Name} ({CurrentHealth}hp)";
        }
    }

    // Классы

    public class Game
    {
        private Player player;
        private Random random;
        private List<string> enemyNames;
        private List<string> weaponNames;
        private List<string> aidNames;

        public Game()
        {
            random = new Random();
            InitializeNames();
        }

        private void InitializeNames()
        {
            enemyNames = new List<string>
            {
                "Гоблин", "Орк", "Скелет", "Топтыжка",
                "Демон", "Волк", "Зузлик", "Призрак"
            };

            weaponNames = new List<string>
            {
                "Меч", "Топор", "Лук", "Кинжал", "Моргенштерн",
                "Экскалибур", "Кувалда", "Копье", "Утигатана"
            };

            aidNames = new List<string>
            {
                "малая аптечка", "средняя аптечка", "большая аптечка"
            };

        }

        public void Start()
        {
            Console.WriteLine("Добро пожаловать, воин!");
            Console.WriteLine("Назови себя:");
            Console.Write("> ");
            string playerName = Console.ReadLine();

            // Создание случайного оружия для игрока
            Weapon playerWeapon = GenerateRandomWeapon();
            Aid playerAid = GenerateRandomAid();

            player = new Player(playerName, 100, playerWeapon, playerAid);

            Console.WriteLine($"\nВаше имя **{player.Name}**!");
            Console.WriteLine($"Вам был ниспослан {player.Weapon}, а также **{player.AidKit}**.");
            Console.WriteLine($"У вас {player.CurrentHealth}hp.\n");

            GameLoop();
        }

        private void GameLoop()
        {
            int enemyCount = 0;

            while (player.IsAlive)
            {
                enemyCount++;
                Enemy enemy = GenerateRandomEnemy();

                Console.WriteLine($"*{player.Name}* встречает врага *{enemy}*, у врага на поясе сияет оружие *{enemy.Weapon}*");

                FightEnemy(enemy);

                if (player.IsAlive)
                {
                    player.Score += 10 * enemyCount; // Больше очков за сильных врагов
                    Console.WriteLine($"\nПобеда! Вы получили {10 * enemyCount} очков. Общий счет: {player.Score}\n");
                }
            }

            GameOver();
        }

        private void FightEnemy(Enemy enemy)
        {
            while (enemy.IsAlive && player.IsAlive)
            {
                Console.WriteLine("Что вы будете делать?");
                Console.WriteLine("1. Ударить");
                Console.WriteLine("2. Пропустить ход");
                if (player.HasAidKit)
                {
                    Console.WriteLine("3. Использовать аптечку");
                }

                Console.Write("> ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        PlayerAttack(enemy);
                        break;
                    case "2":
                        Console.WriteLine($"**{player.Name}** пропускает ход");
                        break;
                    case "3" when player.HasAidKit:
                        player.UseAidKit();
                        Console.WriteLine($"**{player.Name}** использовал аптечку");
                        Console.WriteLine($"У противника {enemy.CurrentHealth}hp, у вас {player.CurrentHealth}hp");
                        break;
                    default:
                        Console.WriteLine("Неверный выбор! Пропускаем ход.");
                        break;
                }

                // Противник атакует, если еще жив
                if (enemy.IsAlive && player.IsAlive && choice != "2")
                {
                    EnemyAttack(enemy);
                }
            }
        }

        private void PlayerAttack(Enemy enemy)
        {
            int damage = player.Attack();
            enemy.TakeDamage(damage);
            Console.WriteLine($"**{player.Name}** ударил противника **{enemy.Name}**");
            Console.WriteLine($"У противника {enemy.CurrentHealth}hp, у вас {player.CurrentHealth}hp");
        }

        private void EnemyAttack(Enemy enemy)
        {
            int damage = enemy.Attack();
            player.TakeDamage(damage);
            Console.WriteLine($"Противник **{enemy.Name}** ударил вас!");
            Console.WriteLine($"У противника {enemy.CurrentHealth}hp, у вас {player.CurrentHealth}hp");
        }

        private Weapon GenerateRandomWeapon()
        {
            string name = weaponNames[random.Next(weaponNames.Count)];
            int damage = random.Next(5, 25);
            int durability = random.Next(5, 15);
            return new Weapon(name, damage, durability);
        }

        private Aid GenerateRandomAid()
        {
            string name = aidNames[random.Next(aidNames.Count)];
            int healAmount = random.Next(10, 30);
            return new Aid(name, healAmount);
        }

        private Enemy GenerateRandomEnemy()
        {
            string name = enemyNames[random.Next(enemyNames.Count)];
            int health = random.Next(30, 80);
            Weapon weapon = GenerateRandomWeapon();
            return new Enemy(name, health, weapon);
        }

        private void GameOver()
        {
            Console.WriteLine("\n ВЫ ПОГИБЛИ");
            Console.WriteLine($"Ваш итоговый счет: {player.Score}");
          
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Game game = new Game();
            game.Start();
        }
    }
}