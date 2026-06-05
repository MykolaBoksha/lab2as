using System;
using GameSimulator.Games;
using GameSimulator.Hardware;

namespace GameSimulator.States
{
    public class RunningState : IGameState
    {
        public void Install(Game game, Computer pc) => throw new InvalidOperationException("AlreadyInstalled");
        public void Start(Game game, Computer pc) => throw new InvalidOperationException("AlreadyRunning");
        
        public void Play(Game game) { }
        
        public void Save(Game game)
        {
            game.HasSaveFile = true;
        }
        
        public void Load(Game game)
        {
            if (!game.HasSaveFile) throw new InvalidOperationException("NoSaveData");
        }

        public void Stop(Game game)
        {
            game.SetState(new InstalledState());
        }
    }
}