using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TextVerticalFitter : MonoBehaviour
{
    [SerializeField]
    private Text textContent;
    [SerializeField]
    private RectTransform textRect;
    [SerializeField]
    private RectTransform contentRect;
    [SerializeField]
    private float verticalOffset;
    [SerializeField]
    private float defaultRectHeigth;
    private float textRowHeigth;

    private void Awake() {
        textRowHeigth = GetTextRectHeight("");
    }

    public void SetText(string message) {
        int rowAmount = Mathf.CeilToInt(GetTextRectHeight(message) / textRowHeigth);
        textContent.text = message;
        contentRect.sizeDelta = new Vector2(contentRect.sizeDelta.x, (defaultRectHeigth * rowAmount) + verticalOffset);
    }

    private float GetTextRectHeight(string s) {
        TextGenerator textGen = new TextGenerator();
        Vector2 contentSize = new Vector2(textContent.rectTransform.rect.size.x, textContent.rectTransform.rect.size.y);
        TextGenerationSettings generationSettings = textContent.GetGenerationSettings(contentSize);
        float height = Mathf.Floor(textGen.GetPreferredHeight(s, generationSettings));
        return height;
    }
}
