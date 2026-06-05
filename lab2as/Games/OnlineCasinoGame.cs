using System;
using GameSimulator.Hardware;
using GameSimulator.States;

namespace GameSimulator.Games
{
    public class OnlineCasinoGame : Game
    {
        public OnlineCasinoGame(string title) : base(title, GameGenre.OnlineCasino, new HardwareSpecs(1, 1, 0, 0, true))
        {
            RequiresInternet = true;
            SetState(new InstalledState());
        }

        public override void Install(Computer pc) => throw new InvalidOperationException("BrowserGame");
    }
}