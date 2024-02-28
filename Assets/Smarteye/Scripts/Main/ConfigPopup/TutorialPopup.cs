using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class TutorialPopup : MonoBehaviour
{
    [SerializeField]
    private Text titleText;
    [SerializeField]
    private Text titleDescription;
    [SerializeField]
    private GameObject canvasPopup;
    [SerializeField]
    private GameObject buttonPrev;
    [SerializeField]
    private GameObject buttonNext;
    [SerializeField]
    private ObjectPool bulletPool;
    [SerializeField]
    private Transform bulletContainer;
    [SerializeField]
    private RawImage image;
    [SerializeField]
    private AspectRatioFitter aspectRatio;
    [SerializeField]
    private Transform player;
    private int currentIndex;
    private VrData.Tutorial tutorialData;

    private void Start() {
        ClosePopup();
    }

    public void InitPopup() {
        canvasPopup.SetActive(true);
        this.transform.rotation = Quaternion.Euler(0, player.eulerAngles.y, 0);
        ResetAllBullet();

        tutorialData = SessionHandler.Instance.VrData.tutorial;
        if (tutorialData.isEnable && VrDataHandler.Instance.IsCurrentSceneFirstScenario()) {
            canvasPopup.SetActive(true);
        } else {
            ClosePopup();
        }
        if (tutorialData.tutorialSlidePopup.Count <= 1) {
            buttonPrev.SetActive(false);
            buttonNext.SetActive(false);
        } else {
            buttonPrev.SetActive(true);
            buttonNext.SetActive(true);
            for (int i = 0; i < tutorialData.tutorialSlidePopup.Count; i++) {
                GameObject g = bulletPool.GetObjectFromPool();
                Transform gT = g.transform;
                gT.SetParent(bulletContainer);
                gT.localScale = Vector3.one;
                gT.localPosition = Vector3.zero;
                gT.localRotation = Quaternion.identity;
                gT.SetAsLastSibling();
                Bullet bullet = gT.GetComponent<Bullet>();
                bullet.OnDeselected();
            }
        }
        currentIndex = 0;
        ActivePage(0);
    }

    public void OnNextButton() {
        int newIndex = currentIndex + 1;
        if (newIndex >= tutorialData.tutorialSlidePopup.Count)
            return;
        ActivePage(newIndex);
    }

    public void OnPrevButton() {
        int newIndex = currentIndex - 1;
        if (newIndex < 0)
            return;
        ActivePage(newIndex);
    }

    public void ActivePage(int index) {
        if (tutorialData.tutorialSlidePopup.Count == 0)
            return;
        if(tutorialData.tutorialSlidePopup.Count > 1) {
            Bullet oldBullet = bulletContainer.GetChild(currentIndex).GetComponent<Bullet>();
            oldBullet.OnDeselected();
            currentIndex = index;
            Bullet newBullet = bulletContainer.GetChild(currentIndex).GetComponent<Bullet>();
            newBullet.OnSelected();
        } else {
            currentIndex = index;
        }
        titleText.text = tutorialData.tutorialSlidePopup[currentIndex].title;
        titleDescription.text = tutorialData.tutorialSlidePopup[currentIndex].description;
        UpdateImageUrl();
    }

    public void ResetAllBullet() {
        Bullet[] objs = bulletContainer.GetComponentsInChildren<Bullet>();
        for (int i = 0; i < objs.Length; i++) {
            bulletPool.AddObjectToPool(objs[i].gameObject);
        }
    }

    public void TogglePopup() {
        canvasPopup.SetActive(!canvasPopup.activeSelf);
        this.transform.rotation = Quaternion.Euler(0, player.eulerAngles.y, 0);
    }

    public void ClosePopup() {
        canvasPopup.SetActive(false);
    }

    public void UpdateImageUrl() {
        image.color = Color.clear;
        string imgUrl = tutorialData.tutorialSlidePopup[currentIndex].textureUrl;
        if (string.IsNullOrEmpty(imgUrl))
            return;
        StartCoroutine(SetTextureByPath(imgUrl));
    }

    private IEnumerator SetTextureByPath(string path) {
        string filePath = $"{StaticUrl.projectPath}{path}";
        if (!File.Exists(filePath)) {
            Debug.LogWarning("File path didn't exist : " + path);
            yield break;
        }
        Texture2D tex = new Texture2D(4, 4, TextureFormat.ARGB32, false);
        byte[] fileData;
        fileData = File.ReadAllBytes(filePath);
        tex.LoadImage(fileData);
        yield return tex;
        image.color = Color.white;
        image.texture = tex;
        aspectRatio.aspectRatio = (float)tex.width / (float)tex.height;
    }
}
