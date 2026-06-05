using System;
using GameSimulator.Games;
using GameSimulator.Hardware;

namespace GameSimulator.States
{
    public class UninstalledState : IGameState
    {
        public void Install(Game game, Computer pc)
        {
            if (game.Requirements.HddSpaceGb > pc.AvailableHdd)
                throw new InvalidOperationException("NotEnoughSpace");
            
            pc.ConsumeHdd(game.Requirements.HddSpaceGb);
            game.SetState(new InstalledState());
        }

        public void Start(Game game, Computer pc) => throw new InvalidOperationException("NotInstalled");
        public void Play(Game game) => throw new InvalidOperationException("NotInstalled");
        public void Save(Game game) => throw new InvalidOperationException("NotInstalled");
        public void Load(Game game) => throw new InvalidOperationException("NotInstalled");
        public void Stop(Game game) => throw new InvalidOperationException("NotRunning");
    }
}