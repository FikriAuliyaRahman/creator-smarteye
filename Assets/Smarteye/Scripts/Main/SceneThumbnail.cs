using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using NReco.VideoConverter;

public class SceneThumbnail : MonoBehaviour
{
    [SerializeField]
    private GameObject outline;
    [SerializeField]
    private GameObject icon_Home;
    [SerializeField]
    private GameObject icon_Vid;
    [SerializeField]
    private Text text_Footer;
    [SerializeField]
    private RawImage thumbnailRawImage;
    [SerializeField]
    private AspectRatioFitter thumbnailRatio;
    [SerializeField]
    private VrData.RoomComponent sceneRoomComponent;

    public void InitScenarioRoomObj(VrData.RoomComponent data) {
        icon_Home.SetActive(VrDataHandler.Instance.GetIndexByVRRoom(data) == 0);
        sceneRoomComponent = data;
        RefrestTextFooter();
        RefrestThumbnail();
        DeselectScenario();
    }

    private IEnumerator GetVideoThumbnail() {
        string thumbnailUrl = Path.Combine(StaticUrl.imageFolderPath, "temp.jpg");
        string videoUrl = Path.Combine(StaticUrl.imageFolderPath, sceneRoomComponent.roomTexture);
        FFMpegConverter ffMpeg = new FFMpegConverter();
        ffMpeg.GetVideoThumbnail(videoUrl, thumbnailUrl);
        while (!File.Exists(thumbnailUrl)) {
            yield return null;
        }
        byte[] fileData;
        Texture2D tex = new Texture2D(4, 4, TextureFormat.ARGB32, false);
        fileData = File.ReadAllBytes(thumbnailUrl);
        tex.LoadImage(fileData);
        yield return tex;
        thumbnailRawImage.texture = tex;
        thumbnailRatio.aspectRatio = (float)tex.width / (float)tex.height;
        File.Delete(thumbnailUrl);
    }

    public void RefrestTextFooter() {
        text_Footer.text = sceneRoomComponent.roomName;
    }

    public void RefrestThumbnail() {
        if (Path.GetExtension(sceneRoomComponent.roomTexture) == ".mp4") {
            icon_Vid.SetActive(true);
            StartCoroutine(GetVideoThumbnail());
        } else {
            icon_Vid.SetActive(false);
            Texture2D thumbnailTex = VrDataHandler.Instance.GetThumbnailByFileName(sceneRoomComponent.roomTexture);
            if (thumbnailTex != null) {
                thumbnailRawImage.texture = thumbnailTex;
                thumbnailRatio.aspectRatio = (float)thumbnailTex.width / (float)thumbnailTex.height;
            }
        }
    }

    public void SelectScenario() {
        SceneComponentHandler.Instance.SelectThumbnail(this);
        SphereEditModeHandler.Instance.SetSphere(sceneRoomComponent);
        outline.SetActive(true);
    }

    public void DeselectScenario() {
        outline.SetActive(false);
    }

    public VrData.RoomComponent GetVrRoom() {
        return sceneRoomComponent;
    }
}
