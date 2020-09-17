using UnityEngine;

public class SvrCameraHandler : MonoBehaviour {
    public Camera vrCam;
    public float vrCamParentRot;
    public InputSwipe inputSwipe;
    public InputPinch inputPinch;
    public bool isHovering;
    private Transform vrCamParent;

    public static SvrCameraHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
        vrCamParent = vrCam.transform.parent;
    }

    private void Update() {
        UpdateCam();
    }

    private void UpdateCam() {
        vrCamParent.localEulerAngles += new Vector3(0, inputSwipe.DeltaTouch.y, 0);
        vrCam.transform.localEulerAngles += new Vector3(inputSwipe.DeltaTouch.x, 0, 0);
        float camRotX = vrCam.transform.localEulerAngles.x;
        vrCam.transform.localEulerAngles = new Vector3(Mathf.Clamp(camRotX >= 180 ?
            camRotX -= 360 : camRotX, -80, 80), vrCam.transform.localEulerAngles.y, 0);
        vrCam.fieldOfView += inputPinch.DeltaPinch * 10;
        vrCam.fieldOfView = Mathf.Clamp(vrCam.fieldOfView, 40, 90);
        float vrCamParentY = vrCamParent.localEulerAngles.y;
        vrCamParentRot = vrCamParentY > 180f ? vrCamParentY - 360 : vrCamParentY;
    }

    public void ResetCam() {
        vrCamParent.localEulerAngles = Vector3.zero;
        vrCam.transform.localEulerAngles = Vector3.zero;
    }

    public void SetHovering(bool isTrue) {
        isHovering = isTrue;
    }
}