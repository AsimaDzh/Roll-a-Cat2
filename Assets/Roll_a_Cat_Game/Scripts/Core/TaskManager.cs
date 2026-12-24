using UnityEngine;

public class TaskManager : MonoBehaviour
{
    // Task for this level: several pickups of several types
    // Tracking the number of pickups collected for each type
    // Send to other level when all pickups are collected

    [SerializeField] private PickupsData.PickupType[] _taskPickupType;
    [SerializeField] private int[] _taskPickupCount;
    [SerializeField] private int[] _collectedPickupCount;
    private bool allCollected = false;


    private void Start()
    {
        if (_taskPickupType.Length != _taskPickupCount.Length)
            Debug.LogError("Pickup types and counts arrays must have the same length.");

        _collectedPickupCount = new int[_taskPickupType.Length];
        for (int i = 0; i < _collectedPickupCount.Length; i++)
            _collectedPickupCount[i] = 0;
    }


    public void CollectPickup(PickupsData.PickupType pickupType)
    {
        for (int i = 0; i < _taskPickupType.Length; i++)
        {
            if (_taskPickupType[i] == pickupType)
            {
                _collectedPickupCount[i]++;
                Debug.Log($"Collected pickup of type: {pickupType}. Total collected: {_collectedPickupCount[i]}");
                break;
            }
        }
    }


    private void Update()
    {
        if (!allCollected)
        {
            for (int i = 0; i < _taskPickupCount.Length; i++)
            {
                if (_collectedPickupCount[i] < _taskPickupCount[i])
                {
                    allCollected = false;
                    break;
                }
                allCollected = true;
            }

            if (allCollected)
            {
                Debug.Log("All pickups collected!");
            }
        }
    }
}
