using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SphereRaycast : MonoBehaviour {
    [SerializeField]
    private Transform yellowSphere;

    private void Update() {
        int layerMask = 7 << 8;
        RaycastHit hit;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out hit, 100.0f, layerMask)) {
            yellowSphere.transform.position = hit.point;
            Debug.Log("You selected the " + hit.transform.name); // ensure you picked right object
        }
    }
}
