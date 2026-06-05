using System;
using GameSimulator.Hardware;

namespace GameSimulator.Games
{
    public class SimulatorGame : Game
    {
        public bool HasSteeringWheel { get; set; }
        public SimulatorGame(string title, HardwareSpecs reqs) : base(title, GameGenre.Simulator, reqs) { }

        public void UseSteeringWheel()
        {
            if (!IsRunning) throw new InvalidOperationException("NotRunning");
            if (!HasSteeringWheel) throw new InvalidOperationException("NoSteeringWheel");
        }
    }
}