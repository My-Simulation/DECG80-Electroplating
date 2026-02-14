using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewHeatSimulationData", menuName = "HeatSimulation/SimulationData")]
public class Game : ScriptableObject
{
    public string simulationName;
    public string simulationIntroduction;
    public List<Vector3> ArrowLocations;
    public float timeForLastAnimation;
}