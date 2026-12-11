
using UnityEngine;

public class Spinner : MonoBehaviour
{
    [Header("Spin")]
    public Vector3 spinAxis = Vector3.up;
    public float spinSpeed = 60f;

    [Header("Bob")]
    public float bobHeight = 0f;
    public float bobSpeed = 2f;

    private Vector3 startLocalPosition;
    private float bobOffset;

    void Start()
    {
        startLocalPosition = transform.localPosition;
        bobOffset = Random.Range(0f, 10f);
    }

    void Update()
    {
        transform.Rotate(
            spinAxis * spinSpeed * Time.deltaTime,
            Space.Self
        );

        if (bobHeight > 0f)
        {
            float bob = Mathf.Sin(
                (Time.time + bobOffset) * bobSpeed
            ) * bobHeight;

            transform.localPosition = startLocalPosition +
                Vector3.up * bob;
        }
    }
}
