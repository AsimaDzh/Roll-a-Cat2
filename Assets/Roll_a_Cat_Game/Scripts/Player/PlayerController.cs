using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public int playerScore = 0;

    [SerializeField] private float _speed;
    private Rigidbody _rb;
    private float _movementX;
    private float _movementY;
    private string _pickupTag = "Pickup";


    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }


    public void OnMove(InputAction.CallbackContext context)
    {
        Vector2 _movementInput = context.ReadValue<Vector2>();

        _movementX = _movementInput.x;
        _movementY = _movementInput.y;
    }


    private void FixedUpdate()
    {
        Vector3 _movement = new Vector3(_movementX, 0, _movementY).normalized;
        _rb.AddForce(_movement * _speed);
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(_pickupTag))
        {
            ScoreManager _scoreManager = FindAnyObjectByType<ScoreManager>();
            
            PickupsBase _pickup = other.GetComponent<PickupsBase>();
            PickupsData.PickupType _pickupType = _pickup._pickupData.pickupType;
            int _pickupValue = _pickup._pickupData.scoreValue;

            TaskManager.Instance.CollectPickup(_pickupType);
            _scoreManager.ChangeScore(_pickupType, _pickupValue);

            Debug.Log($"Collected pickup of type: {_pickupType}");
            Destroy(other.gameObject);
        }
    }

    // Collect pickups and send to TaskManager
    // If collected pickups are not same type as task pickups, tell GameManager to decrease score
}
