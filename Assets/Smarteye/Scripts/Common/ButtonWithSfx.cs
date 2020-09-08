using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonWithSfx : Button
{
    public override void OnPointerDown(PointerEventData eventData) {
        AudioHandler.Instance.PlayButtonDown();
    }

    public override void OnPointerUp(PointerEventData eventData) {
        AudioHandler.Instance.PlayButtonUp();
    }
}
