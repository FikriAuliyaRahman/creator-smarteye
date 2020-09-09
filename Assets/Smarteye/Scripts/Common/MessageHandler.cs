using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class Message {
    public string message;
}

public class MessageHandler : PanelObject {
    [SerializeField]
    private Text messageText;
    [SerializeField]
    private RectTransform messageRect;
    private event Action OkEvent;
    private float DefaultRectHeigth;
    private float TextRowHeigth;

    public static MessageHandler Instance { get; private set; }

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

    public void ActivePanel(string message, Action ok = null) {
        int rowAmount = Mathf.CeilToInt(GetMessageRectHeight(message) / TextRowHeigth);
        overlay.SetActive(true);
        OkEvent = ok;
        messageText.text = message;
        messageRect.sizeDelta = new Vector2(messageRect.sizeDelta.x, DefaultRectHeigth * rowAmount);
    }

    public void ActivePanel(Message message, Action ok = null) {
        int rowAmount = Mathf.CeilToInt(GetMessageRectHeight(message.message) / TextRowHeigth);
        overlay.SetActive(true);
        OkEvent = ok;
        messageText.text = message.message;
        messageRect.sizeDelta = new Vector2(messageRect.sizeDelta.x, DefaultRectHeigth * rowAmount);
    }

    public float GetMessageRectHeight(string s) {
        TextGenerator textGen = new TextGenerator();
        Vector2 contentSize = new Vector2(messageText.rectTransform.rect.size.x, messageText.rectTransform.rect.size.y);
        TextGenerationSettings generationSettings = messageText.GetGenerationSettings(contentSize);
        float height = Mathf.Floor(textGen.GetPreferredHeight(s, generationSettings));
        return height;
    }

    public void Ok() {
        overlay.SetActive(false);
        if (OkEvent != null) {
            OkEvent.Invoke();
        }
    }

    public bool IsOverlayActive() {
        return overlay.activeSelf;
    }
}
