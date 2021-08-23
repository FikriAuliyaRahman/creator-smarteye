using Crosstales.FB.Demo;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class AudioLibraryHandler : MonoBehaviour
{
    [Serializable]
    public class AudioFile {
        public string fileName;
        public AudioClip clip;
    }

    [SerializeField]
    private GameObject audioLibrary;
    [SerializeField]
    private Transform audioLibraryContent;
    [SerializeField]
    private ObjectPool audioLibraryObjPool;
    [SerializeField]
    private Image contentEdit;

    private List<AudioFile> allAudioFile = new List<AudioFile>();
    private string fileNameCache;
    private AudioLibraryObj audioLibrarySelected;
    private event Action<string> ChooseEvent;

    public static AudioLibraryHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
        audioLibrary.SetActive(false);
    }

    public void ResetAllData() {
        allAudioFile.Clear();
        fileNameCache = "";
        audioLibrarySelected = null;
    }

    public IEnumerator InitHandler() {
        CloseLibrary();
        yield return StartCoroutine(RefreshAudioList());
    }

    public void CloseLibrary() {
        contentEdit.enabled = true;
        audioLibrary.SetActive(false);
        ToastMessageHandler.Instance.DeactiveToastMessage();
        BackHandler.Instance.AssignBackEvent(null);
    }

    public void OpenLibrary(Action<string> _ChooseEvent) {
        contentEdit.enabled = false;
        ChooseEvent = _ChooseEvent;
        audioLibrary.SetActive(true);
        SpawnAllAudioListObj();
        BackHandler.Instance.AssignBackEvent(CloseLibrary);
    }

    public void UploadNewAudio() {
        FileManager.Instance.OpenFile(FileType.audio, AddNewAudio);
    }

    public void AddNewAudio(string url) {
        string urlWithoutSpace = url.Replace(" ", "");
        string savePath = Path.Combine(StaticUrl.audioFolderPath, Path.GetFileName(urlWithoutSpace));
        File.Copy(url, savePath, true);
        SpawnAllAudioListObj();
    }

    private void DeleteAudioByFileName() {
        string localPath = Path.Combine(StaticUrl.audioFolderPath, fileNameCache);
        if (File.Exists(localPath)) {
            File.Delete(localPath);
            int index = allAudioFile.FindIndex(result => result.fileName == fileNameCache);
            allAudioFile.RemoveAt(index);
        }
        SpawnAllAudioListObj();
    }

    private void SpawnAllAudioListObj() {
        if (audioLibrarySelected != null) {
            audioLibrarySelected.OnDeselect();
            audioLibrarySelected = null;
        }
        ResetAllAudioListObj();
        StartCoroutine(RefreshAudioList());
    }

    private void SpawnAudioListObj(AudioFile audioFile) {
        GameObject g = audioLibraryObjPool.GetObjectFromPool();
        Transform gT = g.transform;
        gT.SetParent(audioLibraryContent);
        gT.localScale = Vector3.one;
        gT.SetAsLastSibling();
        gT.GetComponent<AudioLibraryObj>().InitObj(audioFile);
    }

    private void ResetAllAudioListObj() {
        AudioLibraryObj[] audioListObjs = audioLibraryContent.GetComponentsInChildren<AudioLibraryObj>();
        for (int i = 0; i < audioListObjs.Length; i++) {
            audioLibraryObjPool.AddObjectToPool(audioListObjs[i].gameObject);
        }
    }

    private IEnumerator RefreshAudioList() {
        string[] allAudioFileName = Directory.GetFiles(StaticUrl.audioFolderPath, "*.mp3", SearchOption.AllDirectories);
        for (int i = 0; i < allAudioFileName.Length; i++) {
            string fileName = Path.GetFileName(allAudioFileName[i]);
            AudioFile audioFile = new AudioFile();
            if (!allAudioFile.Exists(result => result.fileName == fileName)) {
                string streamUrl = string.Format("file://{0}", allAudioFileName[i]);
                using (WWW www = new WWW(streamUrl)) {
                    yield return www;
                    audioFile.fileName = fileName;
                    audioFile.clip = NAudioPlayer.FromMp3Data(www.bytes);
                    allAudioFile.Add(audioFile);
                    ProcessNotifHandler.Instance.ActivePanel("Initializing " + fileName);
                }
            } else {
                audioFile = allAudioFile.Find(result => result.fileName == fileName);
            }
            SpawnAudioListObj(audioFile);
        }
        ProcessNotifHandler.Instance.Done();
    }

    public void ConfirmDeleteAudioByFileName(string fileName) {
        fileNameCache = fileName;
        ConfirmationHandler.Instance.ActivePanel("Delete " + fileNameCache + "?" +
            "\nAll scene that use this audio will be removed.", DeleteAudioByFileName);
    }

    public AudioFile GetAudioFileByName(string fileName) {
        if (allAudioFile.Exists(result => result.fileName == fileName)) {
            return allAudioFile.Find(result => result.fileName == fileName);
        } else {
            return null;
        }
    }

    public void Audio() {
        if (ChooseEvent != null) {
            ChooseEvent.Invoke(audioLibrarySelected.GetAudioFileName());
        }
    }

    public void OnAudioLibrarySelected(AudioLibraryObj obj) {
        if (audioLibrarySelected != null) {
            if(audioLibrarySelected != obj) {
                audioLibrarySelected.OnDeselect();
            }
        }
        audioLibrarySelected = obj;
    }

    public void OnChoose() {
        if(audioLibrarySelected == null) {
            return;
        } else {
            if (ChooseEvent != null) {
                ChooseEvent.Invoke(audioLibrarySelected.GetAudioFileName());
                CloseLibrary();
            }
        }     
    }
}
