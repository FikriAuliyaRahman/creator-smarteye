using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Compass : MonoBehaviour
{
    [SerializeField]
    private Transform playerCam;
    [SerializeField]
    private RectTransform compassArrow;
    private float offset;

    public void OnEnable() {
        if (StaticData.currentSceneThumbnail == null)
            return;
        OnSelectThumbnail();
    }

    private void Update() {
        compassArrow.rotation = Quaternion.Euler(new Vector3(0, 0, -playerCam.eulerAngles.y + offset));
    }

    public void OnSelectThumbnail() {
        VrData.RoomComponent room = StaticData.currentSceneThumbnail.GetVrRoom();
        offset = room.roomRotation.y + room.compassNorth;
    }
}
