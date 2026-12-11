
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    public Vector3 boardCenter = Vector3.zero;

    [Header("Follow")]
    public Vector3 offset = new Vector3(0f, 21f, -13f);

    [Range(0f, 1f)]
    public float followStrength = 0.55f;

    public float smoothSpeed = 4f;

    void LateUpdate()
    {
        if (target == null)
            return;

        // Sit between the board center and the player,
        // so the whole maze stays readable while still following.
        Vector3 focus = Vector3.Lerp(
            boardCenter, target.position, followStrength
        );

        focus.y = 0f;

        Vector3 desiredPosition = focus + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );

        transform.LookAt(focus);
    }
}
