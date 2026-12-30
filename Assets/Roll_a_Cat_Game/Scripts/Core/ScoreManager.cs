using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class ScoreManager : MonoBehaviour
{
    private int _playerScore = 0;


    private void Start()
    {
        if (GameManager.Instance.CurrentState != GameState.Playing) return;
    }


    public void ChangeScore(PickupsData.PickupType pickupType, int scoreValue)
    {
        bool _isTaskPickup = false;

        for (int i = 0; i < TaskManager.Instance._taskPickupType.Length; i++)
        {
            if (TaskManager.Instance._taskPickupType[i] == pickupType)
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
        _playerScore += _scoreValue;
        Debug.Log($"Score increased by {_scoreValue}. Total score: {_playerScore}");
    }


    private void DecreaseScore(int _scoreValue)
    {
        _playerScore -= _scoreValue;
        Debug.Log($"Score decreased by {_scoreValue}. Total score: {_playerScore}");
    }
}
