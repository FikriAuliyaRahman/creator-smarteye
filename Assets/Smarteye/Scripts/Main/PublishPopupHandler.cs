using Crosstales.FB.Demo;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class PublishPopupHandler : MonoBehaviour
{
    [SerializeField]
    private GameObject publishPopup;
    [SerializeField]
    private GameObject publishProgress;
    [SerializeField]
    private PublishAPI publishAPI;
    [SerializeField]
    private Image contentEdit;
    [SerializeField]
    private InputField inputTextProjectName;
    [SerializeField]
    private InputField inputTextDescription;
    [SerializeField]
    private InputField inputTextThumbnail;
    [SerializeField]
    private Toggle togglePrivate;
    [SerializeField]
    private Toggle togglePublic;
    [SerializeField]
    private Dropdown categoryDropdown;
    [SerializeField]
    private RawImage thumbnailRawImage;
    [SerializeField]
    private AspectRatioFitter thumbnailRatio;
    [SerializeField]
    private GameObject buttonInfo;
    [SerializeField]
    private GameEvent OnButtonInfoEnter;
    [SerializeField]
    private GameEvent OnButtonInfoExit;
    [SerializeField]
    private List<string> categoryList = new List<string>();

    private void Start()
    {
        ClosePublishProgress();
        ClosePopup();
        RefreshCategoryDropdown();
    }

    private void RefreshCategoryDropdown() {
        categoryDropdown.ClearOptions();
        categoryDropdown.AddOptions(categoryList);
    }

    private int GetCategoryIndex(string category) {
        int index = categoryList.IndexOf(category);
        return index;
    }

    public void ClosePopup() {
        contentEdit.enabled = true;
        publishPopup.SetActive(false);
        SessionHandler.Instance.WriteProjectData();
        BackHandler.Instance.AssignBackEvent(null);
    }

    public void OpenPopup() {
        if (string.IsNullOrEmpty(SessionHandler.Instance.ProjectDataName)) return;
        contentEdit.enabled = false;
        publishPopup.SetActive(true);
        InitProjectData();
        BackHandler.Instance.AssignBackEvent(ClosePopup);
        Debug.Log("Url" + StaticUrl.serverUrl);
    }

    private void InitProjectData() {
        inputTextProjectName.text = SessionHandler.Instance.ProjectDataName;
        inputTextDescription.text = SessionHandler.Instance.ProjectDescription;
        categoryDropdown.value = GetCategoryIndex(SessionHandler.Instance.ProjectCategory);
        UpdateThumbnail();
        //string projectPrivacy = SessionHandler.Instance.ProjectPrivacy;
        //if (projectPrivacy == "public") {
        //    togglePublic.isOn = true;
        //} else {
        //    togglePrivate.isOn = true;
        //    SessionHandler.Instance.EditProjectPrivacy("private");
        //}
        EditProjectPrivacyPublic();
    }

    public void ActiveInfo(bool isActive) {
        if (isActive) {
            StaticData.helpIndexCode = 3;
            StaticData.currentButtonTransform = buttonInfo.transform;
            OnButtonInfoEnter.Raise();
        } else {
            OnButtonInfoExit.Raise();
        }
    }

    private void UpdateThumbnail() {
        string thumbnailPath = StaticUrl.projectPath + "/" + SessionHandler.Instance.ProjectThumbnail;
        if (File.Exists(thumbnailPath)) {
            GetThumbnailToUpload(thumbnailPath);
        } else {
            inputTextThumbnail.text = "";
            thumbnailRawImage.gameObject.SetActive(false);
        }
    }

    public void UploadThumbnail() {
        FileManager.Instance.OpenFile(FileType.image, CopyThumbnail);
    }

    public void CopyThumbnail(string url) {
        string ext = Path.GetExtension(url);
        string fileName = "thumbnail" + ext;
        File.Copy(url, StaticUrl.projectPath + "/" + fileName, true);
        GetThumbnailToUpload(url);
    }

    private void GetThumbnailToUpload(string url) {
        string ext = Path.GetExtension(url);
        string fileName = "thumbnail" + ext;
        SessionHandler.Instance.EditProjectThumbnail(fileName);
        inputTextThumbnail.text = SessionHandler.Instance.ProjectThumbnail;
        StartCoroutine(SetThumbnail(url));
    }

    private IEnumerator SetThumbnail(string url) {
        FileInfo fileInfo = new FileInfo(url);
        if (fileInfo.Length > 256000) {
            MessageHandler.Instance.ActivePanel("File size is too large");
            yield break;
        }
        thumbnailRawImage.gameObject.SetActive(true);
        Texture2D thumbnail = new Texture2D(4, 4, TextureFormat.ARGB32, false);
        byte[] fileData;
        fileData = File.ReadAllBytes(url);
        thumbnail.LoadImage(fileData);
        yield return thumbnail;
        thumbnailRawImage.texture = thumbnail;
        thumbnailRatio.aspectRatio = (float)thumbnail.width / (float)thumbnail.height;
    }

    public void EditProjectPrivacyPrivate() {
        SessionHandler.Instance.EditProjectPrivacy("private");
    }

    public void EditProjectPrivacyPublic() {
        SessionHandler.Instance.EditProjectPrivacy("public");
    }

    public void EditCategory() {
        SessionHandler.Instance.EditProjectCategory(categoryDropdown.options[categoryDropdown.value].text);
    }

    public void EditProjectDataName() {
        SessionHandler.Instance.EditProjectDataName(inputTextProjectName.text);
        MainHandler.Instance.SetHeaderTitleWithProjectName();
    }

    public void EditProjectDescription() {
        SessionHandler.Instance.EditProjectDescription(inputTextDescription.text);
    }

    public void Publish() {
        if(string.IsNullOrEmpty(inputTextDescription.text) || string.IsNullOrEmpty(SessionHandler.Instance.ProjectThumbnail)) {
            MessageHandler.Instance.ActivePanel("Insert description and thumbnail file before upload");
            return;
        }
        publishAPI.ConfirmPublish(ClosePublishProgress);
        publishProgress.SetActive(true);
    }

    public void ClosePublishProgress() {
        publishProgress.SetActive(false);
    }
}
