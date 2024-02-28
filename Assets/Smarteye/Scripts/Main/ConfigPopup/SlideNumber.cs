using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SlideNumber : MonoBehaviour
{
    [SerializeField]
    private Text text;
    [SerializeField]
    private GameObject background;
    private event Action<int> OnClickEvent;
    private int index;

    public void InitObj(int _index, Action<int> _onClickEvent) {
        index = _index;
        OnClickEvent = _onClickEvent;
        text.text = (index + 1).ToString();
    }

    public void OnClickInvoke() {
        if(OnClickEvent != null) {
            OnClickEvent.Invoke(index);
        }
    }

    public void Select() {
        background.SetActive(true);
    }

    public void Deselect() {
        background.SetActive(false);
    }
}
