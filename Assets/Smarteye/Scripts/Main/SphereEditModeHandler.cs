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
            sphereRend.material.mainTexture = VrDataHandler.Instance.GetTextureByFileName
                        (currentRoomComponent.roomTexture);
        }
    }

    public void SetDefault() {
        sphereRend.material.mainTexture = defaultTex;
        spherePivot.transform.localRotation = Quaternion.identity;
    }
}
