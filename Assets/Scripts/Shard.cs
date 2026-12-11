
using UnityEngine;

public class Shard : MonoBehaviour
{
    void Start()
    {
        if (PointManager.instance != null)
            PointManager.instance.RegisterShard();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (PointManager.instance != null)
                PointManager.instance.AddPoint();

            Destroy(gameObject);
        }
    }
}
