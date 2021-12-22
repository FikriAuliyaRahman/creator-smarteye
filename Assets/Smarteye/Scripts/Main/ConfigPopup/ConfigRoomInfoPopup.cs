using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConfigRoomInfoPopup : MonoBehaviour
{
    [SerializeField]
    private InputField input_Title;
    [SerializeField]
    private InputField input_Info;

    [SerializeField]
    private Image content_Edit;
    [SerializeField]
    private GameObject configureTextPopup;
    [SerializeField]
    private ConfigRoomInfo configureRoomInfo;
    private VrData.RoomInfo currentRoomInfo;

    public static ConfigRoomInfoPopup Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
        configureTextPopup.SetActive(false);
        configureRoomInfo.gameObject.SetActive(false);
    }

    public void CloseConfigure() {
        content_Edit.enabled = true;
        configureTextPopup.SetActive(false);
        configureRoomInfo.gameObject.SetActive(false);
        BackHandler.Instance.AssignBackEvent(null);
    }

    public void OpenConfigure(VrData.RoomInfo _currentRoomInfo) {
        content_Edit.enabled = false;
        currentRoomInfo = _currentRoomInfo;
        configureTextPopup.SetActive(true);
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
        StaticData.currentHotspotObj.UpdateTitle(currentRoomInfo.title);
        CloseConfigure();
    }
}
