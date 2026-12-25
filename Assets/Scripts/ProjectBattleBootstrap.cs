using UnityEngine;

// Construye una arena jugable con primitivas para que el proyecto arranque sin assets externos.
public class ProjectBattleBootstrap : MonoBehaviour
{
    private void Start()
    {
        if (GameObject.FindGameObjectWithTag("Player") != null) return;

        CreateMaterial("Arena", new Color(0.20f, 0.30f, 0.20f));
        CreateMaterial("Player", new Color(0.15f, 0.55f, 0.95f));
        CreateMaterial("Enemy", new Color(0.85f, 0.20f, 0.16f));
        CreateMaterial("Wall", new Color(0.32f, 0.34f, 0.38f));
        CreateMaterial("Zone", new Color(0.15f, 0.55f, 1f));

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Arena Ground";
        ground.transform.localScale = new Vector3(18f, 1f, 18f);
        ground.GetComponent<Renderer>().material = MaterialFor("Arena");

        for (int i = 0; i < 12; i++)
        {
            float angle = i * Mathf.PI * 2f / 12f;
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "Arena Cover " + (i + 1);
            wall.transform.position = new Vector3(Mathf.Sin(angle) * 22f, 1f, Mathf.Cos(angle) * 22f);
            wall.transform.localScale = new Vector3(4f, 2f, 2f);
            wall.transform.rotation = Quaternion.Euler(0f, i * 30f, 0f);
            wall.GetComponent<Renderer>().material = MaterialFor("Wall");
        }

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 1.1f, 0f);
        player.GetComponent<Renderer>().material = MaterialFor("Player");
        CapsuleCollider oldCollider = player.GetComponent<CapsuleCollider>();
        Destroy(oldCollider);
        CharacterController character = player.AddComponent<CharacterController>();
        character.height = 2f;
        character.radius = 0.45f;
        player.AddComponent<Health>();
        player.AddComponent<MobileControlsUI>();
        PlayerController controller = player.AddComponent<PlayerController>();

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<AudioListener>();
        camera.fieldOfView = 70f;
        controller.cameraTransform = cameraObject.transform;

        GameObject zone = new GameObject("Battle Zone");
        zone.transform.position = Vector3.zero;
        GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ring.name = "Zone Visual";
        ring.transform.SetParent(zone.transform, false);
        ring.transform.localScale = new Vector3(160f, 0.025f, 160f);
        ring.GetComponent<Renderer>().material = MaterialFor("Zone");
        Collider ringCollider = ring.GetComponent<Collider>();
        ringCollider.enabled = false;
        ShrinkingBattleZone shrinking = zone.AddComponent<ShrinkingBattleZone>();
        shrinking.zoneVisual = ring.transform;

        GameObject manager = new GameObject("Game Manager");
        manager.AddComponent<GameManager>();

        for (int i = 0; i < 5; i++)
        {
            float angle = i * Mathf.PI * 2f / 5f;
            GameObject bot = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            bot.name = "Training Opponent " + (i + 1);
            bot.transform.position = new Vector3(Mathf.Sin(angle) * 12f, 1f, Mathf.Cos(angle) * 12f);
            bot.GetComponent<Renderer>().material = MaterialFor("Enemy");
            bot.AddComponent<Health>();
            bot.AddComponent<TrainingBot>();
        }

        Debug.Log("Project Battle 0.1: arena creada. ¡Buena partida!");
    }

    private static Material MaterialFor(string key)
    {
        return Resources.Load<Material>("PB_" + key);
    }

    private static void CreateMaterial(string key, Color color)
    {
        // Los materiales se asignan directamente a los renderers al crear cada objeto.
        if (MaterialCache.Get(key) != null) return;
        MaterialCache.Set(key, new Material(Shader.Find("Standard")) { color = color });
    }

    private static class MaterialCache
    {
        private static readonly System.Collections.Generic.Dictionary<string, Material> cache =
            new System.Collections.Generic.Dictionary<string, Material>();
        public static Material Get(string key) => cache.ContainsKey(key) ? cache[key] : null;
        public static void Set(string key, Material material) => cache[key] = material;
    }

    private static Material MaterialForCached(string key) => MaterialCache.Get(key);
}
