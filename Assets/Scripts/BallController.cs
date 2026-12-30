using UnityEngine;
#if !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class BallController : MonoBehaviour
{
    public float force = 15f;
    Rigidbody rb;
    Vector3 input;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
#if UNITY_6000_0_OR_NEWER
        rb.linearDamping = 2f;
#else
        rb.drag = 2f;
#endif
    }

    void Update()
    {
        float x = 0, z = 0;
#if ENABLE_LEGACY_INPUT_MANAGER
        x = Input.GetAxisRaw("Horizontal");
        z = Input.GetAxisRaw("Vertical");
#else
        var k = Keyboard.current;
        if (k != null)
        {
            if (k.aKey.isPressed || k.leftArrowKey.isPressed) x -= 1;
            if (k.dKey.isPressed || k.rightArrowKey.isPressed) x += 1;
            if (k.sKey.isPressed || k.downArrowKey.isPressed) z -= 1;
            if (k.wKey.isPressed || k.upArrowKey.isPressed) z += 1;
        }
#endif
        input = new Vector3(x, 0, z).normalized;
    }

    void FixedUpdate() { rb.AddForce(input * force, ForceMode.Acceleration); }

    public void Teleport(Vector3 pos)
    {
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector3.zero;
#else
        rb.velocity = Vector3.zero;
#endif
        rb.angularVelocity = Vector3.zero;
        rb.position = pos;
        transform.position = pos;
    }
}
