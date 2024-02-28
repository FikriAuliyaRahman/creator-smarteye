using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ComponentTab : MonoBehaviour
{
    [SerializeField]
    private GameObject body;
    [SerializeField]
    private Text textTitle;
    [SerializeField]
    private Image tab;
    [SerializeField]
    private Image icon;
    [SerializeField]
    private Color selectColor;
    [SerializeField]
    private Color deselectColor;
    [SerializeField]
    private Color tabColor;

    public void OnSelect() {
        body.SetActive(true);
        textTitle.color = selectColor;
        icon.color = selectColor;
        tab.color = tabColor;
    }

    public void OnDeselect() {
        body.SetActive(false);
        textTitle.color = deselectColor;
        icon.color = deselectColor;
        tab.color = Color.clear;
    }
}
