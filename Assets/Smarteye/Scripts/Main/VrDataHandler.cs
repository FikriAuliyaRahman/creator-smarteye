using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public class VrDataHandler : MonoBehaviour
{
    public List<string> scenarioNameList = new List<string>();
    [SerializeField]
    private string lastSaveImagePath;
    [SerializeField]
    private List<TextureCached> textureCachedList;

    [Serializable]
    public class TextureCached {
        public string fileName;
        public string path;
        public Texture2D tex;
        public Texture2D thumbnail;
    }

    public static VrDataHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }
    #region VR Room List Component
    public void SetScenarioNameList() {
        scenarioNameList.Clear();
        for (int i = 0; i < SessionHandler.Instance.VrDataRoomList.Count; i++) {
            scenarioNameList.Add(SessionHandler.Instance.VrDataRoomList[i].roomName);
        }
    }

    public void AddNewScene(VrData.RoomComponent roomComponent) {
        SessionHandler.Instance.VrDataRoomList.Add(roomComponent);
        SessionHandler.Instance.WriteVrData();
    }

    public int GetIndexByVRRoom(VrData.RoomComponent roomComponent) {
        return SessionHandler.Instance.VrDataRoomList.IndexOf(roomComponent);
    }

    public void SetAsFirstScenario(int index) {
        VrData.RoomComponent tmp = SessionHandler.Instance.VrDataRoomList[index];
        SessionHandler.Instance.VrDataRoomList[index] = SessionHandler.Instance.VrDataRoomList[0];
        SessionHandler.Instance.VrDataRoomList[0] = tmp;
        SceneListHandler.Instance.SpawnAllSpawnSceneThumbnail();
    }

    public void DeleteRoomComponentByIndex(int index) {
        DeleteImage(index);
        SessionHandler.Instance.VrDataRoomList.RemoveAt(index);
        RefreshAllRoomTargetWhenDelete(index);
        if (SessionHandler.Instance.VrDataRoomList.Count == 0) {
            SceneComponentHandler.Instance.RefreshScenePanel();
            SphereEditModeHandler.Instance.SetDefault();
        }
        SetScenarioNameList();
        SceneListHandler.Instance.SpawnAllSpawnSceneThumbnail();
        SessionHandler.Instance.WriteVrData();
    }

    public void DeleteImage(int index) {
        string fileName = SessionHandler.Instance.VrDataRoomList[index].roomTexture;
        TextureCached textureCached = textureCachedList.Find(data => data.fileName == fileName);
        textureCachedList.Remove(textureCached);
        File.Delete(Path.Combine(StaticUrl.imageFolderPath, fileName));
    }

    public void RefreshAllRoomTargetWhenDelete(int index) {
        for (int i = 0; i < SessionHandler.Instance.VrDataRoomList.Count; i++) {
            for (int j = 0; j < SessionHandler.Instance.VrDataRoomList[i].roomButton.Count; j++) {
                VrData.RoomButton roomButton = SessionHandler.Instance.VrDataRoomList[i].roomButton[j];
                if (roomButton.roomTargetIndex == index) {
                    roomButton.roomTargetIndex = 0;
                } else if (roomButton.roomTargetIndex > index) {
                    roomButton.roomTargetIndex -= 1;
                }
            }
        }
    }
    #endregion

    #region VR Data Media
    public void CopyImageFile(string url) {
        File.Copy(url, GetAvailableImageName(url), true);
    }

    private string GetAvailableImageName(string url) {
        int imageFileIndex = 1;
        string savePath = "";
        string ext = Path.GetExtension(url);
        while (File.Exists(Path.Combine(StaticUrl.imageFolderPath, imageFileIndex.ToString() + ext))) {
            imageFileIndex++;
        }
        savePath = Path.Combine(StaticUrl.imageFolderPath, imageFileIndex.ToString() + ext);
        lastSaveImagePath = savePath;
        return savePath;
    }

    public string GetLastSaveImagePath() {
        return lastSaveImagePath;
    }

    public IEnumerator SetTextureCachedByPath(string path) {
        if (!File.Exists(path)) {
            Debug.LogWarning("File path didn't exist : " + path);
            yield break;
        }
        if (Path.GetExtension(path) == ".mp4") {
            Debug.Log("File is video : " + path);
            yield break;
        }
        TextureCached newTextureCached = new TextureCached();
        newTextureCached.path = path;
        newTextureCached.fileName = Path.GetFileName(path);
        Texture2D tex = new Texture2D(4, 4, TextureFormat.ARGB32, false);
        byte[] fileData;
        fileData = File.ReadAllBytes(path);
        tex.LoadImage(fileData);
        yield return tex;
        newTextureCached.tex = tex;

        Vector2 thumbnailSize = GetThumbnailSize(tex, 256);
        newTextureCached.thumbnail = TextureScale.Bilinear(tex, (int)thumbnailSize.x, (int)thumbnailSize.y);

        textureCachedList.Add(newTextureCached);
    }

    public void ReplaceImageFile(string newFilePath) {
        string fileName = SceneListHandler.Instance.GetCurrentVrRoom().roomTexture;
        string newFileName = Path.GetFileName(newFilePath);
        if (Path.GetExtension(fileName) != Path.GetExtension(newFileName)) {
            MessageHandler.Instance.ActivePanel("File extension must be the same");
            return;
        }
        TextureCached textureCached = textureCachedList.Find(data => data.fileName == fileName);
        if (textureCached == null) {
            string localFilePath = Path.Combine(StaticUrl.imageFolderPath, fileName);
            File.Delete(localFilePath);
            File.Copy(newFilePath, localFilePath, true);
            SphereEditModeHandler.Instance.SetSphereTexture();
            SceneComponentHandler.Instance.OnUpdateReplaceImage();
        } else {
            File.Delete(textureCached.path);
            File.Copy(newFilePath, textureCached.path, true);
            StartCoroutine(ReplaceTextureCachedByPath(textureCached));
        }
    }

    private IEnumerator ReplaceTextureCachedByPath(TextureCached textureCached) {
        Texture2D tex = new Texture2D(4, 4, TextureFormat.ARGB32, false);
        byte[] fileData;
        fileData = File.ReadAllBytes(textureCached.path);
        tex.LoadImage(fileData);
        yield return tex;
        textureCached.tex = tex;
        Vector2 thumbnailSize = GetThumbnailSize(tex, 256);
        textureCached.thumbnail = TextureScale.Bilinear(tex, (int)thumbnailSize.x, (int)thumbnailSize.y);
        SphereEditModeHandler.Instance.SetSphereTexture();
        SceneComponentHandler.Instance.OnUpdateReplaceImage();
    }

    private Vector2 GetThumbnailSize(Texture2D original, int maxPixels) {
        int originalWidth = original.width;
        int originalHeight = original.height;
        double factor;
        if (originalWidth > originalHeight) {
            factor = (double)maxPixels / originalWidth;
        } else {
            factor = (double)maxPixels / originalHeight;
        }
        return new Vector2((int)(originalWidth * factor), (int)(originalHeight * factor));
    }

    public Texture2D GetThumbnailByFileName(string fileName) {
        TextureCached textureCached = textureCachedList.Find(data => data.fileName == fileName);
        return textureCached.thumbnail;
    }

    public Texture2D GetTextureByFileName(string fileName) {
        TextureCached textureCached = textureCachedList.Find(data => data.fileName == fileName);
        return textureCached.tex;
    }
    #endregion
}
