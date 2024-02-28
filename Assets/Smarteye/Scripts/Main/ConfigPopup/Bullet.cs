using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Bullet : MonoBehaviour
{
    [SerializeField]
    private Color selectedColor;
    [SerializeField]
    private Color defaultColor;
    [SerializeField]
    private Image image;

    public void OnSelected() {
        image.color = selectedColor;
    }

    public void OnDeselected() {
        image.color = defaultColor;
    }
}
