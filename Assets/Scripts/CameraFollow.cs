using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothTime = 0.15f;
    [SerializeField] private float minX, maxX, minZ, maxZ;

    private Vector3 offset;
    private Vector3 velocity;

    void Awake()
    {
        offset = transform.position - target.position;
    }

    private Vector3 GetDesiredPosition()
    {
        Vector3 pos = target.position + offset;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.z = Mathf.Clamp(pos.z, minZ, maxZ);
        return pos;
    }

    void LateUpdate()
    {
        transform.position = Vector3.SmoothDamp(
            transform.position, GetDesiredPosition(), ref velocity, smoothTime);
    }

    public void SnapToTarget()
    {
        velocity = Vector3.zero;
        transform.position = GetDesiredPosition();
    }
}