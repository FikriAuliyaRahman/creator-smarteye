using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConfigRoomInfo : MonoBehaviour
{
    public GameObject canvasInfo;
    [SerializeField]
    private Transform cameraPreview;
    public Text textTitle;
    public Text textInfo;
    private VrData.RoomInfo currentInfoData;
    private RectTransform canvasInfoRect;
    private RectTransform textInfoRect;
    private RectTransform textTitleRect;
    private Vector2 canvasDefaultRectSize;
    private float defaultTitleWidth;
    private float defaultContentRectHeigth;

    private void Awake() {
        canvasInfoRect = canvasInfo.GetComponent<RectTransform>();
        textInfoRect = textInfo.GetComponent<RectTransform>();
        textTitleRect = textTitle.GetComponent<RectTransform>();
        canvasDefaultRectSize = canvasInfoRect.sizeDelta;
        defaultTitleWidth = canvasInfoRect.sizeDelta.x;
        defaultContentRectHeigth = textInfoRect.sizeDelta.y;
    }

    public void InitHandler(VrData.RoomInfo roomInfo) {
        currentInfoData = roomInfo;
        this.transform.localRotation = Quaternion.Euler(currentInfoData.buttonRotation);
        cameraPreview.rotation = this.transform.rotation;
        UpdatePreview(currentInfoData);
    }

    public void UpdatePreview(VrData.RoomInfo roomInfo) {
        textTitle.text = roomInfo.title;
        textInfo.text = roomInfo.info;
        SetInfoRectSize(roomInfo.info);
    }

    private void SetInfoRectSize(string info) {
        canvasInfoRect.sizeDelta = canvasDefaultRectSize;
        if (string.IsNullOrEmpty(info)) {
            float titleWidth = 0;
            float titleWidthText = GetMessageRectWidth(textTitle);
            if (titleWidthText < 520) {
                titleWidth = titleWidthText + 80;
            } else {
                titleWidth = defaultTitleWidth;
            }
            canvasInfoRect.sizeDelta = new Vector2(titleWidth, 60);
        } else {
            float textRowHeigth = GetMessageRectHeight(textInfo, "");
            int rowAmount = Mathf.CeilToInt(GetMessageRectHeight(textInfo) / textRowHeigth);
            textInfoRect.sizeDelta = new Vector2(textInfoRect.sizeDelta.x, defaultContentRectHeigth * rowAmount);
            if (textInfoRect.sizeDelta.y > 300) {
                canvasInfoRect.sizeDelta = new Vector2(canvasInfoRect.sizeDelta.x, 300 + 160);
            } else {
                canvasInfoRect.sizeDelta = new Vector2(canvasInfoRect.sizeDelta.x, textInfoRect.sizeDelta.y + 160);
            }
        }
    }

    private float GetMessageRectHeight(Text text, string s = null) {
        if (s == null) {
            s = text.text;
        }
        RectTransform textRect = text.GetComponent<RectTransform>();
        TextGenerator textGen = new TextGenerator();
        Vector2 contentSize = new Vector2(textRect.rect.size.x, textRect.rect.size.y);
        TextGenerationSettings generationSettings = text.GetGenerationSettings(contentSize);
        float height = Mathf.Floor(textGen.GetPreferredHeight(s, generationSettings));
        return height;
    }

    private float GetMessageRectWidth(Text text, string s = null) {
        if (s == null) {
            s = text.text;
        }
        RectTransform textRect = text.GetComponent<RectTransform>();
        TextGenerator textGen = new TextGenerator();
        Vector2 contentSize = new Vector2(textRect.rect.size.x, textRect.rect.size.y);
        TextGenerationSettings generationSettings = text.GetGenerationSettings(contentSize);
        float width = Mathf.Floor(textGen.GetPreferredWidth(s, generationSettings));
        return width;
    }
}
