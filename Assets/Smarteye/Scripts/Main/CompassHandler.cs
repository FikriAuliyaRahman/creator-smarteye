using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CompassHandler : MonoBehaviour
{
    [SerializeField]
    private InputField inputFieldNorth;
    private SceneThumbnail currentSceneThumbnail;
    private VrData.RoomComponent selectedRoom;

    public static CompassHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    public void OnSelectThumbnail() {
        currentSceneThumbnail = StaticData.currentSceneThumbnail;
        selectedRoom = currentSceneThumbnail.GetVrRoom();
        inputFieldNorth.text = selectedRoom.compassNorth.ToString();
    }

    public void OnEditNorthValue() {
        currentSceneThumbnail = StaticData.currentSceneThumbnail;
        selectedRoom = currentSceneThumbnail.GetVrRoom();
        selectedRoom.compassNorth = float.Parse(inputFieldNorth.text);
    }
}
