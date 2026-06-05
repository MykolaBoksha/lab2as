using System;
using GameSimulator.Hardware;
using GameSimulator.States;

namespace GameSimulator.Games
{
    public class GameEventArgs : EventArgs
    {
        public string StateName { get; }
        public GameEventArgs(string stateName) => StateName = stateName;
    }

    public abstract class Game
    {
        public string Title { get; }
        public GameGenre Genre { get; }
        public HardwareSpecs Requirements { get; }
        public bool RequiresInternet { get; protected set; }
        public bool HasSaveFile { get; set; } = false;
        public bool IsRunning => _state is RunningState;

        private IGameState _state;

        public event EventHandler<GameEventArgs>? OnStateChanged;

        protected Game(string title, GameGenre genre, HardwareSpecs reqs)
        {
            Title = title;
            Genre = genre;
            Requirements = reqs;
            _state = new UninstalledState();
        }

        public void SetState(IGameState state)
        {
            _state = state;
            OnStateChanged?.Invoke(this, new GameEventArgs(state.GetType().Name));
        }

        public virtual void Install(Computer pc) => _state.Install(this, pc);
        public void Start(Computer pc) => _state.Start(this, pc);
        public void Play() => _state.Play(this);
        public void Save() => _state.Save(this);
        public void Load() => _state.Load(this);
        public void Stop() => _state.Stop(this);
    }
}