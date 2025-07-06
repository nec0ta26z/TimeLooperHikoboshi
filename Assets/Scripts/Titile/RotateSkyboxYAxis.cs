using UnityEngine;

public class RotateSkyboxYAxis : MonoBehaviour
{
    [Tooltip("スカイボックスのY軸回転速度 (度/秒)")]
    public float rotationSpeedY = 5.0f;

    void Update()
    {
        Material currentSkybox = RenderSettings.skybox;

        if (currentSkybox != null)
        {
            // 現在のY軸回転を取得し、時間と共に更新
            float currentRotation = currentSkybox.GetFloat("_Rotation");
            currentRotation += rotationSpeedY * Time.deltaTime;

            // 0～360度の範囲に収める
            if (currentRotation >= 360.0f) currentRotation -= 360.0f;
            else if (currentRotation < 0.0f) currentRotation += 360.0f;

            // スカイボックスに新しい回転値を設定
            currentSkybox.SetFloat("_Rotation", currentRotation);
        }
    }
}