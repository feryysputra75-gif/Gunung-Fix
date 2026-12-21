using UnityEngine;

// Siklus siang-malam: 1 hari game = 24 menit nyata
public class WeatherSystem : MonoBehaviour
{
    public float jam = 16;
    Light matahari;
    public bool Malam => jam >= 19 || jam < 4;

    void Start()
    {
        matahari = new GameObject("Matahari").AddComponent<Light>();
        matahari.type = LightType.Directional;
        matahari.shadows = LightShadows.Soft;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        Camera.main.clearFlags = CameraClearFlags.SolidColor;
    }

    void Update()
    {
        jam = (jam + Time.deltaTime / 60) % 24;
        float t = Mathf.Sin((jam - 6) / 12 * Mathf.PI);
        float terang = Mathf.Clamp01(t * 2), senja = Mathf.Clamp01(1 - Mathf.Abs(t) * 3);
        var langit = Color.Lerp(new Color(.02f, .03f, .07f), new Color(.55f, .75f, .95f), terang);
        langit = Color.Lerp(langit, new Color(1, .45f, .25f), senja);
        Camera.main.backgroundColor = RenderSettings.fogColor = langit;
        RenderSettings.fogDensity = Mathf.Lerp(.025f, .003f, terang);
        RenderSettings.ambientLight = Color.Lerp(new Color(.1f, .1f, .18f), new Color(.45f, .45f, .5f), terang);
        matahari.transform.rotation = Quaternion.Euler(Mathf.Max(t, .15f) * 70, -40, 0);
        matahari.intensity = .15f + terang;
    }

    void OnGUI()
    {
        if (!PhotoMode.Memotret) GUI.Box(new Rect(10, 10, 220, 28), $"Jam {(int)jam:00}:{(int)(jam % 1 * 60):00}");
    }
}
