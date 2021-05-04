using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConfigVideoPopup : MonoBehaviour {
    [SerializeField]
    private InputField input_Title;
    [SerializeField]
    private InputField input_Caption;

    [SerializeField]
    private Image content_Edit;
    [SerializeField]
    private GameObject configureVideoPopup;
    [SerializeField]
    private ConfigVideo configureVideo;
    private VrData.VideoSlidePopup currentVideoPopups;
    private VrData.VideoSlidePopup videoPopupsCache;
    private int currentIndex = 0;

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
        content_Edit.enabled = true;
        configureVideoPopup.SetActive(false);
        configureVideo.gameObject.SetActive(false);
        BackHandler.Instance.AssignBackEvent(null);
    }

    public void OpenConfigure(VrData.VideoSlidePopup _currentVideoPopups) {
        content_Edit.enabled = false;
        currentVideoPopups = _currentVideoPopups;
        InitHandler();
        configureVideo.InitHandler(videoPopupsCache);
        SelectSlide(currentIndex);
        configureVideoPopup.SetActive(true);
        configureVideo.gameObject.SetActive(true);
        BackHandler.Instance.AssignBackEvent(CloseConfigure);
    }

    private void InitHandler() {
        videoPopupsCache = new VrData.VideoSlidePopup();
        videoPopupsCache.CopyData(currentVideoPopups);
        currentIndex = 0;
        input_Title.text = videoPopupsCache.content.title;
    }

    private void SelectSlide(int index) {
        currentIndex = index;
        input_Caption.text = videoPopupsCache.content.slides[currentIndex].description;
        configureVideo.SelectSlide(currentIndex);
    }

    public void OnTitleFieldEdit() {
        videoPopupsCache.content.title = input_Title.text;
        SelectSlide(currentIndex);
        configureVideo.UpdateTitle(input_Title.text);
    }

    public void OnCaptionFieldEdit() {
        videoPopupsCache.content.slides[currentIndex].description = input_Caption.text;
        configureVideo.UpdateCaption(input_Caption.text);
    }

    public void OnSave() {
        currentVideoPopups.CopyData(videoPopupsCache);
        CloseConfigure();
    }
}
