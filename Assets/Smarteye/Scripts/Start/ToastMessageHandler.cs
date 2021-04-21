using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ToastMessageHandler : MonoBehaviour
{
    [SerializeField]
    private GameObject panel;
    [SerializeField]
    private GameObject icon;
    [SerializeField]
    private Canvas canvas;
    [SerializeField]
    private Text messageText;
    [SerializeField]
    private Image imageIcon;
    [SerializeField]
    private Sprite spriteCorrect;
    [SerializeField]
    private Sprite spriteFalse;
    [SerializeField]
    private Color colorCorrect;
    [SerializeField]
    private Color colorFalse;
    [SerializeField]
    private RectTransform messageRect;
    private Image imagePanel;

    public static ToastMessageHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
        imagePanel = panel.GetComponent<Image>();
        panel.SetActive(false);
    }

    public void ActiveToastMessage(string message, bool isTrue) {
        panel.SetActive(true);
        icon.SetActive(true);

        if (isTrue) {
            imageIcon.sprite = spriteCorrect;
            imagePanel.color = colorCorrect;
        } else {
            imageIcon.sprite = spriteFalse;
            imagePanel.color = colorFalse;
        }

        messageText.text = message;
        messageRect.sizeDelta = new Vector2(GetMessageRectWidth(message) / canvas.scaleFactor, messageRect.sizeDelta.y);
    }

    public void ActiveToastMessage(Message message, bool isTrue) {
        panel.SetActive(true);
        icon.SetActive(true);

        if (isTrue) {
            imageIcon.sprite = spriteCorrect;
            imagePanel.color = colorCorrect;
        } else {
            imageIcon.sprite = spriteFalse;
            imagePanel.color = colorFalse;
        }
        
        messageText.text = message.message;
        messageRect.sizeDelta = new Vector2(GetMessageRectWidth(message.message) / canvas.scaleFactor, messageRect.sizeDelta.y);
    }

    public void ActiveToastMessage(string message) {
        panel.SetActive(true);
        icon.SetActive(false);

        messageText.text = message;
        messageRect.sizeDelta = new Vector2(GetMessageRectWidth(message) / canvas.scaleFactor, messageRect.sizeDelta.y);
    }

    public void ActiveToastMessageWithTime(string message, float time) {
        panel.SetActive(true);
        icon.SetActive(false);

        messageText.text = message;
        messageRect.sizeDelta = new Vector2(GetMessageRectWidth(message) / canvas.scaleFactor, messageRect.sizeDelta.y);
        StartCoroutine(ToastLiveTimeCo(time));
    }

    private IEnumerator ToastLiveTimeCo(float time) {
        yield return new WaitForSeconds(time);
        DeactiveToastMessage();
    }

    public void DeactiveToastMessage() {
        panel.SetActive(false);
    }

    public float GetMessageRectWidth(string s) {
        TextGenerator textGen = new TextGenerator();
        Vector2 contentSize = new Vector2(messageText.rectTransform.rect.size.x, messageText.rectTransform.rect.size.y);
        TextGenerationSettings generationSettings = messageText.GetGenerationSettings(contentSize);
        float width = Mathf.Floor(textGen.GetPreferredWidth(s, generationSettings));
        return width;
    }
}
