using UnityEngine;

[CreateAssetMenu(fileName = "PickupsData", menuName = "Data/PickupsData")]
public class PickupsData : ScriptableObject
{
    public PickupType pickupType;
    public int scoreValue = 100;

    public enum PickupType
    {
        Marshmallow = 0,
        Marmelade = 1,
        Cookie = 2,
    }
}
