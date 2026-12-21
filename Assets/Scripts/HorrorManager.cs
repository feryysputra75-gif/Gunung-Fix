using UnityEngine;

// Penampakan malam: wanita baju merah atau bayangan hitam
public class HorrorManager : MonoBehaviour
{
    WeatherSystem cuaca;
    Transform pemain;
    MountainManager gunung;
    GameObject hantu;
    float tunggu = 8;

    public void Siapkan(WeatherSystem c, Transform p, MountainManager g) { cuaca = c; pemain = p; gunung = g; }

    void Update()
    {
        if (hantu) hantu.transform.position += Camera.main.transform.right * 6 * Time.deltaTime;
        if (!cuaca.Malam || (tunggu -= Time.deltaTime) > 0) return;
        tunggu = Random.Range(12f, 25f);
        bool merah = Random.value < .5f;
        var c = Camera.main.transform;
        var p = pemain.position + Vector3.ProjectOnPlane(c.forward, Vector3.up).normalized * 14 - c.right * 9;
        hantu = new GameObject("Hantu");
        hantu.transform.position = gunung.Titik(p.x, p.z);
        Game.Benda(PrimitiveType.Capsule, Vector3.up, new Vector3(.7f, .9f, .5f), merah ? new Color(.7f, 0, .05f) : Color.black, hantu.transform);
        Game.Benda(PrimitiveType.Sphere, Vector3.up * 2.1f, Vector3.one * .45f, merah ? Color.white : Color.black, hantu.transform);
        Destroy(hantu, 3);
    }
}
