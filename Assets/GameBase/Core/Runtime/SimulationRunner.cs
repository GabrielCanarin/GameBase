using UnityEngine;

namespace GameBase.Core
{
    // Bridges the Unity player loop to the pure SimulationLoop. One per scene.
    public sealed class SimulationRunner : MonoBehaviour
    {
        public SimulationLoop Loop { get; } = new SimulationLoop();

        private void Update()
        {
            Loop.Tick(Time.deltaTime);
        }
    }
}
