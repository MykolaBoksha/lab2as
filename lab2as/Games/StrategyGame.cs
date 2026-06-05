using GameSimulator.Hardware;

namespace GameSimulator.Games
{
    public class StrategyGame : Game
    {
        public StrategyGame(string title, HardwareSpecs reqs) : base(title, GameGenre.Strategy, reqs) { }
    }
}