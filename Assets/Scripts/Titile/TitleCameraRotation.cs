using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeforeCameraRotation : MonoBehaviour //タイトル画面でカメラを回すスクリプトです。
{
    public float rotationSpeed = 3f; // 回転速度（調整可能）

    void Update()
    {
        // メインカメラを斜め方向に回転させる
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        transform.Rotate(Vector3.right, rotationSpeed * Time.deltaTime);
    }
}