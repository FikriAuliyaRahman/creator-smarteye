using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonWithFx : Button
{
    private Texture2D cursor;

    public override void OnPointerDown(PointerEventData eventData) {
        if (!interactable)
            return;
        AudioHandler.Instance.PlayButtonDown();
        base.OnPointerDown(eventData);
    }

    public override void OnPointerUp(PointerEventData eventData) {
        if (!interactable)
            return;
        AudioHandler.Instance.PlayButtonUp();
        base.OnPointerUp(eventData);
    }

    public override void OnPointerEnter(PointerEventData eventData) {
        if (!interactable)
            return;
        if (cursor == null)
            cursor = Resources.Load<Texture2D>("Textures/cursor_hover");
        Cursor.SetCursor(cursor, new Vector2 (2,0), CursorMode.Auto);
    }

    public override void OnPointerExit(PointerEventData eventData) {
        if (!interactable)
            return;
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    protected override void OnDisable() {
        if (!interactable)
            return;
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }
}
