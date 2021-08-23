using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SphereEditModeHandler : MonoBehaviour
{
    public Renderer sphereRend;
    public Transform spherePivot;
    public Texture defaultTex;
    private VrData.RoomComponent currentRoomComponent;

    public static SphereEditModeHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    public void InitHandler() {
        List<VrData.RoomComponent> sceneList = SessionHandler.Instance.VrDataRoomList;
        bool isHavingScene = sceneList.Count > 0;
        if (!isHavingScene) {
            VrVideoHandler.Instance.StopVid();
            sphereRend.material.mainTexture = defaultTex;
        }
    }

    public void SetSphere(VrData.RoomComponent roomComponent) {
        currentRoomComponent = roomComponent;
        SetRoomRotation();
        SetSphereTexture();
    }

    public void SetRoomRotation() {
        spherePivot.transform.localRotation = Quaternion.Euler
            (0, currentRoomComponent.roomRotation.y, 0);
    }

    public void SetSphereTexture() {
        VrVideoHandler.Instance.StopVid();
        if (Path.GetExtension(currentRoomComponent.roomTexture) == ".mp4") {
            sphereRend.material.mainTexture = defaultTex;
            string videoUrl = Path.Combine(StaticUrl.imageFolderPath, currentRoomComponent.roomTexture);
            VrVideoHandler.Instance.PlayVid(videoUrl);
        } else {
            //sphereRend.material.mainTexture = VrDataHandler.Instance.GetTextureByFileName(currentRoomComponent.roomTexture);
            StartCoroutine(Load360Texture());
        }
    }

    private IEnumerator Load360Texture() {
        ProcessNotifHandler.Instance.ActivePanel("Load scene " + currentRoomComponent.roomName);
        yield return new WaitForEndOfFrame();
        string path = Path.Combine(StaticUrl.imageFolderPath, currentRoomComponent.roomTexture);
        Texture2D tex = new Texture2D(4, 4, TextureFormat.ARGB32, false);
        byte[] fileData;
        fileData = File.ReadAllBytes(path);
        tex.LoadImage(fileData);
        yield return tex;
        sphereRend.material.mainTexture = null;
        Resources.UnloadUnusedAssets();
        sphereRend.material.mainTexture = tex;
        ProcessNotifHandler.Instance.Done();
    }

    public void SetDefault() {
        sphereRend.material.mainTexture = defaultTex;
        spherePivot.transform.localRotation = Quaternion.identity;
    }
}
