using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using NReco.VideoConverter;

public class SceneThumbnail : MonoBehaviour
{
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
    private VrData.RoomComponent scenarioRoomComponent;

    public void InitScenarioRoomObj(VrData.RoomComponent data) {
        //icon_Home.SetActive(VrDataHandler.Instance.GetRoomIndexByRoomComponent(data) == 0);
        scenarioRoomComponent = data;
        RefrestTextFooter();
        if (Path.GetExtension(scenarioRoomComponent.roomTexture) == ".mp4") {
            icon_Vid.SetActive(true);
            StartCoroutine(GetVideoThumbnail());
        } else {
            icon_Vid.SetActive(false);
            Texture2D thumbnailTex = VrDataHandler.Instance.GetThumbnailByFileName(scenarioRoomComponent.roomTexture);
            if (thumbnailTex != null) {
                thumbnailRawImage.texture = thumbnailTex;
                thumbnailRatio.aspectRatio = (float)thumbnailTex.width / (float)thumbnailTex.height;
            }
        }
    }

    private IEnumerator GetVideoThumbnail() {
        string thumbnailUrl = Path.Combine(StaticUrl.imageFolderPath, "temp.jpg");
        string videoUrl = Path.Combine(StaticUrl.imageFolderPath, scenarioRoomComponent.roomTexture);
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
        text_Footer.text = scenarioRoomComponent.roomName;
    }

    public void SelectScenario() {
        //ScenarioListHandler.Instance.SelectScenarioObj(this);
    }
}
