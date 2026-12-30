using UnityEngine;

public enum GameState { Menu, LevelSelect, Playing, Paused, Win, GameOver }

[RequireComponent(typeof(LevelManager), typeof(UIManager), typeof(TimerManager))]
[RequireComponent(typeof(CheckpointManager))]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameState State { get; private set; }
    public int Falls { get; private set; }
    public int Score { get; private set; }
    public LevelManager Level { get; private set; }
    public TimerManager Timer { get; private set; }
    public CheckpointManager Checkpoint { get; private set; }

    void Awake()
    {
        Instance = this;
        Level = GetComponent<LevelManager>();
        Timer = GetComponent<TimerManager>();
        Checkpoint = GetComponent<CheckpointManager>();
    }

    void Start()
    {
        Level.Load(0);
        SetState(GameState.Menu);
    }

    void Update()
    {
        if (State == GameState.Playing && Level.Ball.transform.position.y < -5f) Fail();
    }

    public void SetState(GameState s)
    {
        State = s;
        Time.timeScale = s == GameState.Playing ? 1f : 0f;
    }

    public void StartLevel(int index)
    {
        Level.Load(index);
        Timer.ResetTimer();
        Falls = 0;
        SetState(GameState.Playing);
    }

    public void Fail()
    {
        if (State != GameState.Playing) return;
        Falls++;
        SetState(GameState.GameOver);
    }

    public void Continue()
    {
        Level.Ball.Teleport(Checkpoint.RespawnPoint);
        Level.Follow.Snap();
        SetState(GameState.Playing);
    }

    public void Win()
    {
        if (State != GameState.Playing) return;
        Score = Mathf.Max(100, 1000 * (Level.Current + 1) - (int)(Timer.Elapsed * 10) - Falls * 100);
        SetState(GameState.Win);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
