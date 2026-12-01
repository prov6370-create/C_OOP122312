using System;
using System.Text;

namespace HunterGame
{
    class Hunter
    {
        public string Name { get; }
        public int Health { get; private set; }
        public int Gold { get; private set; }
        public int Arrows { get; private set; }
        public int PreyCount { get; private set; }

        public bool IsAlive => Health > 0;

        public Hunter(string name, int health, int gold, int arrows)
        {
            Name = name;
            Health = health;
            Gold = gold;
            Arrows = arrows;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"[{Name}] Здоров'я: {Health} | Золото: {Gold} | Стріли: {Arrows} | Здобич: {PreyCount}");
        }

        public void BuyArrows(int amount, int price)
        {
            int cost = amount * price;

            if (cost > Gold)
            {
                Console.WriteLine($"{Name} не має достатньо золота для покупки!");
                return;
            }

            Gold -= cost;
            Arrows += amount;
            Console.WriteLine($"{Name} купує {amount} стріл за {cost} золота.");
        }

        public void Hunt(Random random)
        {
            if (!IsAlive)
            {
                Console.WriteLine($"{Name} занадто виснажений для полювання.");
                return;
            }

            if (Arrows <= 0)
            {
                Console.WriteLine($"{Name} не має стріл для полювання.");
                return;
            }

            Arrows--;
            int damage = random.Next(5, 16);
            Health -= damage;

            // ймовірність влучання 65%
            if (random.Next(1, 101) > 65)
            {
                Console.WriteLine($"{Name} промахується. Втрачено {damage} здоров'я.");
                return;
            }

            int reward = random.Next(15, 31);
            PreyCount++;
            Gold += reward;
            Console.WriteLine($"{Name} влучає! Здобуто тушку та {reward} монет. Втрачено {damage} здоров'я.");
        }
    }

    class Program
    {
        private const int ArrowPrice = 4;

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Random random = new Random();

            Hunter player = new Hunter("Гравець", 100, 20, 5);
            Hunter bot = new Hunter("Суперник", 100, 20, 5);

            Console.WriteLine("=== ПОЧАТОК ЗМАГАННЯ ===");
            ShowBoth(player, bot);
            Console.WriteLine("========================\n");

            Play(player, bot, random);

            Console.WriteLine("=== РЕЗУЛЬТАТИ ЗМАГАННЯ ===");
            ShowBoth(player, bot);
            Console.WriteLine("===========================\n");

            ShowWinner(player, bot);
        }

        static void Play(Hunter player, Hunter bot, Random random)
        {
            while (player.IsAlive && bot.IsAlive)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        player.Hunt(random);
                        BotTurn(bot, random);
                        break;
                    case "2":
                        player.BuyArrows(1, ArrowPrice);
                        BotTurn(bot, random);
                        break;
                    case "3":
                        ShowBoth(player, bot);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невідома команда. Спробуйте ще раз.");
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("Оберіть дію:");
            Console.WriteLine("1 - Піти на полювання");
            Console.WriteLine($"2 - Купити 1 стрілу (Ціна: {ArrowPrice} золота)");
            Console.WriteLine("3 - Показати статус обох мисливців");
            Console.WriteLine("0 - Завершити змагання та підбити підсумки");
            Console.Write("Ваш вибір: ");
        }

        static void BotTurn(Hunter bot, Random random)
        {
            if (bot.Arrows <= 0 && bot.Gold >= ArrowPrice)
                bot.BuyArrows(1, ArrowPrice);
            else
                bot.Hunt(random);

            Console.WriteLine();
        }

        static void ShowBoth(Hunter first, Hunter second)
        {
            first.ShowInfo();
            second.ShowInfo();
        }

        static void ShowWinner(Hunter player, Hunter bot)
        {
            if (player.PreyCount != bot.PreyCount)
            {
                Hunter winner = player.PreyCount > bot.PreyCount ? player : bot;
                Console.WriteLine($"Переможець: {winner.Name}!");
            }
            else if (player.Gold != bot.Gold)
            {
                Hunter winner = player.Gold > bot.Gold ? player : bot;
                Console.WriteLine($"Нічия за здобиччю. Переможець за золотом: {winner.Name}!");
            }
            else
            {
                Console.WriteLine("Абсолютна нічия!");
            }
        }
    }
}
