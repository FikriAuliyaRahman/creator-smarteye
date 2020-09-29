using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConfigurePopupHandler : MonoBehaviour
{
    [SerializeField]
    private GameObject configurePopup;

    public static ConfigurePopupHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
        configurePopup.SetActive(false);
    }

    public void CloseConfigure() {
        configurePopup.SetActive(false);
        BackHandler.Instance.AssignBackEvent(null);
    }

    public void OpenConfigure() {
        configurePopup.SetActive(true);
        BackHandler.Instance.AssignBackEvent(CloseConfigure);
    }
}
