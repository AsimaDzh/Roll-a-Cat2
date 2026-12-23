using UnityEngine;

public class TaskManager : MonoBehaviour
{
    // Task for this level: several pickups of several types
    // Tracking the number of pickups collected for each type
    // Send to other level when all pickups are collected

    [SerializeField] private PickupsData.PickupType[] _taskPickupType;
    [SerializeField] private int[] _taskPickupCount;
}
