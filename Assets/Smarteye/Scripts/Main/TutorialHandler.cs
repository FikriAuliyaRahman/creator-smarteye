using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TutorialHandler : MonoBehaviour
{
    [Header("Tutorial Component")]
    [SerializeField]
    private RectTransform tutorialComponentContent;
    [SerializeField]
    private ObjectPool tutorialPageObjPool;
    [SerializeField]
    private GameObject confirmUploadImage;
    [SerializeField]
    private Toggle toggleDontShowConfirmImage;
    private event Action OnConfirmUploadEvent;

    [Header("Toggle")]
    [SerializeField]
    private Color toggleEnableColor;
    [SerializeField]
    private Color toggleDisableColor;
    [SerializeField]
    private Image toggleBgImage;
    [SerializeField]
    private RectTransform toggleCircle;
    private bool isEnable;
    private VrData vrData;

    [Header("Preview")]
    [SerializeField]
    private GameObject buttonHelpTutorial;

    public static TutorialHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
        confirmUploadImage.SetActive(false);
    }

    public void OnResetProject() {
        OnToggleDisable();
        ResetAllTutorialPage();
        vrData = null;
    }

    public void OnPreviewProject() {
        bool isActive = vrData.tutorial.isEnable && vrData.tutorial.tutorialSlidePopup.Count > 0;
        buttonHelpTutorial.SetActive(isActive);
    }

    public void OnActivePopupConfirmImageUpload(Action OnConfirmImageUpload) {
        int DontShowConfirmImageTutor = PlayerPrefs.GetInt("DontShowConfirmImageTutor");
        OnConfirmUploadEvent = OnConfirmImageUpload;
        if(DontShowConfirmImageTutor == 1) {
            OnConfirmUploadEvent?.Invoke();
        } else {
            confirmUploadImage.SetActive(true);
            BackHandler.Instance.UpdateBackEventCache();
            BackHandler.Instance.AssignBackEvent(OnConfirmUpload);
        }
    }

    public void OnConfirmUpload() {
        OnConfirmUploadEvent?.Invoke();
        confirmUploadImage.SetActive(false);
        BackHandler.Instance.SetBackEventWithCache();
        if (toggleDontShowConfirmImage.isOn) {
            PlayerPrefs.SetInt("DontShowConfirmImageTutor", 1);
        }
    }

    public void OnEditPanel() {
        vrData = SessionHandler.Instance.VrData;
        if (vrData.tutorial.isEnable) {
            OnToggleEnable();
        } else {
            OnToggleDisable();
        }
        ResetAllTutorialPage();
        for (int i = 0; i < vrData.tutorial.tutorialSlidePopup.Count; i++) {
            SpawnTutorialPage(i, vrData.tutorial.tutorialSlidePopup[i], false);
        }
    }

    public void OnToggleEnableTutorial() {
        isEnable = !isEnable;
        vrData.tutorial.isEnable = isEnable;
        if (isEnable) {
            OnToggleEnable();
        } else {
            OnToggleDisable();
        }
    }

    private void OnToggleEnable() {
        toggleBgImage.color = toggleEnableColor;
        toggleCircle.anchoredPosition = new Vector2(12, 0);
        isEnable = true;
    }

    private void OnToggleDisable() {
        toggleBgImage.color = toggleDisableColor;
        toggleCircle.anchoredPosition = new Vector2(-12, 0);
        isEnable = false;
    }

    public void RefreshContentRect() {
        LayoutRebuilder.ForceRebuildLayoutImmediate(tutorialComponentContent);
    }

    public void AddNewTutorialPage() {
        VrData.TutorialSlide data = new VrData.TutorialSlide();
        vrData.tutorial.tutorialSlidePopup.Add(data);
        SpawnTutorialPage(vrData.tutorial.tutorialSlidePopup.Count - 1, data, true);
    }

    public void SpawnTutorialPage(int index, VrData.TutorialSlide data, bool isExpand) {
        GameObject g = tutorialPageObjPool.GetObjectFromPool();
        Transform gT = g.transform;
        gT.SetParent(tutorialComponentContent);
        gT.localScale = Vector3.one;
        gT.SetAsLastSibling();
        TutorialPageObj tutorialPageObj = gT.GetComponent<TutorialPageObj>();
        tutorialPageObj.InitObj(index, data, isExpand);
    }

    public void ResetAllTutorialPage() {
        TutorialPageObj[] objs = tutorialComponentContent.GetComponentsInChildren<TutorialPageObj>();
        for (int i = 0; i < objs.Length; i++) {
            tutorialPageObjPool.AddObjectToPool(objs[i].gameObject);
        }
    }

    public void DeleteTutorialPage(TutorialPageObj tutorialPageObj) {
        tutorialPageObjPool.AddObjectToPool(tutorialPageObj.gameObject);
        if(vrData.tutorial.tutorialSlidePopup[tutorialPageObj.index] != null)
            vrData.tutorial.tutorialSlidePopup.RemoveAt(tutorialPageObj.index);
        ResetAllTutorialPage();
        for (int i = 0; i < vrData.tutorial.tutorialSlidePopup.Count; i++) {
            SpawnTutorialPage(i, vrData.tutorial.tutorialSlidePopup[i], false);
        }
    }
}
