using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneComponentHandler : MonoBehaviour
{
    [SerializeField]
    private GameObject content;
    [SerializeField]
    private GameObject noScenario;
    public static SceneComponentHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    public void ClearSceneComponent() {
        content.SetActive(false);
        noScenario.SetActive(false);
    }

    public void InitSceneComponent() {
        noScenario.SetActive(true);
    }
}
