using UnityEngine;

// Membuat terrain, hutan, tiga jalur, dan pos pendakian
public class MountainManager : MonoBehaviour
{
    public static readonly (string nama, int mdpl)[] Data = {
        ("Semeru", 3676), ("Rinjani", 3726), ("Merapi", 2930), ("Everest", 8848), ("Fuji", 3776),
        ("Kilimanjaro", 5895), ("Matterhorn", 4478), ("Cotopaxi", 5897), ("Denali", 6190), ("Aconcagua", 6961) };
    static readonly float[] arah = { 180, 0, 90 };
    static readonly string[] jalur = { "DEPAN", "BELAKANG", "ALTERNATIF" };
    public int pilihan;
    public float Puncak => 50 + Data[pilihan].mdpl / 100f;

    float Tinggi(float x, float z)
    {
        float d = Mathf.Clamp01(1 - new Vector2(x, z).magnitude / 200);
        float n = Mathf.PerlinNoise(x * .035f + pilihan * 13, z * .035f) - .5f;
        return Mathf.Pow(d, 1.3f) * Puncak + n * 12 * (1 - d);
    }

    public Vector3 Titik(float x, float z) => new Vector3(x, Tinggi(x, z), z);

    public void Bangun()
    {
        const int N = 100;
        var v = new Vector3[(N + 1) * (N + 1)];
        var uv = new Vector2[v.Length];
        var tri = new int[N * N * 6];
        var tex = new Texture2D(N + 1, N + 1) { wrapMode = TextureWrapMode.Clamp };
        for (int j = 0, k = 0; j <= N; j++)
            for (int i = 0; i <= N; i++, k++)
            {
                v[k] = Titik(i * 4 - 200, j * 4 - 200);
                uv[k] = new Vector2((i + .5f) / (N + 1), (j + .5f) / (N + 1));
                float h = v[k].y / Puncak;
                var c = h < .3f ? new Color(.12f, .28f, .1f) : h < .55f ? new Color(.45f, .5f, .2f)
                      : h < .85f || Data[pilihan].mdpl < 4000 ? new Color(.35f, .3f, .27f) : Color.white;
                tex.SetPixel(i, j, c);
            }
        for (int j = 0, t = 0; j < N; j++)
            for (int i = 0; i < N; i++)
            {
                int a = j * (N + 1) + i, b = a + N + 1;
                foreach (int x in new[] { a, b, a + 1, a + 1, b, b + 1 }) tri[t++] = x;
            }
        tex.Apply();
        var mesh = new Mesh { vertices = v, uv = uv, triangles = tri };
        mesh.RecalculateNormals();
        var tanah = new GameObject(Data[pilihan].nama);
        tanah.AddComponent<MeshFilter>().mesh = mesh;
        tanah.AddComponent<MeshRenderer>().material = new Material(Resources.Load<Material>("dasar")) { mainTexture = tex };
        tanah.AddComponent<MeshCollider>().sharedMesh = mesh;

        var contoh = Game.Benda(PrimitiveType.Capsule, Vector3.down * 999, new Vector3(2, 3, 2), new Color(.07f, .22f, .09f));
        Random.InitState(pilihan);
        for (int i = 0; i < 1200; i++)
        {
            var p = Titik(Random.Range(-190f, 190f), Random.Range(-190f, 190f));
            if (p.y < Puncak * .3f) Instantiate(contoh, p + Vector3.up * 2.5f, Quaternion.identity);
        }

        for (int r = 0; r < 3; r++)
            for (int n = 1; n <= 9; n++)
            {
                var q = Quaternion.Euler(0, arah[r], 0) * Vector3.forward * (200 - n * 20);
                var p = Titik(q.x, q.z);
                Game.Benda(PrimitiveType.Cube, p, new Vector3(.3f, 4, .3f), Color.yellow);
                if (n % 3 != 0) continue;
                Game.Benda(PrimitiveType.Sphere, p + new Vector3(3, 0, 0), new Vector3(1.4f, 1.8f, 2.4f), new Color(.9f, .4f, .1f));
                Game.Benda(PrimitiveType.Capsule, p + new Vector3(-2, .5f, 0), new Vector3(.6f, .6f, .6f), Color.cyan);
                var teks = new GameObject("Papan").AddComponent<TextMesh>();
                teks.text = $"POS {n / 3} {jalur[r]}";
                teks.characterSize = .4f;
                teks.fontSize = 40;
                teks.anchor = TextAnchor.MiddleCenter;
                teks.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                teks.GetComponent<Renderer>().material = teks.font.material;
                teks.transform.position = p + Vector3.up * 4;
                teks.transform.rotation = Quaternion.Euler(0, arah[r] + 180, 0);
            }
    }
}
