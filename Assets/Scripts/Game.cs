using UnityEngine;

// Titik masuk game: berjalan otomatis, mengatur lobby dan memulai pendakian
public class Game : MonoBehaviour
{
    CustomizationManager baju;
    MountainManager gunung;
    bool lobby = true;

    [RuntimeInitializeOnLoadMethod]
    static void Mulai() => new GameObject("Game").AddComponent<Game>();

    public static GameObject Benda(PrimitiveType t, Vector3 pos, Vector3 skala, Color warna, Transform induk = null)
    {
        var o = GameObject.CreatePrimitive(t);
        Destroy(o.GetComponent<Collider>());
        o.transform.SetParent(induk, false);
        o.transform.localPosition = pos;
        o.transform.localScale = skala;
        var m = new Material(Resources.Load<Material>("dasar")) { color = warna };
        m.enableInstancing = true;
        o.GetComponent<Renderer>().sharedMaterial = m;
        return o;
    }

    void Start()
    {
        baju = gameObject.AddComponent<CustomizationManager>();
        gunung = gameObject.AddComponent<MountainManager>();
        var cam = new GameObject("Kamera").AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.farClipPlane = 1500;
        cam.transform.position = new Vector3(0, 1.5f, -4);
        baju.Buat(null);
    }

    void OnGUI()
    {
        if (!lobby) return;
        GUI.skin.button.fontSize = Screen.height / 28;
        float w = Screen.width * 0.36f, h = Screen.height * 0.11f;
        GUILayout.BeginArea(new Rect(20, 20, w, Screen.height - 40));
        var g = MountainManager.Data[gunung.pilihan];
        if (GUILayout.Button($"Gunung: {g.nama} ({g.mdpl} mdpl)", GUILayout.Height(h)))
            gunung.pilihan = (gunung.pilihan + 1) % MountainManager.Data.Length;
        baju.Menu(h);
        if (GUILayout.Button("MULAI MENDAKI", GUILayout.Height(h)))
        {
            lobby = false;
            Destroy(baju.model);
            gunung.Bangun();
            var p = new GameObject("Pemain").AddComponent<PlayerController>();
            p.transform.position = gunung.Titik(0, -180) + Vector3.up * 2;
            baju.Buat(p.transform);
            p.model = baju.model.transform;
            var cuaca = gameObject.AddComponent<WeatherSystem>();
            gameObject.AddComponent<HorrorManager>().Siapkan(cuaca, p.transform, gunung);
            gameObject.AddComponent<PhotoMode>();
        }
        GUILayout.EndArea();
    }
}
