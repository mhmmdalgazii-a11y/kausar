using UnityEngine;

public class UIManager : MonoBehaviour
{
    void OnGUI()
    {
        GameManager g = GameManager.Instance;
        float s = Screen.height / 450f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1));
        float w = Screen.width / s;

        if (g.State == GameState.Playing)
        {
            GUI.Box(new Rect(w / 2 - 160, 8, 320, 26), "Level " + (g.Level.Current + 1) + "   |   Waktu " + g.Timer.Formatted + "   |   Jatuh " + g.Falls);
            if (GUI.Button(new Rect(w - 90, 8, 80, 26), "Pause")) g.SetState(GameState.Paused);
            return;
        }

        GUILayout.BeginArea(new Rect(w / 2 - 110, 90, 220, 300), GUI.skin.box);
        switch (g.State)
        {
            case GameState.Menu:
                Title("BALL MAZE 3D");
                if (Btn("Play")) g.StartLevel(0);
                if (Btn("Level")) g.SetState(GameState.LevelSelect);
                if (Btn("Exit")) g.Quit();
                break;
            case GameState.LevelSelect:
                Title("Pilih Level");
                for (int i = 0; i < g.Level.Count; i++)
                    if (Btn("Level " + (i + 1))) g.StartLevel(i);
                if (Btn("Kembali")) g.SetState(GameState.Menu);
                break;
            case GameState.Paused:
                Title("PAUSE");
                if (Btn("Resume")) g.SetState(GameState.Playing);
                if (Btn("Restart")) g.StartLevel(g.Level.Current);
                if (Btn("Main Menu")) g.SetState(GameState.Menu);
                break;
            case GameState.Win:
                Title("VICTORY!");
                Title("Waktu " + g.Timer.Formatted + "  |  Skor " + g.Score);
                if (g.Level.Current < g.Level.Count - 1 && Btn("Next Level")) g.StartLevel(g.Level.Current + 1);
                if (Btn("Restart")) g.StartLevel(g.Level.Current);
                if (Btn("Main Menu")) g.SetState(GameState.Menu);
                break;
            case GameState.GameOver:
                Title("GAME OVER");
                if (Btn("Lanjut dari Checkpoint")) g.Continue();
                if (Btn("Restart")) g.StartLevel(g.Level.Current);
                if (Btn("Main Menu")) g.SetState(GameState.Menu);
                break;
        }
        GUILayout.EndArea();
    }

    void Title(string t) { GUILayout.Label("<b>" + t + "</b>", new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, richText = true }); }
    bool Btn(string t) { return GUILayout.Button(t, GUILayout.Height(34)); }
}
