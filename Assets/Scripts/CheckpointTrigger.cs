using UnityEngine;

public class CheckpointTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        GameManager.Instance.Checkpoint.Set(new Vector3(transform.position.x, 0.6f, transform.position.z));
        GetComponent<Renderer>().material.color = Color.cyan;
    }
}
