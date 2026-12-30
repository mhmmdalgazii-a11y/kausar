using UnityEngine;

public class LevelManager : MonoBehaviour
{
    // # dinding, . lantai, spasi lubang, S start, C checkpoint, F finish, O rintangan
    readonly string[][] maps =
    {
        new[] { "#########", "#S......#", "#######.#", "#C......#", "#.#######", "#......F#", "#########" },
        new[] { "###########", "#........F#", "#.#########", "#.........#", "#########.#", "#....C....#",
                "#.#########", "#.........#", "#########.#", "#S........#", "###########" },
        new[] { "###########", "#S...O....#", "#########.#", "#...O.....#", "#.#########", "#....C....#",
                "#########.#", "  ....O...#", "  .        ", "  ....F    " }
    };
    const float Size = 2f;

    public int Current { get; private set; }
    public int Count => maps.Length;
    public BallController Ball { get; private set; }
    public CameraFollow Follow { get; private set; }
    GameObject root;

    public void Load(int index)
    {
        Setup();
        Current = index;
        if (root) { root.SetActive(false); Destroy(root); }
        root = new GameObject("Level " + (index + 1));
        string[] map = maps[index];
        Vector3 start = Vector3.zero;

        for (int r = 0; r < map.Length; r++)
            for (int c = 0; c < map[r].Length; c++)
            {
                char t = map[r][c];
                if (t == ' ') continue;
                Vector3 p = new Vector3(c * Size, 0, (map.Length - 1 - r) * Size);
                Box("Lantai", p + Vector3.down * 0.5f, new Vector3(Size, 1, Size), Color.gray);
                if (t == '#') Box("Dinding", p + Vector3.up * 0.75f, new Vector3(Size, 1.5f, Size), Color.white);
                if (t == 'S') start = p + Vector3.up * 0.6f;
                if (t == 'C') Pad("Checkpoint", p, Color.yellow).AddComponent<CheckpointTrigger>();
                if (t == 'F') Pad("Finish", p, Color.green).AddComponent<FinishTrigger>();
                if (t == 'O')
                {
                    GameObject o = Box("Rintangan", p + Vector3.up, new Vector3(1.8f, 1.5f, 1.8f), Color.red);
                    o.GetComponent<BoxCollider>().isTrigger = true;
                    o.AddComponent<MovingObstacle>();
                }
            }

        GameManager.Instance.Checkpoint.Set(start);
        Ball.Teleport(start);
        Follow.Snap();
    }

    void Setup()
    {
        if (Ball) return;
        GameObject b = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        b.name = "Bola";
        b.tag = "Player";
        b.GetComponent<Renderer>().material.color = Color.blue;
        b.AddComponent<Rigidbody>();
        Ball = b.AddComponent<BallController>();

        Camera cam = Camera.main;
        if (!cam)
        {
            cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.gameObject.AddComponent<AudioListener>();
        }
        Follow = cam.gameObject.AddComponent<CameraFollow>();
        Follow.target = b.transform;

        if (!GameObject.Find("Directional Light"))
        {
            Light l = new GameObject("Directional Light").AddComponent<Light>();
            l.type = LightType.Directional;
            l.transform.rotation = Quaternion.Euler(50, -30, 0);
        }
    }

    GameObject Box(string name, Vector3 pos, Vector3 scale, Color color)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = name;
        g.transform.SetParent(root.transform);
        g.transform.position = pos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().material.color = color;
        return g;
    }

    GameObject Pad(string name, Vector3 p, Color color)
    {
        GameObject g = Box(name, p + Vector3.up * 0.05f, new Vector3(Size, 0.1f, Size), color);
        BoxCollider col = g.GetComponent<BoxCollider>();
        col.isTrigger = true;
        col.center = new Vector3(0, 10, 0);
        col.size = new Vector3(1, 20, 1);
        return g;
    }
}
