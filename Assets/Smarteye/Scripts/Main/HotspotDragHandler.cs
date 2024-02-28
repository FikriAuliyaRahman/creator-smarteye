using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HotspotDragHandler : MonoBehaviour
{
    public void OnHotspotDrag() {
        int layerMask = 7 << 8;
        RaycastHit hit;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out hit, 100.0f, layerMask)) {
            StaticData.currentButtonHotspotTransform.LookAt(hit.point);
        }
        //RaycastHit hit;
        //Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        //if (Physics.Raycast(ray, out hit, 100.0f)) {
        //    print(hit.transform.name);
        //}
    }
}
