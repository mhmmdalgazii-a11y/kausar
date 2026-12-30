using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public Vector3 RespawnPoint { get; private set; }
    public void Set(Vector3 point) { RespawnPoint = point; }
}
