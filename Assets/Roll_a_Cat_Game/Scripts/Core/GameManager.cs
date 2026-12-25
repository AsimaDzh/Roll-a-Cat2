using UnityEngine;


public enum GameState
{
    Menu = 0,
    Playing = 1,
    Paused = 2
}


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

    public static GameManager Instance { get; private set; }
    public GameState CurrentState { get; private set; } = GameState.Menu;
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


    public void StartGame()
    {
        CurrentState = GameState.Playing;
        Time.timeScale = 1f;
        SceneLoader.Instance.Load(SceneNames.GameScene);
        if (InputManager.Instance != null)
            InputManager.Instance.EnablePlayerInput();
    }


    public void GoToMenu()
    {
        CurrentState = GameState.Menu;
        Time.timeScale = 1f;
        SceneLoader.Instance.Load(SceneNames.MainMenu);
        if (InputManager.Instance != null)
            InputManager.Instance.EnableUIInput();
    }


    public void Pause()
    {
        if (CurrentState != GameState.Playing) return;

        CurrentState = GameState.Paused;
        Time.timeScale = 0f;
        EventBus.Instance.RaiseGamePaused();
    }


    public void Resume()
    {
        if (CurrentState != GameState.Paused)
            return;

        CurrentState = GameState.Playing;
        Time.timeScale = 1f;
        EventBus.Instance.RaiseGameResumed();
    }


    public void IncreaseScore(int _scoreValue)
    {
        if (CurrentState != GameState.Playing) return;

        _player = FindAnyObjectByType<PlayerController>();
        if (_player == null) return;

        _player.playerScore += _scoreValue;
        Debug.Log($"Score increased by {_scoreValue}. Total score: {_player.playerScore}");
    }


    public void DecreaseScore(int _scoreValue)
    {
        if (CurrentState != GameState.Playing) return;

        _player = FindAnyObjectByType<PlayerController>();
        if (_player == null) return;

        _player.playerScore -= _scoreValue;
        Debug.Log($"Score decreased by {_scoreValue}. Total score: {_player.playerScore}");
    }
}
