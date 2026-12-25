using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Instantiate and manage the player and pickups
    // Track score for pickups
    // If player collected pickups are not same type as task pickups, dicrease score
    // Give results in other scene:
    // If player didn't collect all pickups, show bad result
    // If player collected all pickups but score were dicreased, show normal result
    // If player collected all pickups give good result
    // If player collected all pickups and bonuses, show best result

    private PlayerController _player;


    private void Awake()
    {
        
    }
    

    public void IncreaseScore(int _scoreValue)
    {
        _player = FindAnyObjectByType<PlayerController>();
        if (_player == null) return;

        _player.playerScore += _scoreValue;
        Debug.Log($"Score increased by {_scoreValue}. Total score: {_player.playerScore}");
    }


    public void DecreaseScore(int _scoreValue)
    {
        _player = FindAnyObjectByType<PlayerController>();
        if (_player == null) return;

        _player.playerScore -= _scoreValue;
        Debug.Log($"Score decreased by {_scoreValue}. Total score: {_player.playerScore}");
    }
}
