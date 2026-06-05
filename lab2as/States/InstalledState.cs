using System;
using GameSimulator.Games;
using GameSimulator.Hardware;

namespace GameSimulator.States
{
    public class InstalledState : IGameState
    {
        public void Install(Game game, Computer pc) => throw new InvalidOperationException("AlreadyInstalled");
        
        public void Start(Game game, Computer pc)
        {
            if (pc.Specs.CpuCores < game.Requirements.CpuCores || 
                pc.Specs.RamGb < game.Requirements.RamGb || 
                pc.Specs.GpuVramGb < game.Requirements.GpuVramGb)
                throw new InvalidOperationException("HardwareRequirementsNotMet");
                
            if (game.RequiresInternet && !pc.Specs.HasInternet)
                throw new InvalidOperationException("NoInternetConnection");

            game.SetState(new RunningState());
        }

        public void Play(Game game) => throw new InvalidOperationException("NotRunning");
        public void Save(Game game) => throw new InvalidOperationException("NotRunning");
        public void Load(Game game) => throw new InvalidOperationException("NotRunning");
        public void Stop(Game game) => throw new InvalidOperationException("NotRunning");
    }
}