using GameSimulator.Games;
using GameSimulator.Hardware;

namespace GameSimulator.States
{
    public interface IGameState
    {
        void Install(Game game, Computer pc);
        void Start(Game game, Computer pc);
        void Play(Game game);
        void Save(Game game);
        void Load(Game game);
        void Stop(Game game);
    }
}