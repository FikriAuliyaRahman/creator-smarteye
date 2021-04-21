using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "vr_data", menuName = "VR data")]
public class VrData : ScriptableObject {
    public string unitName;
    public string bgm;
    public string mapTexture;
    public List<RoomComponent> roomList = new List<RoomComponent>();

    [Serializable]
    public class RoomComponent {
        public string roomTexture;
        public string roomName;
        public string roomDescription;
        public List<RoomAudio> roomAudio = new List<RoomAudio>();
        public Vector3 roomRotation;
        public Vector2 roomMapPosition;
        public List<RoomButton> roomButton = new List<RoomButton>();
        public List<RoomInfo> roomInfo = new List<RoomInfo>();

        public RoomComponent(RoomComponent room) {
            roomTexture = room.roomTexture;
            roomName = room.roomName;
            roomDescription = room.roomDescription;
            roomAudio = room.roomAudio;
            roomRotation = room.roomRotation;
            roomMapPosition = room.roomMapPosition;
            for (int i = 0; i < room.roomButton.Count; i++) {
                roomButton.Add(room.roomButton[i]);
            }
            for (int i = 0; i < room.roomInfo.Count; i++) {
                roomInfo.Add(room.roomInfo[i]);
            }
        }

        public RoomComponent() {

        }
    }

    [Serializable]
    public class RoomButton {
        public int roomTargetIndex;
        public Vector3 buttonRotation;
    }

    [Serializable]
    public class RoomInfo {
        public string title;
        public string audio;
        [TextArea]
        public string info;
        public Vector3 buttonRotation;
    }
    [Serializable]
    public class RoomAudio {
        public string url;
        public float volume;
        public bool isLoop;
    }

    public void SetNew(string _unitName) {
        unitName = _unitName;
        bgm = "";
        mapTexture = "";
        roomList = new List<RoomComponent>();
    }
}







