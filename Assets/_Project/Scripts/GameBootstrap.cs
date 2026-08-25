using System;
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
            if (database == null)
            {
                throw new InvalidOperationException(
                    $"GameBootstrap on '{name}' has no GameDatabase assigned. Assign Assets/_Project/Data/GameDatabase.asset in the Inspector.");
            }

            if (simulationRunner == null)
            {
                Debug.LogWarning($"GameBootstrap on '{name}' has no SimulationRunner assigned: nothing will tick.", this);
            }

            database.Initialize();
        }
    }
}
