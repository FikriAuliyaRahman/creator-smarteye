using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConfigurePopupHandler : MonoBehaviour
{
    [SerializeField]
    private InputField input_Title;
    [SerializeField]
    private InputField input_Info;

    [SerializeField]
    private GameObject configurePopup;
    [SerializeField]
    private ConfigureRoomInfo configureRoomInfo;
    private VrData.RoomInfo currentRoomInfo;

    public static ConfigurePopupHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
        configurePopup.SetActive(false);
    }

    public void CloseConfigure() {
        configurePopup.SetActive(false);
        configureRoomInfo.gameObject.SetActive(false);
        BackHandler.Instance.AssignBackEvent(null);
    }

    public void OpenConfigure(VrData.RoomInfo _currentRoomInfo) {
        currentRoomInfo = _currentRoomInfo;
        configurePopup.SetActive(true);
        configureRoomInfo.gameObject.SetActive(true);
        configureRoomInfo.InitHandler(currentRoomInfo);
        BackHandler.Instance.AssignBackEvent(CloseConfigure);
        InitHandler();
    }

    private void InitHandler() {
        input_Title.text = currentRoomInfo.title;
        input_Info.text = currentRoomInfo.info;
    }

    public void OnTextFieldEdit() {
        VrData.RoomInfo roomInfoCache = new VrData.RoomInfo();
        roomInfoCache.title = input_Title.text;
        roomInfoCache.info = input_Info.text;
        configureRoomInfo.UpdatePreview(roomInfoCache);
    }

    public void OnSave() {
        currentRoomInfo.title = input_Title.text;
        currentRoomInfo.info = input_Info.text;
        CloseConfigure();
    }
}
