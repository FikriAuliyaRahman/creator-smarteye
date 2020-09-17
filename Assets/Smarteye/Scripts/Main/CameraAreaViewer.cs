using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CameraAreaViewer : MonoBehaviour
{
    public Camera cam;
    public Canvas canvas;
    public Transform player;
    public RectTransform area_Viewer;
    public float playerRotY;
    private Rect camViewerRec;
    private Vector2 resolution;

    //public Text text_ViewOrientation;

    public static CameraAreaViewer Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
        resolution = new Vector2(Screen.width, Screen.height);
    }

    private void Start() {
        SetCameraViewportRect();
        cam.rect = camViewerRec;
    }

    private void Update() {
        //playerRotY = Mathf.Floor(player.localEulerAngles.y);
        //float degree = playerRotY >= 180 ? playerRotY - 360: playerRotY;
        //string message = "View : " + degree.ToString();
        //text_ViewOrientation.text = message;
        if (resolution.x != Screen.width || resolution.y != Screen.height) {
            SetCameraViewportRect();
            resolution.x = Screen.width;
            resolution.y = Screen.height;
        }
    }

    private void SetCameraViewportRect() {
        float bottom = Mathf.Abs (area_Viewer.sizeDelta.y/2) + area_Viewer.anchoredPosition.y;
        float top = Mathf.Abs(area_Viewer.sizeDelta.x / 2) + area_Viewer.anchoredPosition.x;
        float width = ((float)Screen.width - Mathf.Abs
            (canvas.scaleFactor * area_Viewer.sizeDelta.x)) / Screen.width;
        float height = ((float)Screen.height - Mathf.Abs
            (canvas.scaleFactor * area_Viewer.sizeDelta.y)) / Screen.height;
        float x = (top * canvas.scaleFactor) / Screen.width;
        float y = (bottom * canvas.scaleFactor) / Screen.height;
        camViewerRec = new Rect(x, y, width, height);
    }
}
