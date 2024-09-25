using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardControler : MonoBehaviour
{
    public Transform targetTransform;  // 目标物体的 Transform
    public Transform objectToAlign;    // 需要对齐的物体的 Transform

    void Update()
    {
        if (targetTransform != null && objectToAlign != null)
        {
            Vector3 newPosition = objectToAlign.position;
            newPosition.y = targetTransform.position.y; // 将纵向位置设置为目标物体的纵向位置
            objectToAlign.position = newPosition;
        }
    }
}
