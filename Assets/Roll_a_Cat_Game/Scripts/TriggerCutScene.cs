using UnityEngine;

public class TriggerCutScene : MonoBehaviour
{
    
    public GameObject cutSceneToPlay;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            cutSceneToPlay.SetActive(true);
        }
    }
}
