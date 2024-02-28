using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public class VrDataHandler : MonoBehaviour {
    public List<string> scenarioNameList = new List<string>();
    [SerializeField]
    private string lastSaveImagePath;
    [SerializeField]
    private List<TextureCached> textureCachedList;
    private Texture2D tex;

    [Serializable]
    public class TextureCached {
        public string fileName;
        public string path;
        //public Texture2D tex;
        public Texture2D thumbnail;
    }

    public static VrDataHandler Instance { get; private set; }



    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
        tex = new Texture2D(4, 4, TextureFormat.DXT1, false);
    }

    public void ResetAllData() {
        scenarioNameList.Clear();
        lastSaveImagePath = null;
        textureCachedList.Clear();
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
        RefreshAllRoomTargetWhenSelectNewFirstScene(index);
        SetScenarioNameList();
        SceneListHandler.Instance.SpawnAllSpawnSceneThumbnail();
        SceneThumbnail thumbnail = SceneListHandler.Instance.GetThumbnailByVrRoom(tmp);
        thumbnail.SelectScenario();
        MessageHandler.Instance.ActivePanel("Set as first scene success");
    }

    public void SetOrderScenario(int currentIndex, int newIndex)
    {
        VrData.RoomComponent tmp = SceneListHandler.Instance.GetCurrentVrRoom();
        SessionHandler.Instance.VrDataRoomList.RemoveAt(currentIndex);
        SessionHandler.Instance.VrDataRoomList.Insert(newIndex, tmp);
        RefreshAllRoomTargetWhenSelectNewOrderScene(currentIndex, newIndex);
        SetScenarioNameList();
        SceneListHandler.Instance.SpawnAllSpawnSceneThumbnail();
        SceneThumbnail thumbnail = SceneListHandler.Instance.GetThumbnailByVrRoom(tmp);
        thumbnail.SelectScenario();
        MessageHandler.Instance.ActivePanel($"Set scene order to {newIndex + 1} success");
    }

    public bool IsCurrentSceneFirstScenario() {
        return SessionHandler.Instance.VrDataRoomList[0] == StaticData.currentSceneThumbnail.GetVrRoom();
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
        //Destroy(textureCached.tex);
        Destroy(textureCached.thumbnail);
        textureCachedList.Remove(textureCached);
        File.Delete($"{StaticUrl.projectPath}{fileName}");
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

    public void RefreshAllRoomTargetWhenSelectNewFirstScene(int index)
    {
        for (int i = 0; i < SessionHandler.Instance.VrDataRoomList.Count; i++)
        {
            for (int j = 0; j < SessionHandler.Instance.VrDataRoomList[i].roomButton.Count; j++)
            {
                VrData.RoomButton roomButton = SessionHandler.Instance.VrDataRoomList[i].roomButton[j];
                if (roomButton.roomTargetIndex == 0)
                {
                    roomButton.roomTargetIndex = index;
                }
                else if (roomButton.roomTargetIndex == index)
                {
                    roomButton.roomTargetIndex = 0;
                }
            }
        }
    }

    public void RefreshAllRoomTargetWhenSelectNewOrderScene(int currentIndex, int newIndex)
    {
        List<int> cacheNewInt = new List<int>();
        for (int i = 0; i < SessionHandler.Instance.VrDataRoomList.Count; i++)
        {
            cacheNewInt.Add(i);
        }
        int cacheIndex = cacheNewInt[currentIndex];
        cacheNewInt.RemoveAt(currentIndex);
        cacheNewInt.Insert(newIndex, cacheIndex);
        for (int i = 0; i < SessionHandler.Instance.VrDataRoomList.Count; i++)
        {
            for (int j = 0; j < SessionHandler.Instance.VrDataRoomList[i].roomButton.Count; j++)
            {
                VrData.RoomButton roomButton = SessionHandler.Instance.VrDataRoomList[i].roomButton[j];
                roomButton.roomTargetIndex = cacheNewInt.IndexOf(roomButton.roomTargetIndex);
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

    public IEnumerator SetTextureCachedByPath(string path, string textureUrl) {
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
        newTextureCached.fileName = textureUrl;
        tex = new Texture2D(4, 4, TextureFormat.ARGB32, false);
        byte[] fileData;
        fileData = File.ReadAllBytes(path);
        tex.LoadImage(fileData);
        yield return tex;
        //newTextureCached.tex = tex;

        Vector2 thumbnailSize = GetThumbnailSize(tex, 256);
        newTextureCached.thumbnail = Resize(tex, (int)thumbnailSize.x, (int)thumbnailSize.y);
        //newTextureCached.thumbnail = TextureScaler.scaled(tex, (int)thumbnailSize.x, (int)thumbnailSize.y);
        //newTextureCached.thumbnail = TextureScale.Bilinear(tex, (int)thumbnailSize.x, (int)thumbnailSize.y);

        textureCachedList.Add(newTextureCached);
        tex = null;
        Resources.UnloadUnusedAssets();
    }

    Texture2D Resize(Texture2D texture2D, int targetX, int targetY) {
        RenderTexture rt = new RenderTexture(targetX, targetY, 24);
        RenderTexture.active = rt;
        Graphics.Blit(texture2D, rt);
        Texture2D result = new Texture2D(targetX, targetY);
        result.ReadPixels(new Rect(0, 0, targetX, targetY), 0, 0);
        result.Apply();
        return result;
    }

    public void ReplaceImageFile(string newFilePath) {
        FileInfo fileInfo = new FileInfo(newFilePath);
        if (fileInfo.Length > 5000000) {
            MessageHandler.Instance.ActivePanel("Max file size is 5MB");
            return;
        }
        string fileName = SceneListHandler.Instance.GetCurrentVrRoom().roomTexture;
        string newFileName = Path.GetFileName(newFilePath);
        string newExt = Path.GetExtension(newFileName).ToLower();
        string oldExt = Path.GetExtension(fileName).ToLower();
        if (oldExt != newExt) {
            if (IsExtensionImg(oldExt) && IsExtensionImg(newExt)) {

            } else {
                MessageHandler.Instance.ActivePanel("File format must be the same");
                return;
            }
        }
        TextureCached textureCached = textureCachedList.Find(data => data.fileName == fileName);
        if (textureCached == null) {
            string localFilePath = $"{StaticUrl.projectPath}{fileName}";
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

    public void AddImageMapFile(string newFilePath)
    {
        FileInfo fileInfo = new FileInfo(newFilePath);
        if (fileInfo.Length > 5000000)
        {
            MessageHandler.Instance.ActivePanel("Max file size is 5MB");
            return;
        }
        string newFileName = Path.GetFileName(newFilePath);
        SceneListHandler.Instance.GetCurrentVrRoom().roomMapTexture = $"/{StaticUrl.imageMapFolder}/{newFileName}";
        string fileName = SceneListHandler.Instance.GetCurrentVrRoom().roomMapTexture;
        string localFilePath = $"{StaticUrl.projectPath}{fileName}";
        File.Copy(newFilePath, localFilePath, true);
        SceneComponentHandler.Instance.OnUpdateMapImage();
    }

    private IEnumerator ReplaceTextureCachedByPath(TextureCached textureCached) {
        tex = new Texture2D(4, 4, TextureFormat.ARGB32, false);
        byte[] fileData;
        fileData = File.ReadAllBytes(textureCached.path);
        tex.LoadImage(fileData);
        yield return tex;
        //Destroy(textureCached.tex);
        Destroy(textureCached.thumbnail);
        //textureCached.tex = tex;
        Vector2 thumbnailSize = GetThumbnailSize(tex, 256);
        textureCached.thumbnail = Resize(tex, (int)thumbnailSize.x, (int)thumbnailSize.y);
        //textureCached.thumbnail = TextureScale.Bilinear(tex, (int)thumbnailSize.x, (int)thumbnailSize.y);
        SphereEditModeHandler.Instance.SetSphereTexture();
        SceneComponentHandler.Instance.OnUpdateReplaceImage();
        tex = null;
        Resources.UnloadUnusedAssets();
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

    //public Texture2D GetTextureByFileName(string fileName) {
    //    TextureCached textureCached = textureCachedList.Find(data => data.fileName == fileName);
    //    return textureCached.tex;
    //}

    private bool IsExtensionImg(string ext) {
        if (ext == ".jpg" || ext == ".jpeg" || ext == ".png") {
            return true;
        } else {
            return false;
        }
        #endregion
    }
}
