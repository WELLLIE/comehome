using UnityEngine;

public class CameraAdjuster : MonoBehaviour
{
    public Camera firstcamera;
    public float targetHeight = 1f; // 目标显示高度（例如，一个方块的高度）

    void Start()
    {
        AdjustCamera();
    }

    void AdjustCamera()
    {
        if (firstcamera.orthographic)
        {
            // 计算 Orthographic Size
            firstcamera.orthographicSize = targetHeight / 2f;

            // 计算并调整相机的宽度，以保持屏幕宽度不变
            float screenAspect = (float)Screen.width / (float)Screen.height;
            float targetWidth = targetHeight * screenAspect;

            // 需要设置 Orthographic Size 对应的宽度为目标宽度
            firstcamera.orthographicSize = targetHeight / 2f;
        }
    }
}