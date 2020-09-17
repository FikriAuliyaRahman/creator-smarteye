using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public class VrDataHandler : MonoBehaviour
{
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
    public void AddNewScene(VrData.RoomComponent roomComponent) {
        SessionHandler.Instance.VrDataRoomList.Add(roomComponent);
        SessionHandler.Instance.WriteVrData();
    }

    public int GetIndexByVRRoom(VrData.RoomComponent roomComponent) {
        return SessionHandler.Instance.VrDataRoomList.IndexOf(roomComponent);
    }
    #endregion

    #region VR Data Media
    public void CopyImageFile(string url) {
        int imageFileIndex = 1;
        string savePath = "";
        string ext = Path.GetExtension(url);
        while (File.Exists(Path.Combine(StaticUrl.imageFolderPath, imageFileIndex.ToString() + ext))) {
            imageFileIndex++;
        }
        savePath = Path.Combine(StaticUrl.imageFolderPath, imageFileIndex.ToString() + ext);
        lastSaveImagePath = savePath;
        File.Copy(url, savePath, true);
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
