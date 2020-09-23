using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HotspotObj : MonoBehaviour
{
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
    private RectTransform hotSpotObjRect;

    public void InitObj() {
        OnShrink();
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
        hotSpotObjRect.sizeDelta = new Vector2(xRect, yExpand);
        HotspotComponentHandler.Instance.RefreshContentRect();
    }

    private void OnShrink() {
        imageToggle.sprite = spriteUp;
        hotSpotObjRect.sizeDelta = new Vector2(xRect, yShrink);
        HotspotComponentHandler.Instance.RefreshContentRect();
    }
}
