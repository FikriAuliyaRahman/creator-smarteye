using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConfigImagePopup : MonoBehaviour {
    [SerializeField]
    private InputField input_Title;
    [SerializeField]
    private InputField input_Info;

    [SerializeField]
    private GameObject configureImagePopup;
    [SerializeField]
    private ConfigImage configureImage;
    private VrData.ImageSlidePopup currentImageSlidePopup;

    public static ConfigImagePopup Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
        configureImagePopup.SetActive(false);
        configureImage.gameObject.SetActive(false);
    }

    public void CloseConfigure() {
        configureImagePopup.SetActive(false);
        configureImage.gameObject.SetActive(false);
        BackHandler.Instance.AssignBackEvent(null);
    }

    public void OpenConfigure(VrData.ImageSlidePopup _currentImageSlidePopup) {
        currentImageSlidePopup = _currentImageSlidePopup;
        configureImagePopup.SetActive(true);
        configureImage.gameObject.SetActive(true);
        configureImage.InitHandler(currentImageSlidePopup);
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
