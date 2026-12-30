using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 13, -7);

    void LateUpdate()
    {
        if (target == null) return;
        transform.position = Vector3.Lerp(transform.position, target.position + offset, 8f * Time.unscaledDeltaTime);
        transform.rotation = Quaternion.LookRotation(-offset);
    }

    public void Snap() { if (target) transform.position = target.position + offset; }
}
