using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConfigVideoPopup : MonoBehaviour {
    [SerializeField]
    private InputField input_Title;
    [SerializeField]
    private InputField input_Info;

    [SerializeField]
    private GameObject configureVideoPopup;
    [SerializeField]
    private ConfigVideo configureVideo;
    private VrData.VideoPopups currentVideoPopups;

    public static ConfigVideoPopup Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
        configureVideoPopup.SetActive(false);
        configureVideo.gameObject.SetActive(false);
    }

    public void CloseConfigure() {
        configureVideoPopup.SetActive(false);
        configureVideo.gameObject.SetActive(false);
        BackHandler.Instance.AssignBackEvent(null);
    }

    public void OpenConfigure(VrData.VideoPopups _currentVideoPopups) {
        currentVideoPopups = _currentVideoPopups;
        configureVideoPopup.SetActive(true);
        configureVideo.gameObject.SetActive(true);
        configureVideo.InitHandler(currentVideoPopups);
        BackHandler.Instance.AssignBackEvent(CloseConfigure);
        InitHandler();
    }

    private void InitHandler() {
        //input_Title.text = currentRoomInfo.title;
        //input_Info.text = currentRoomInfo.info;
    }

    public void OnTextFieldEdit() {
        VrData.RoomInfo roomInfoCache = new VrData.RoomInfo();
        roomInfoCache.title = input_Title.text;
        roomInfoCache.info = input_Info.text;
        //configureRoomInfo.UpdatePreview(roomInfoCache);
    }

    public void OnSave() {
        //currentRoomInfo.title = input_Title.text;
        //currentRoomInfo.info = input_Info.text;
        CloseConfigure();
    }
}
