using System.Collections;
using UnityEngine;

// Foto resolusi 2x tanpa tombol di layar
public class PhotoMode : MonoBehaviour
{
    public static bool Memotret;

    void OnGUI()
    {
        if (!Memotret && GUI.Button(new Rect(Screen.width - 180, 10, 170, Screen.height * .1f), "FOTO")) StartCoroutine(Foto());
    }

    IEnumerator Foto()
    {
        Memotret = true;
        yield return null;
        ScreenCapture.CaptureScreenshot($"foto_{System.DateTime.Now:yyyyMMdd_HHmmss}.png", 2);
        yield return null;
        Memotret = false;
    }
}
