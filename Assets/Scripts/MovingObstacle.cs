using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    void FixedUpdate()
    {
        Vector3 p = transform.position;
        p.y = 0.8f + Mathf.PingPong(Time.time * 1.5f, 2.2f);
        transform.position = p;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) GameManager.Instance.Fail();
    }
}
