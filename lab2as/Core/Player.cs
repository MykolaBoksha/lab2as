using System;
using System.Collections.Generic;
using System.Linq;
using GameSimulator.Games;
using GameSimulator.Hardware;

namespace GameSimulator.Core
{
    public class Player
    {
        private readonly List<Game> _games = new List<Game>();
        private Game? _runningGame = null; 
        public Computer PC { get; }

        public Player(Computer pc) => PC = pc;

        public void AddGame(Game game)
        {
            if (game.Genre != GameGenre.Simulator && _games.Any(g => g.Genre == game.Genre))
                throw new InvalidOperationException("GenreLimitReached");
            
            _games.Add(game);
        }

        public void InstallGame(Game game) => game.Install(PC);

        public void RunGame(Game game)
        {
            var currentlyRunning = _games.FirstOrDefault(g => g.IsRunning);
            if (currentlyRunning != null)
            {
                if (currentlyRunning == game) throw new InvalidOperationException("AlreadyRunning");
                throw new InvalidOperationException("AnotherGameRunning");
            }
            
            game.Start(PC);
            _runningGame = game;
        }

        public void StopGame(Game game)
        {
            game.Stop();
            if (_runningGame == game) _runningGame = null;
        }
    }
}