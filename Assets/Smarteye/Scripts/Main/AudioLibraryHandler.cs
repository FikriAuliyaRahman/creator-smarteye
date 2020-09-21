using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioLibraryHandler : MonoBehaviour
{
    [SerializeField]
    private GameObject audioLibrary;
    [SerializeField]
    private RectTransform rectAudioLibrary;
    [SerializeField]
    private Transform audioLibraryContent;
    [SerializeField]
    private ObjectPool audioLibraryObjPool;
    [SerializeField]
    private RectTransform audioLibraryObjRect;

    private float defaultXRectAudioLib;
    private float defaultYRectAudioLib;

    public static AudioLibraryHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
        defaultXRectAudioLib = rectAudioLibrary.sizeDelta.x;
        defaultYRectAudioLib = rectAudioLibrary.sizeDelta.y;
    }

    public void InitHandler() {
        CloseLibrary();
        RefreshRectAudioLibrary();
    }

    public void RefreshRectAudioLibrary() {
        rectAudioLibrary.sizeDelta = new Vector2(defaultXRectAudioLib, defaultYRectAudioLib + 10 + audioLibraryObjRect.sizeDelta.y);
        print(defaultYRectAudioLib + 10 + audioLibraryObjRect.sizeDelta.y);
    }

    public void CloseLibrary() {
        audioLibrary.SetActive(false);
        ToastMessageHandler.Instance.DeactiveToastMessage();
        BackHandler.Instance.AssignBackEvent(null);
    }

    public void OpenLibrary() {
        audioLibrary.SetActive(true);
        BackHandler.Instance.AssignBackEvent(CloseLibrary);
    }
}
