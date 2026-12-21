using UnityEngine;

// Analog, lari, lompat, jongkok, tiarap, stamina, dan kamera orbit
public class PlayerController : MonoBehaviour
{
    public Transform model;
    CharacterController cc;
    float yaw, pitch = 20, vy, stamina = 100;
    int pose, jari = -1;
    bool lari, lompat;
    Vector2 awal, analog;
    static readonly string[] tombol = { "LARI", "LOMPAT", "JONGKOK", "TIARAP" };

    void Awake() => cc = gameObject.AddComponent<CharacterController>();
    void Start() { cc.center = Vector3.up; cc.height = 2; cc.radius = .35f; cc.slopeLimit = 65; }

    Rect Kotak(int i)
    {
        float s = Screen.height * .17f;
        return new Rect(Screen.width - (i % 2 + 1) * s * 1.4f, Screen.height - (i / 2 + 1) * s * 1.05f, s * 1.3f, s);
    }

    void Update()
    {
        foreach (var t in Input.touches)
        {
            var g = new Vector2(t.position.x, Screen.height - t.position.y);
            if (t.phase == TouchPhase.Began)
            {
                for (int i = 0; i < 4; i++)
                    if (Kotak(i).Contains(g)) Tekan(i);
                if (g.x < Screen.width * .4f) { jari = t.fingerId; awal = t.position; }
            }
            bool selesai = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled;
            if (t.fingerId == jari)
            {
                analog = selesai ? Vector2.zero : Vector2.ClampMagnitude((t.position - awal) / (Screen.height * .12f), 1);
                if (selesai) jari = -1;
            }
            else if (g.x > Screen.width * .4f)
            {
                yaw += t.deltaPosition.x * .2f;
                pitch = Mathf.Clamp(pitch - t.deltaPosition.y * .15f, -10, 70);
            }
        }
        var v = analog + new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        if (Input.GetKeyDown(KeyCode.Space)) Tekan(1);
        var gerak = Quaternion.Euler(0, yaw, 0) * new Vector3(v.x, 0, v.y);
        bool sprint = lari && pose == 0 && stamina > 1 && v.magnitude > .1f;
        stamina = Mathf.Clamp(stamina + (sprint ? -12 : 8) * Time.deltaTime, 0, 100);
        float cepat = pose == 2 ? 1.2f : pose == 1 ? 2.5f : sprint ? 10 : 5;
        if (cc.isGrounded) vy = lompat ? 8 : -5;
        lompat = false;
        vy -= 20 * Time.deltaTime;
        cc.Move((gerak * cepat + Vector3.up * vy) * Time.deltaTime);
        if (gerak.sqrMagnitude > .01f) model.rotation = Quaternion.Slerp(model.rotation, Quaternion.LookRotation(gerak), 10 * Time.deltaTime);
        model.localScale = new Vector3(1, pose == 1 ? .65f : 1, 1);
        var e = model.eulerAngles;
        model.eulerAngles = new Vector3(pose == 2 ? 90 : 0, e.y, 0);
    }

    void Tekan(int i)
    {
        if (i == 0) lari = !lari;
        else if (i == 1) lompat = true;
        else pose = pose == i - 1 ? 0 : i - 1;
    }

    void LateUpdate()
    {
        var cam = Camera.main.transform;
        cam.rotation = Quaternion.Euler(pitch, yaw, 0);
        cam.position = transform.position + Vector3.up * 2 - cam.forward * 7;
    }

    void OnGUI()
    {
        if (PhotoMode.Memotret) return;
        for (int i = 0; i < 4; i++) GUI.Box(Kotak(i), tombol[i]);
        GUI.Box(new Rect(10, 40, 220, 28), $"Stamina {stamina:0}");
    }
}
