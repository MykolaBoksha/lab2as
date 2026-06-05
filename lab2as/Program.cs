using System;
using System.Collections.Generic;
using GameSimulator.Core;
using GameSimulator.Games;
using GameSimulator.Hardware;

namespace GameSimulator
{
    class Program
    {
        static Game CreateGame(GameGenre genre, string title, HardwareSpecs? specs = null)
        {
            return genre switch
            {
                GameGenre.Simulator => new SimulatorGame(title, specs!),
                GameGenre.Strategy => new StrategyGame(title, specs!),
                GameGenre.OnlineCasino => new OnlineCasinoGame(title),
                _ => throw new ArgumentException("UnknownGenre")
            };
        }

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var myPcSpecs = new HardwareSpecs(6, 16, 8, 100, true);
            var pc = new Computer(myPcSpecs);
            var player = new Player(pc);

            var nfs = (SimulatorGame)CreateGame(GameGenre.Simulator, "Need for Speed: U2", new HardwareSpecs(2, 2, 1, 10, false));
            nfs.HasSteeringWheel = true;
            
            var civ = CreateGame(GameGenre.Strategy, "Civilization VI", new HardwareSpecs(4, 8, 4, 50, false));
            var casino = CreateGame(GameGenre.OnlineCasino, "Vulkan Browser Casino");

            var availableGames = new List<Game> { nfs, civ, casino };

            foreach (var game in availableGames)
            {
                game.OnStateChanged += HandleStateChange;
                try
                {
                    player.AddGame(game);
                }
                catch (Exception) { }
            }

            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("\n==================================");
                Console.WriteLine(" СИМУЛЯТОР ІГОР - ГОЛОВНЕ МЕНЮ ");
                Console.WriteLine($"Місце на диску: {pc.AvailableHdd} ГБ");
                Console.WriteLine("==================================");
                
                for (int i = 0; i < availableGames.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {availableGames[i].Title} ({availableGames[i].Genre})");
                }
                Console.WriteLine("0. Вийти з програми");
                Console.Write("\nОберіть гру (введіть номер): ");

                string? input = Console.ReadLine();
                if (!int.TryParse(input, out int gameChoice)) continue;

                if (gameChoice == 0) break;

                if (gameChoice >= 1 && gameChoice <= availableGames.Count)
                {
                    InteractWithGame(player, availableGames[gameChoice - 1]);
                }
            }
        }

        private static void InteractWithGame(Player player, Game game)
        {
            bool backToMainMenu = false;
            while (!backToMainMenu)
            {
                Console.WriteLine($"\n--- Меню гри: {game.Title} ---");
                Console.WriteLine("1. Інсталювати");
                Console.WriteLine("2. Запустити");
                Console.WriteLine("3. Грати");
                Console.WriteLine("4. Зберегти прогрес");
                Console.WriteLine("5. Завантажити збереження");
                Console.WriteLine("6. Зупинити гру");
                
                if (game is SimulatorGame) Console.WriteLine("7. Використати кермо");
                
                Console.WriteLine("0. Назад");
                Console.Write("\nОберіть дію: ");

                string? action = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (action)
                    {
                        case "1": player.InstallGame(game); break;
                        case "2": player.RunGame(game); break;
                        case "3": 
                            game.Play(); 
                            Console.WriteLine($"[Успіх] Ви граєте в {game.Title}"); 
                            break;
                        case "4": 
                            game.Save(); 
                            Console.WriteLine($"[Успіх] Прогрес гри {game.Title} збережено"); 
                            break;
                        case "5": 
                            game.Load(); 
                            Console.WriteLine($"[Успіх] Збереження {game.Title} завантажено"); 
                            break;
                        case "6": player.StopGame(game); break;
                        case "7" when game is SimulatorGame simGame:
                            simGame.UseSteeringWheel();
                            Console.WriteLine($"[Успіх] Використовується кермо у грі {game.Title}");
                            break;
                        case "0": backToMainMenu = true; break;
                    }
                }
                catch (InvalidOperationException ex)
                {
                    PrintError(ex.Message, game.Title);
                }
            }
        }

        private static void HandleStateChange(object? sender, GameEventArgs e)
        {
            if (sender is not Game game) return; 

            Console.ForegroundColor = ConsoleColor.Green;
            switch (e.StateName)
            {
                case "InstalledState": Console.WriteLine($"=> Стан змінено: {game.Title} інстальовано/зупинено."); break;
                case "RunningState": Console.WriteLine($"=> Стан змінено: {game.Title} працює."); break;
            }
            Console.ResetColor();
        }

        private static void PrintError(string errorCode, string title)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("[Помилка]: ");
            
            switch (errorCode)
            {
                case "NotEnoughSpace": Console.WriteLine($"Недостатньо місця для {title}"); break;
                case "NotInstalled": Console.WriteLine($"Гра {title} не інстальована"); break;
                case "NotRunning": Console.WriteLine($"Гра {title} не запущена"); break;
                case "AlreadyInstalled": Console.WriteLine($"Гра {title} вже інстальована"); break;
                case "AlreadyRunning": Console.WriteLine($"Гра {title} вже працює"); break;
                case "HardwareRequirementsNotMet": Console.WriteLine($"ПК не відповідає вимогам для {title}"); break;
                case "NoInternetConnection": Console.WriteLine($"Немає мережі для {title}"); break;
                case "NoSaveData": Console.WriteLine($"Немає збережень для {title}"); break;
                case "NoSteeringWheel": Console.WriteLine($"Кермо відсутнє для {title}"); break;
                case "BrowserGame": Console.WriteLine($"{title} не потребує інсталяції"); break;
                case "GenreLimitReached": Console.WriteLine($"Ліміт ігор цього жанру вичерпано"); break;
                case "AnotherGameRunning": Console.WriteLine($"Спочатку зупиніть поточну гру"); break;
                default: Console.WriteLine(errorCode); break;
            }
            Console.ResetColor();
        }
    }
}