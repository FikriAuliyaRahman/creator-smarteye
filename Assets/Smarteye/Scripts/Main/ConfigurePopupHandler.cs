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
    private ConfigureCameraPreview configureCameraPreview;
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
        configureCameraPreview.gameObject.SetActive(false);
        BackHandler.Instance.AssignBackEvent(null);
    }

    public void OpenConfigure(VrData.RoomInfo _currentRoomInfo) {
        currentRoomInfo = _currentRoomInfo;
        configurePopup.SetActive(true);
        configureCameraPreview.gameObject.SetActive(true);
        configureCameraPreview.InitHandler(currentRoomInfo);
        BackHandler.Instance.AssignBackEvent(CloseConfigure);
        InitHandler();
    }

    private void InitHandler() {
        input_Title.text = currentRoomInfo.title;
        input_Info.text = currentRoomInfo.info;
    }

    public void OnTextFieldEdit() {
        configureCameraPreview.UpdatePreview(input_Title.text, input_Info.text);
    }

    public void OnSave() {
        currentRoomInfo.title = input_Title.text;
        currentRoomInfo.info = input_Info.text;
        CloseConfigure();
    }
}
