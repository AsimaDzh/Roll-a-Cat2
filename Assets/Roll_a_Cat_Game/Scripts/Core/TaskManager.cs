using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class TaskManager : MonoBehaviour
{
    // Task for this level: several pickups of several types
    // Tracking the number of pickups collected for each type
    // Send to other level when all pickups are collected

    public static TaskManager Instance { get; private set; }

    [SerializeField] private PickupsData.PickupType[] _taskPickupType;
    [SerializeField] private int[] _taskPickupCount;
    [SerializeField] private int[] _collectedPickupCount;
    private bool allCollected = false;
    private PlayerController _player;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this.gameObject);
    }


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
                // button to go to next level
            }
        }
    }


    public void ChangeScore(PickupsData.PickupType pickupType, int scoreValue)
    {
        bool _isTaskPickup = false;

        for (int i = 0; i < _taskPickupType.Length; i++)
        {
            if (_taskPickupType[i] == pickupType)
            {
                _isTaskPickup = true;
                break;
            }
        }
        
        if (_isTaskPickup) IncreaseScore(scoreValue);
        else DecreaseScore(scoreValue);
    }


    private void IncreaseScore(int _scoreValue)
    {
        _player = FindAnyObjectByType<PlayerController>();
        if (_player == null) return;

        _player.playerScore += _scoreValue;
        Debug.Log($"Score increased by {_scoreValue}. Total score: {_player.playerScore}");
    }


    private void DecreaseScore(int _scoreValue)
    {
        _player = FindAnyObjectByType<PlayerController>();
        if (_player == null) return;

        _player.playerScore -= _scoreValue;
        Debug.Log($"Score decreased by {_scoreValue}. Total score: {_player.playerScore}");
    }
}
