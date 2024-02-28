using Crosstales.FB.Demo;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class TutorialPageObj : MonoBehaviour
{
    public int index;
    [SerializeField]
    private Text textPage;
    private VrData.TutorialSlide tutorialSlideData;

    [Header("Expand/Shrink Component")]
    [SerializeField]
    private Sprite spriteUp;
    [SerializeField]
    private Sprite spriteDown;
    [SerializeField]
    private Image imageToggle;
    [SerializeField]
    private float yExpand;
    [SerializeField]
    private float yShrink;
    [SerializeField]
    private float xRect;
    [SerializeField]
    private RectTransform tutorialPageObjRect;
    [SerializeField]
    private InputField textTitle;
    [SerializeField]
    private InputField textDescription;
    [SerializeField]
    private InputField textImage;
    private string imageUrl;
    private string imageTargetUrl;

    public void InitObj(int indexSlide, VrData.TutorialSlide data, bool isExpand = false) {
        index = indexSlide;
        tutorialSlideData = data;
        textTitle.text = tutorialSlideData.title;
        textDescription.text = tutorialSlideData.description;
        if (!string.IsNullOrEmpty(tutorialSlideData.textureUrl)) {
            string fileTargetUrl = $"{StaticUrl.projectPath}{tutorialSlideData.textureUrl}";
            if (fileTargetUrl.Length > 30) {
                fileTargetUrl = "..." + fileTargetUrl.Substring(fileTargetUrl.Length - 25);
            }
            textImage.text = fileTargetUrl;
        }
        textPage.text = $"Page {index + 1}";
        if (isExpand) {
            OnExpand();
        } else {
            OnShrink();
        }
    }

    public void OnLayoutToggle() {
        bool isExpand = imageToggle.sprite == spriteDown;
        if (isExpand) {
            OnShrink();
        } else {
            OnExpand();
        }
    }

    private void OnExpand() {
        imageToggle.sprite = spriteDown;
        tutorialPageObjRect.sizeDelta = new Vector2(xRect, yExpand);
        TutorialHandler.Instance.RefreshContentRect();
    }

    private void OnShrink() {
        imageToggle.sprite = spriteUp;
        tutorialPageObjRect.sizeDelta = new Vector2(xRect, yShrink);
        TutorialHandler.Instance.RefreshContentRect();
    }

    public void OnEndEditTitle() {
        tutorialSlideData.title = textTitle.text;
    }

    public void OnEndEditDescription() {
        tutorialSlideData.description = textDescription.text;
    }

    public void AddImage() {
        TutorialHandler.Instance.OnActivePopupConfirmImageUpload(delegate {
            FileManager.Instance.OpenFile(FileType.image, AddImageDone);
        });  
    }

    public void AddImageDone(string url) {
        imageUrl = url;
        FileInfo fileInfo = new FileInfo(url);
        if (fileInfo.Length > 1000000) {
            MessageHandler.Instance.ActivePanel("Max file size is 1MB");
            return;
        }
        string fileNameWithoutSpace = Path.GetFileName(url.Replace(" ", ""));
        string textureUrl = $"/{StaticUrl.imageTutorialFolder}/{fileNameWithoutSpace}";
        string fileTargetUrl = $"{StaticUrl.projectPath}{textureUrl}";
        imageTargetUrl = fileTargetUrl;
        File.Copy(imageUrl, fileTargetUrl, true);
        tutorialSlideData.textureUrl = textureUrl;

        if (fileTargetUrl.Length > 30) {
            fileTargetUrl = "..." + fileTargetUrl.Substring(fileTargetUrl.Length - 25);
        }
        textImage.text = fileTargetUrl;
    }

    public void ConfirmDeleteHotspot() {
        ConfirmationHandler.Instance.ActivePanel("Delete page?", DeleteTutorialPage, null, false);
    }

    private void DeleteTutorialPage() {
        if (File.Exists(imageTargetUrl))
            File.Delete(imageTargetUrl);
        TutorialHandler.Instance.DeleteTutorialPage(this);
    }
}
