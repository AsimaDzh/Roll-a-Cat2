using UnityEngine;
using UnityEngine.InputSystem;

public class BootstrapManager : MonoBehaviour
{
    private static bool _isInitialized;


    private void Awake()
    {
        if (_isInitialized)
        {
            Destroy(gameObject);
            return;
        }

        _isInitialized = true;
        DontDestroyOnLoad(gameObject);

        CreateGameManager();
        CreateSceneLoader();
        CreateEventBus();
        CreateInputManager();

        SceneLoader.Instance.Load(SceneNames.MainMenu);
    }


    private void CreateGameManager()
    {
        GameManager existing = FindAnyObjectByType<GameManager>();
        if (existing != null)
        {
            DontDestroyOnLoad(existing.gameObject);
            return;
        }

        GameObject go = new GameObject("GameManager");
        go.AddComponent<GameManager>();
        DontDestroyOnLoad(go);
    }


    private void CreateSceneLoader()
    {
        SceneLoader existing = FindAnyObjectByType<SceneLoader>();
        if (existing != null)
        {
            DontDestroyOnLoad(existing.gameObject);
            return;
        }

        GameObject go = new GameObject("SceneLoader");
        go.AddComponent<SceneLoader>();
        DontDestroyOnLoad(go);
    }


    private void CreateEventBus()
    {
        EventBus existing = FindAnyObjectByType<EventBus>();
        if (existing != null)
        {
            DontDestroyOnLoad(existing.gameObject);
            return;
        }

        GameObject go = new GameObject("EventBus");
        go.AddComponent<EventBus>();
        DontDestroyOnLoad(go);
    }


    private void CreateInputManager()
    {
        InputManager existing = FindAnyObjectByType<InputManager>();
        if (existing != null)
        {
            DontDestroyOnLoad(existing.gameObject);
            return;
        }
        GameObject go = new GameObject("InputManager");
        InputManager inputManager = go.AddComponent<InputManager>();
        inputManager.inputActions = Resources.Load<InputActionAsset>("PlayerInput");

        if (inputManager.inputActions == null)
            Debug.LogError("BootstrapManager: Failed to load PlayerInputAction asset from Resources folder");

        DontDestroyOnLoad(go);
    }
}
