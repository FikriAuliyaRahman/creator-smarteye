using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoordinatTesting : MonoBehaviour
{
    public Transform redSphere;
    public Transform cylinder;
    public Transform sphere;
    public Transform buttonPivot;
    public float coorMid;
    public float coorRange;
    private float constCylinderHeight;
    private float constRad;

    private void Start() {
        //cylinder.transform.localScale = Vector3.one * (sphere.localScale.x * Mathf.PI)/2;
        constCylinderHeight = cylinder.transform.localScale.x;
        Quaternion rotation = Quaternion.Euler(new Vector3(90, 0, 0));
        constRad = rotation.x;
        redSphere.transform.position = 
            new Vector3(redSphere.transform.position.x, 
            redSphere.transform.position.y,
            constCylinderHeight);
    }

    private void Update() {
        float x = buttonPivot.transform.eulerAngles.x;
        x = x >= 180 ? x - 360 : x;
        Quaternion rotation = Quaternion.Euler(new Vector3(x,0,0));
        float constX = rotation.x / constRad;
        float xRadian = (Mathf.PI / 180) * x;
        //float latitude = (x / 90) * Mathf.PI;
        float test = Mathf.Log((1 + Mathf.Sin(x)) / (1 - Mathf.Sin(x))) / (4 * Mathf.PI);
        //print("result = " + test + ", x = " + x + ", xRadian = " + xRadian);
        print(constX);
        redSphere.transform.position = 
            new Vector3(redSphere.transform.position.x, 
            constX * - constCylinderHeight, 
            redSphere.transform.position.z);
    }
}
