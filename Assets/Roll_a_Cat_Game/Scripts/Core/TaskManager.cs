using UnityEngine;

public class TaskManager : MonoBehaviour
{
    // Task for this level: several pickups of several types
    // Tracking the number of pickups collected for each type
    // Send to other level when all pickups are collected

    [SerializeField] private PickupsData.PickupType[] _taskPickupType;
    [SerializeField] private int[] _taskPickupCount;
    private bool allCollected = false;


    public void CollectPickup(PickupsData.PickupType pickupType)
    {
        for (int i = 0; i < _taskPickupType.Length; i++)
        {
            if (_taskPickupType[i] == pickupType)
            {
                _taskPickupCount[i]++;
                break;
            }
        }
        allCollected = true;
    }


    private void Update()
    {
        for (int i = 0; i < _taskPickupCount.Length; i++)
        {
            if (_taskPickupCount[i] <= 0)
            {
                allCollected = false;
                break;
            }
        }
        if (allCollected)
        {
            // Send to other level
            Debug.Log("All pickups collected!");
        }
    }
}
