using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProcessNotifHandler : PanelObject {
    [SerializeField]
    private Text messageText;
    [SerializeField]
    private RectTransform messageRect;
    private float DefaultRectHeigth;
    private float TextRowHeigth;

    public static ProcessNotifHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
        DefaultRectHeigth = messageRect.sizeDelta.y;
        TextRowHeigth = GetMessageRectHeight("");
        overlay.SetActive(false);
    }

    public void ActivePanel(string message) {
        int rowAmount = Mathf.CeilToInt(GetMessageRectHeight(message) / TextRowHeigth);
        overlay.SetActive(true);
        messageText.text = message;
        messageRect.sizeDelta = new Vector2(messageRect.sizeDelta.x, DefaultRectHeigth * rowAmount);
    }

    public float GetMessageRectHeight(string s) {
        TextGenerator textGen = new TextGenerator();
        Vector2 contentSize = new Vector2(messageText.rectTransform.rect.size.x, messageText.rectTransform.rect.size.y);
        TextGenerationSettings generationSettings = messageText.GetGenerationSettings(contentSize);
        float height = Mathf.Floor(textGen.GetPreferredHeight(s, generationSettings));
        return height;
    }

    public void Done() {
        overlay.SetActive(false);
    }

    public bool IsOverlayActive() {
        return overlay.activeSelf;
    }
}
