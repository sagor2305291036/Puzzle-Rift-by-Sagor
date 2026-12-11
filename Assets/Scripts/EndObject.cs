
using UnityEngine;

public class EndObject : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            LevelManager.ReportLevelEnd();
        }
    }
}
