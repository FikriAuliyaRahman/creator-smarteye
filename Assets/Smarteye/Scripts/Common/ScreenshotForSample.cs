using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenshotForSample : MonoBehaviour {
    public string folder;
    private int index = 1;

    private void Update () {
        if (Input.GetKeyDown(KeyCode.Space) && Application.platform == RuntimePlatform.WindowsEditor) {
            Capture();
        }
    }

    private void Capture() {
        string path = "";
        while(File.Exists(Path.Combine(folder, index.ToString() + ".jpg"))) {
            index++;
        }
        path = Path.Combine(folder, index.ToString() + ".jpg");
        ScreenCapture.CaptureScreenshot(path);
    }
}
