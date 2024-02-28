using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public class ConfigVideoPopup : MonoBehaviour {
    [SerializeField]
    private InputField input_Title;
    [SerializeField]
    private InputField input_Caption;
    [SerializeField]
    private InputField input_VideoUrl;
    [SerializeField]
    private Button buttonSave;

    [SerializeField]
    private Image content_Edit;
    [SerializeField]
    private GameObject configureVideoPopup;
    [SerializeField]
    private ConfigVideo configureVideo;

    [Header("Slide Component")]
    [SerializeField]
    private Transform slideNumberContent;
    [SerializeField]
    private ObjectPool slideNumberPool;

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
        configureVideoPopup.SetActive(true);
        configureVideo.gameObject.SetActive(true);
        SelectSlide(currentIndex);
        BackHandler.Instance.AssignBackEvent(CloseConfigure);
    }

    private void InitHandler() {
        videoPopupsCache = new VrData.VideoSlidePopup();
        videoPopupsCache.CopyData(currentVideoPopups);
        currentIndex = 0;
        input_Title.text = videoPopupsCache.content.title;
        SpawnAllSlideNumber();
    }

    private void SelectSlide(int index) {
        SlideNumber[] slideNumberList = slideNumberContent.GetComponentsInChildren<SlideNumber>();
        if(slideNumberList.Length > currentIndex) {
            slideNumberList[currentIndex].Deselect();
        }
        currentIndex = index;
        input_Caption.text = videoPopupsCache.content.slides[currentIndex].description;
        input_VideoUrl.text = videoPopupsCache.content.slides[currentIndex].videoURL;
        configureVideo.SelectSlide(currentIndex);
        slideNumberList[currentIndex].Select();
    }

    public void OnTitleFieldEdit() {
        videoPopupsCache.content.title = input_Title.text;
        configureVideo.UpdateTitle(input_Title.text);
    }

    public void OnCaptionFieldEdit() {
        videoPopupsCache.content.slides[currentIndex].description = input_Caption.text;
        configureVideo.UpdateCaption(input_Caption.text);
    }

    public void OnVideoUrlFieldEdit() {
        string videoUrl = input_VideoUrl.text;
        string splitParam = "";
        if (videoUrl.Contains("watch?v=")) {
            splitParam = "watch?v=";
        } else if (videoUrl.Contains("youtu.be/")) {
            splitParam = "youtu.be/";
        } else {
            MessageHandler.Instance.ActivePanel("Youtube URL is invalid");
            input_VideoUrl.text = videoPopupsCache.content.slides[currentIndex].videoURL;
            return;
        }
        videoPopupsCache.content.slides[currentIndex].videoURL = videoUrl;
        int startIndex = videoUrl.IndexOf(splitParam) + splitParam.Length;
        string videoId = videoUrl.Substring(startIndex);
        videoPopupsCache.content.slides[currentIndex].videoId = videoId;
        print(videoId);
        configureVideo.UpdateVideoUrl();
    }

    public void OnSave() {
        currentVideoPopups.CopyData(videoPopupsCache);
        StaticData.currentHotspotObj.UpdateTitle(currentVideoPopups.content.title);
        CloseConfigure();
    }

    public void SetButtonSaveInteract (bool isActive) {
        buttonSave.interactable = isActive;
    }

    private void SpawnSlideNumber(int index) {
        GameObject g = slideNumberPool.GetObjectFromPool();
        Transform gTransform = g.transform;
        gTransform.SetParent(slideNumberContent);
        gTransform.localScale = Vector3.one;
        gTransform.localPosition = Vector3.zero;
        gTransform.SetAsLastSibling();
        SlideNumber slideNumber = gTransform.GetComponent<SlideNumber>();
        slideNumber.InitObj(index, SelectSlide);
        slideNumber.Deselect();
    }

    public void SpawnAllSlideNumber() {
        ResetAllSlideNumber();
        for (int i = 0; i < videoPopupsCache.content.slides.Count; i++) {
            SpawnSlideNumber(i);
        }
    }

    private void ResetAllSlideNumber() {
        SlideNumber[] list = slideNumberContent.GetComponentsInChildren<SlideNumber>();
        for (int i = 0; i < list.Length; i++) {
            slideNumberPool.AddObjectToPool(list[i].gameObject);
        }
    }

    public void AddNewSlide() {
        VrData.VideoSlide slide = new VrData.VideoSlide();
        videoPopupsCache.content.slides.Add(slide);
        int newIndex = videoPopupsCache.content.slides.Count - 1;
        SpawnSlideNumber(newIndex);
        SelectSlide(newIndex);
    }

    public void DeleteCurrentSlide() {
        if(videoPopupsCache.content.slides.Count > 1) {
            videoPopupsCache.content.slides.RemoveAt(currentIndex);
            SpawnAllSlideNumber();
            SelectSlide(currentIndex == 0? currentIndex : currentIndex - 1);
        }
    }
}
