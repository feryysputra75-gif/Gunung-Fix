using UnityEngine;

// Kustomisasi karakter, disimpan dengan PlayerPrefs
public class CustomizationManager : MonoBehaviour
{
    public GameObject model;
    static readonly string[] nama = { "Jaket", "Celana", "Kulit", "Topi", "Carrier" };
    static readonly Color[] warna = { Color.red, Color.blue, new Color(.1f, .4f, .2f), Color.black, Color.yellow };
    static readonly Color[] kulit = { new Color(.95f, .8f, .65f), new Color(.75f, .55f, .35f), new Color(.5f, .33f, .2f) };

    int Ambil(int i) => PlayerPrefs.GetInt(nama[i], i);

    public void Buat(Transform induk)
    {
        if (model) Destroy(model);
        model = new GameObject("Model");
        model.transform.SetParent(induk, false);
        var t = model.transform;
        Game.Benda(PrimitiveType.Capsule, new Vector3(0, 1.1f, 0), new Vector3(.55f, .45f, .4f), warna[Ambil(0) % 5], t);
        for (int s = -1; s <= 1; s += 2)
            Game.Benda(PrimitiveType.Cube, new Vector3(s * .15f, .35f, 0), new Vector3(.2f, .7f, .22f), warna[Ambil(1) % 5], t);
        Game.Benda(PrimitiveType.Sphere, new Vector3(0, 1.75f, 0), Vector3.one * .4f, kulit[Ambil(2) % 3], t);
        Game.Benda(PrimitiveType.Cylinder, new Vector3(0, 1.96f, 0), new Vector3(.45f, .07f, .45f), warna[Ambil(3) % 5], t);
        Game.Benda(PrimitiveType.Cube, new Vector3(0, 1.15f, -.3f), new Vector3(.4f, .55f, .25f), warna[Ambil(4) % 5], t);
    }

    public void Menu(float h)
    {
        for (int i = 0; i < nama.Length; i++)
            if (GUILayout.Button($"{nama[i]}: {Ambil(i) % (i == 2 ? 3 : 5) + 1}", GUILayout.Height(h)))
            {
                PlayerPrefs.SetInt(nama[i], Ambil(i) + 1);
                Buat(null);
            }
    }
}
