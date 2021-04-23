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
        public string icon;
        public float size;
        public bool hovered;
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
    public class VideoPopups {
        public string icon;
        public float size;
        public Vector3 iconRotation;
        public VideoContent content;
    }

    [Serializable]
    public class ImageSlidePopup {
        public string icon;
        public float size;
        public bool hovered;
        public string iconHover;
        public Vector3 iconRotation;
        public ImageContent content;
    }

    [Serializable]
    public class SliderPopups {
        public Vector3 iconRotation;
        public string icon;
        public float size;
        public SliderContent content;
    }

    [Serializable]
    public class RoomAudio {
        public string url;
        public float volume;
        public bool isLoop;
    }

    [Serializable]
    public class VideoContent {
        public string description;
        public string videoUrl;
        public string videoId;
    }

    [Serializable]
    public class ImageContent {
        public string title;
        public List<ImageSlide> slides = new List<ImageSlide>();
    }

    [Serializable]
    public class ImageSlide {
        public string imgUrl;
        public string caption;
    }

    [Serializable]
    public class SliderContent {
        public string title;
        public List<SliderGallery> gallery = new List<SliderGallery>();
        public List<string> clients = new List<string>();
    }

    [Serializable]
    public class SliderGallery {
        public string imgUrl;
        public string description;
    }

    public void SetNew(string _unitName) {
        unitName = _unitName;
        bgm = "";
        mapTexture = "";
        roomList = new List<RoomComponent>();
    }
}







