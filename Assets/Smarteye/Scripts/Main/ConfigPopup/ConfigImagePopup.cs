using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConfigImagePopup : MonoBehaviour {
    [SerializeField]
    private InputField input_Title;
    [SerializeField]
    private InputField input_Caption;

    [SerializeField]
    private Image content_Edit;
    [SerializeField]
    private GameObject configureImagePopup;
    [SerializeField]
    private ConfigImage configureImage;
    private VrData.ImageSlidePopup currentImageSlidePopup;
    private VrData.ImageSlidePopup imageSlidePopupCache;
    private int currentIndex = 0;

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
        content_Edit.enabled = true;
        configureImagePopup.SetActive(false);
        configureImage.gameObject.SetActive(false);
        BackHandler.Instance.AssignBackEvent(null);
    }

    public void OpenConfigure(VrData.ImageSlidePopup _currentImageSlidePopup) {
        content_Edit.enabled = false;
        currentImageSlidePopup = _currentImageSlidePopup;
        InitHandler();
        configureImage.InitHandler(imageSlidePopupCache);
        SelectSlide(currentIndex);
        configureImagePopup.SetActive(true);
        configureImage.gameObject.SetActive(true);
        BackHandler.Instance.AssignBackEvent(CloseConfigure);
    }

    private void InitHandler() {
        imageSlidePopupCache = new VrData.ImageSlidePopup();
        imageSlidePopupCache.CopyData(currentImageSlidePopup);
        currentIndex = 0;
        input_Title.text = imageSlidePopupCache.content.title;
    }

    private void SelectSlide(int index) {
        currentIndex = index;
        input_Caption.text = imageSlidePopupCache.content.slides[currentIndex].caption;
        configureImage.SelectSlide(currentIndex);
    }

    public void OnTitleFieldEdit() {
        imageSlidePopupCache.content.title = input_Title.text;
        SelectSlide(currentIndex);
        configureImage.UpdateTitle(input_Title.text);
    }

    public void OnCaptionFieldEdit() {
        imageSlidePopupCache.content.slides[currentIndex].caption = input_Caption.text;
        configureImage.UpdateCaption(input_Caption.text);
    }

    public void OnSave() {
        currentImageSlidePopup.CopyData(imageSlidePopupCache);
        CloseConfigure();
    }
}
