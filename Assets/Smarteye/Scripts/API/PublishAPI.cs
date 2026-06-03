using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

public class PublishAPI : MonoBehaviour
{
    [SerializeField]
    private PublishPopupHandler publishPopupHandler;
    private event Action UploadDone;
    private UploadDataReturn uploadDataReturn;
    private ProjectData projectData;
    private VrData vrData;
    private string uploadUrl;
    private bool hasId;
    private long responseCode;


    [Serializable]
    public class UploadDataReturn {
        public bool success;
        public string message;
        public DocsClass content;
    }

    public void ConfirmPublish(Action _UploadDone) {
        UploadDone = _UploadDone;
        projectData = SessionHandler.Instance.ProjectData;
        vrData = SessionHandler.Instance.VrData;
        if (string.IsNullOrEmpty(projectData.projectId)) {
            uploadUrl = StaticUrl.serverUrl + "/api/v1/vrcontents";
            hasId = false;
            ConfirmationHandler.Instance.ActivePanel("Publish " + SessionHandler.Instance.ProjectData.projectTitle + "?\nAll progress will be saved", Publish, publishPopupHandler.ClosePublishProgress);
        } else {
            uploadUrl = StaticUrl.serverUrl + "/api/v1/vrcontents/" + projectData.projectId;
            hasId = true;
            ConfirmationHandler.Instance.ActivePanel("Update published project?\nAll progress will be saved", Publish, publishPopupHandler.ClosePublishProgress);
        }
    }

    private void Publish() {
        StartCoroutine(PublishCo());
    }

