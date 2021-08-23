using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DegreeGuide : MonoBehaviour
{
    [SerializeField]
    private ObjectPool degreePivotPool;
    private Transform degreePivotParent;

    private void Start() {
        degreePivotParent = this.transform;
        for (int i = 0; i < 19; i++) {
            GameObject g = degreePivotPool.GetObjectFromPool();
            g.transform.SetParent(degreePivotParent);
            g.transform.position = Vector3.zero;
            PivotDegree pivotDegree = g.GetComponent<PivotDegree>();
            pivotDegree.InitPivot(true, i * 10);
        }
        for (int i = 1; i < 18; i++) {
            GameObject g = degreePivotPool.GetObjectFromPool();
            g.transform.SetParent(degreePivotParent);
            g.transform.position = Vector3.zero;
            PivotDegree pivotDegree = g.GetComponent<PivotDegree>();
            pivotDegree.InitPivot(true, i * -10);
        }
        for (int i = 1; i < 10; i++) {
            GameObject g = degreePivotPool.GetObjectFromPool();
            g.transform.SetParent(degreePivotParent);
            g.transform.position = Vector3.zero;
            PivotDegree pivotDegree = g.GetComponent<PivotDegree>();
            pivotDegree.InitPivot(false, i * 10);
        }
        for (int i = 1; i < 10; i++) {
            GameObject g = degreePivotPool.GetObjectFromPool();
            g.transform.SetParent(degreePivotParent);
            g.transform.position = Vector3.zero;
            PivotDegree pivotDegree = g.GetComponent<PivotDegree>();
            pivotDegree.InitPivot(false, i * -10);
        }
    }
}
