using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class ConfigVideo : MonoBehaviour
{
    [SerializeField]
    private GameEvent OnVideoPrepareInit;
    [SerializeField]
    private GameEvent OnVideoPrepareDone;

    [SerializeField]
    private Text title;
    [SerializeField]
    private Text caption;
    [SerializeField]
    private Text message;

    [SerializeField]
    private GameObject buttonNext;
    [SerializeField]
    private GameObject buttonPrev;

    public GameObject canvasVideo;
    [SerializeField]
    private Transform cameraPreview;
    [SerializeField]
    private VideoPlayer videoPlayer;
    [SerializeField]
    private RawImage rawImage;
    [SerializeField]
    private AspectRatioFitter aspectRatio;
    [SerializeField]
    private TextVerticalFitter textVerticalFitter;

    private VrData.VideoSlidePopup currentVideoData;
    private int currentIndex = 0;

    public void InitHandler(VrData.VideoSlidePopup videoData) {
        currentVideoData = videoData;
        this.transform.localRotation = Quaternion.Euler(videoData.iconRotation);
        if(cameraPreview != null)
            cameraPreview.rotation = this.transform.rotation;
        currentIndex = 0;
        UpdateTitle(currentVideoData.content.title);
    }

    public void UpdatePreview(VrData.VideoSlidePopup videoData) {
        currentVideoData = videoData;
        UpdateTitle(currentVideoData.content.title);
        SelectSlide(currentIndex);
    }

    public void SelectSlide(int index) {
        currentIndex = index;
        UpdateButtonNextPrev();
        UpdateCaption(currentVideoData.content.slides[currentIndex].description);
        UpdateVideoUrl();
        textVerticalFitter.SetText(currentVideoData.content.slides[currentIndex].description);
    }

    public void UpdateTitle(string content) {
        title.text = content;
    }

    public void UpdateCaption(string content) {
        caption.text = content;
    }

    public void UpdateVideoUrl() {
        OnVideoPrepareInit.Raise();
        string videoUrl = currentVideoData.content.slides[currentIndex].videoURL;
        rawImage.color = Color.clear;
        StopAllCoroutines();
        videoPlayer.Stop();
        if (string.IsNullOrEmpty(videoUrl)) {
            message.text = "Url is empty...";
            return;
        }
        message.text = "Loading video...";
        VideoAPI.Instance.GetVideoId(currentVideoData.content.slides[currentIndex], GetVideoDone);
    }

    public void GetVideoDone(VrData.VideoSlide videoSlide, string result, bool isSuccess) {
        if (currentVideoData.content.slides[currentIndex].videoURL != videoSlide.videoURL)
            return;
        if (isSuccess) {
            VrData.VideoId videoDataId = JsonUtility.FromJson<VrData.VideoId>(result);
            //videoSlide.videoId = videoDataId.url;
            PlayVideo(videoDataId.url);
        } else {
            message.text = "Cannot load video";
        }
    }

    public void PlayVideo(string id) {
        videoPlayer.url = id;
        if (!this.gameObject.activeSelf)
            return;
        StartCoroutine(PlayVideoCoroutine());
    }

    public IEnumerator PlayVideoCoroutine() {
        ClearOutRenderTexture(videoPlayer.targetTexture);
        videoPlayer.Prepare();
        while (!videoPlayer.isPrepared) {
            yield return new WaitForEndOfFrame();
        }
        message.text = "";
        rawImage.color = Color.white;
        rawImage.texture = videoPlayer.texture;
        aspectRatio.aspectRatio = (float)videoPlayer.texture.width / (float)videoPlayer.texture.height;
        videoPlayer.Play();
        OnVideoPrepareDone.Raise();
    }

    private void ClearOutRenderTexture(RenderTexture renderTexture) {
        RenderTexture rt = RenderTexture.active;
        RenderTexture.active = renderTexture;
        GL.Clear(true, true, Color.clear);
        RenderTexture.active = rt;
    }

    public void UpdateButtonNextPrev() {
        buttonNext.SetActive(false);
        buttonPrev.SetActive(false);
        int slidesCount = currentVideoData.content.slides.Count;
        if (slidesCount == 1)
            return;
        if (currentIndex == 0) {
            buttonNext.SetActive(true);
        } else if (currentIndex == slidesCount - 1) {
            buttonPrev.SetActive(true);
        } else {
            buttonNext.SetActive(true);
            buttonPrev.SetActive(true);
        }
    }

    public void OnNextButton() {
        int slidesCount = currentVideoData.content.slides.Count;
        int newIndex = currentIndex + 1;
        if (newIndex >= slidesCount)
            return;
        SelectSlide(newIndex);

    }

    public void OnPreviousButton() {
        int newIndex = currentIndex - 1;
        if (newIndex < 0)
            return;
        SelectSlide(newIndex);
    }

    public void StopVideo() {
        videoPlayer.Stop();
    }

    private void OnDisable() {
        videoPlayer.Stop();
    }
}