    private IEnumerator PublishCo() {
        if (string.IsNullOrEmpty(SessionHandler.Instance.CurrentUserData.token)) {
            MessageHandler.Instance.ActivePanel("Token empty");
            yield break;
        }
        bool success = false;
        responseCode = 0;
        SessionHandler.Instance.WriteProjectData();
        SessionHandler.Instance.SetImageSlideData();
        SessionHandler.Instance.WriteVrData();
        List<string> imagesPath = new List<string>();
        List<string> mapsPath = new List<string>();
        List<string> popupPath = new List<string>();
        List<string> tutorialPath = new List<string>();
        if (!string.IsNullOrEmpty(vrData.mapTexture)) {
            imagesPath.Add(vrData.mapTexture);
        }
        for (int i = 0; i < vrData.roomList.Count; i++) {
            imagesPath.Add(vrData.roomList[i].roomTexture);
            List<VrData.ImageSlidePopup> imageSlidePopupList = vrData.roomList[i].imageSlidePopup;
            for (int j = 0; j < imageSlidePopupList.Count; j++) {
                List<VrData.ImageSlide> imageSlideContentList = imageSlidePopupList[j].content.slides;
                for (int k = 0; k < imageSlideContentList.Count; k++) {
                    string imageSlideUrl = imageSlideContentList[k].imgUrl;
                    popupPath.Add(imageSlideUrl);
                }
            }
        }

        for (int i = 0; i < vrData.roomList.Count; i++) {
            mapsPath.Add(vrData.roomList[i].roomMapTexture);
        }
        
        for (int i = 0; i < vrData.tutorial.tutorialSlidePopup.Count; i++) {
            tutorialPath.Add(vrData.tutorial.tutorialSlidePopup[i].textureUrl);
        }

        List<string> audiosPath = new List<string>();
        if (!string.IsNullOrEmpty(vrData.bgm) &&
            !audiosPath.Any(item => item == vrData.bgm)) {
            audiosPath.Add(vrData.bgm);
        }
        for (int i = 0; i < vrData.roomList.Count; i++) {
            List<VrData.RoomAudio> roomAudioList = vrData.roomList[i].roomAudio;
            for (int j = 0; j < roomAudioList.Count; j++) {
                if (!string.IsNullOrEmpty(roomAudioList[j].url) &&
                !audiosPath.Any(item => item == roomAudioList[j].url)) {
                    audiosPath.Add(roomAudioList[j].url);
                }
            }
            
            for (int k = 0; k < vrData.roomList[i].roomInfo.Count; k++) {
                if (!string.IsNullOrEmpty(vrData.roomList[i].roomInfo[k].audio) &&
                    !audiosPath.Any(item => item == vrData.roomList[i].roomInfo[k].audio)) {
                    audiosPath.Add(vrData.roomList[i].roomInfo[k].audio);
                }
            }
        }

        WWWForm form = new WWWForm();
        form.AddField("title", projectData.projectTitle);
        form.AddField("category[0]", projectData.category);
        form.AddField("description", projectData.description);
        form.AddField("passcode", "TEST");

        //360 Images/Videos
        UnityWebRequest[] imageFiles = new UnityWebRequest[imagesPath.Count];
        for (int i = 0; i < imageFiles.Length; i++) {
            string url = StaticUrl.projectPath + imagesPath[i];
            if (File.Exists(url)) {
                imageFiles[i] = UnityWebRequest.Get(url);
                AsyncOperation request = imageFiles[i].SendWebRequest();
                while (!request.isDone) {
                    yield return null;
                }
                print("Uploading " + imagesPath[i]);
                form.AddBinaryData("images", imageFiles[i].downloadHandler.data, Path.GetFileName(imagesPath[i]));
            }
        }

        //Maps
        UnityWebRequest[] mapFiles = new UnityWebRequest[mapsPath.Count];
        for (int i = 0; i < mapFiles.Length; i++) {
            string url = StaticUrl.projectPath + mapsPath[i];
            if (File.Exists(url)) {
                mapFiles[i] = UnityWebRequest.Get(url);
                AsyncOperation request = mapFiles[i].SendWebRequest();
                while (!request.isDone) {
                    yield return null;
                }
                print("Uploading " + mapsPath[i]);
                form.AddBinaryData("maps", mapFiles[i].downloadHandler.data, Path.GetFileName(mapsPath[i]));
            }
        }

        //Popup
        UnityWebRequest[] popupFiles = new UnityWebRequest[popupPath.Count];
        for (int i = 0; i < popupFiles.Length; i++) {
            string url = StaticUrl.projectPath + popupPath[i];
            if (File.Exists(url)) {
                popupFiles[i] = UnityWebRequest.Get(url);
                AsyncOperation request = popupFiles[i].SendWebRequest();
                while (!request.isDone) {
                    yield return null;
                }
                print("Uploading " + popupPath[i]);
                form.AddBinaryData("popups", popupFiles[i].downloadHandler.data, Path.GetFileName(popupPath[i]));
            }
        }

        //Tutorial
        UnityWebRequest[] tutorialFiles = new UnityWebRequest[tutorialPath.Count];
        for (int i = 0; i < tutorialFiles.Length; i++) {
            string url = StaticUrl.projectPath + tutorialPath[i];
            if (File.Exists(url)) {
                tutorialFiles[i] = UnityWebRequest.Get(url);
                AsyncOperation request = tutorialFiles[i].SendWebRequest();
                while (!request.isDone) {
                    yield return null;
                }
                print("Uploading " + tutorialPath[i]);
                form.AddBinaryData("tutorials", tutorialFiles[i].downloadHandler.data, Path.GetFileName(tutorialPath[i]));
            }
        }

        //VR Data Json
        byte[] vrDataJson = File.ReadAllBytes(StaticUrl.vrDataPath);
        form.AddBinaryData("vr_data", vrDataJson);

        //Audios
        UnityWebRequest[] audioFiles = new UnityWebRequest[audiosPath.Count];
        for (int i = 0; i < audioFiles.Length; i++) {
            audioFiles[i] = UnityWebRequest.Get(StaticUrl.audioFolderPath + "/" + audiosPath[i]);
            AsyncOperation request = audioFiles[i].SendWebRequest();
            while (!request.isDone) {
                yield return null;
            }
            form.AddBinaryData("audios", audioFiles[i].downloadHandler.data, audiosPath[i]);
        }

        //Thumbnail
        byte[] thumbnail = File.ReadAllBytes(StaticUrl.projectPath + "/" + projectData.thumbnail);
        form.AddBinaryData("thumbnail", thumbnail);

        form.AddField("priority", "");
        form.AddField("access_level", projectData.privacy);
        if (hasId) {
            using (UnityWebRequest webRequest = UnityWebRequest.Post(uploadUrl, form)) {
                webRequest.SetRequestHeader("Authorization", "Bearer " + SessionHandler.Instance.CurrentUserData.token);
                webRequest.method = "PUT";
                AsyncOperation request = webRequest.SendWebRequest();
                while (!request.isDone) {
                    yield return null;
                    float progress = Mathf.Clamp(request.progress * 2, 0f, 0.99f);
                    StaticData.uploadProgress = progress;
                }
                if (webRequest.isNetworkError || webRequest.isHttpError)
                {
                    if (webRequest.responseCode == 404)
                    {
                        responseCode = webRequest.responseCode;
                    }
                    Debug.Log(uploadUrl);
                    Debug.Log(webRequest.downloadHandler.text);
                    Debug.Log(webRequest.error);
                }
                else
                {
                    success = true;
                    Debug.Log("Has ID True" + projectData.projectId + " " + uploadUrl);
                }
            }
        } else {
            using (UnityWebRequest webRequest = UnityWebRequest.Post(uploadUrl, form)) {
                webRequest.SetRequestHeader("Authorization", "Bearer " + SessionHandler.Instance.CurrentUserData.token);
                AsyncOperation request = webRequest.SendWebRequest();
                while (!request.isDone) {
                    yield return null;
                    float progress = Mathf.Clamp(request.progress * 2f, 0f, 0.99f);
                    print("progress, " + progress);
                    StaticData.uploadProgress = progress;
                }
                if (webRequest.isNetworkError || webRequest.isHttpError) {
                    Debug.Log(webRequest.error);
                } else {
                    success = true;
                    uploadDataReturn = JsonUtility.FromJson<UploadDataReturn>(webRequest.downloadHandler.text);
                    projectData.projectId = uploadDataReturn.content._id;
                    SessionHandler.Instance.WriteProjectData();
                    print(webRequest.downloadHandler.text);
                    Debug.Log("Has ID False" + projectData.projectId + " " + uploadUrl);
                }
            }
        }
        if (success) {
            MessageHandler.Instance.ActivePanel("Upload success", BackHandler.Instance.Back);
        } else {
            if (responseCode == 404) {
                MessageHandler.Instance.ActivePanel("Upload failed.\n" +
                    "Database not found");
            } else {
                MessageHandler.Instance.ActivePanel("Upload failed");
            }
        }
        UploadDone?.Invoke();
    }
}
