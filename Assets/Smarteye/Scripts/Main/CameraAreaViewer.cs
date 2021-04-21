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

    private void OnEnable() {
        StartCoroutine(LateOnEnableCo());
    }

    private IEnumerator LateOnEnableCo() {
        yield return new WaitForEndOfFrame();
        MainHandler.Instance.OnActiveMain += SetMainMode;
        PreviewHandler.Instance.OnActivePreview += SetPreviewMode;
    }

    private void OnDisable() {
        MainHandler.Instance.OnActiveMain -= SetMainMode;
        PreviewHandler.Instance.OnActivePreview -= SetPreviewMode;
    }

    private void Start() {
        SetCameraViewportRect();
    }

    public void SetPreviewMode() {
        cam.rect = new Rect(0, 0, 1, 1);
    }

    public void SetMainMode() {
        cam.rect = camViewerRec;
    }

    private void UpdateCameraViewport() {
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
