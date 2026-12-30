using UnityEngine;

public class TimerManager : MonoBehaviour
{
    public float Elapsed { get; private set; }
    void Update() { if (GameManager.Instance.State == GameState.Playing) Elapsed += Time.deltaTime; }
    public void ResetTimer() { Elapsed = 0; }
    public string Formatted => string.Format("{0:00}:{1:00.0}", (int)Elapsed / 60, Elapsed % 60);
}
