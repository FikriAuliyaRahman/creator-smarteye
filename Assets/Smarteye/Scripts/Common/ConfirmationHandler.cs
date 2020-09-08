using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConfirmationHandler : PanelObject {
    [SerializeField]
    private Text yesText;
    [SerializeField]
    private Text noText;

    [SerializeField]
    private Text messageText;
    [SerializeField]
    private RectTransform messageRect;
    private event Action YesEvent;
    private event Action NoEvent;
    private float DefaultRectHeigth;
    private float TextRowHeigth;

    public static ConfirmationHandler Instance { get; private set; }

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

    public void ActivePanel(string message, Action yes = null, Action no = null, bool isYes = true) {
        int rowAmount = Mathf.CeilToInt(GetMessageRectHeight(message) / TextRowHeigth);
        overlay.SetActive(true);
        if (isYes) {
            YesEvent = yes;
            NoEvent = no;
            yesText.text = "Yes";
            noText.text = "No";
        } else {
            YesEvent = no;
            NoEvent = yes;
            yesText.text = "No";
            noText.text = "Yes";
        }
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

    public void Yes() {
        if (YesEvent != null) {
            YesEvent.Invoke();
        }
        overlay.SetActive(false);
    }

    public void No() {
        overlay.SetActive(false);
        if (NoEvent != null) {
            NoEvent.Invoke();
        }
    }

    public bool IsOverlayActive() {
        return overlay.activeSelf;
    }
}
