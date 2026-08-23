using GameBase.Core;
using GameBase.Database;
using UnityEngine;

namespace Game
{
    // Composition root: validates and initializes the database before any system queries it.
    // Wire new global systems here — nowhere else.
    [DefaultExecutionOrder(-100)]
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private GameDatabase database;
        [SerializeField] private SimulationRunner simulationRunner;

        public GameDatabase Database => database;
        public SimulationRunner SimulationRunner => simulationRunner;

        private void Awake()
        {
            database.Initialize();
        }
    }
}
