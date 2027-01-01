using UnityEngine;

/// <summary>
/// 固定俯视角跟随相机：平滑跟随玩家在场地内移动，保持既定观察角度。
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("跟随目标")]
    [SerializeField] private Transform target;

    [Header("相机偏移")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 30f, -15f);

    [Header("跟随平滑度")]
    [SerializeField] private float smoothTime = 0.12f;

    private Vector3 followVelocity;

    public void Configure(Transform followTarget, Vector3 cameraOffset, float smoothing)
    {
        target = followTarget;
        offset = cameraOffset;
        smoothTime = Mathf.Max(0.01f, smoothing);

        if (target != null)
            transform.position = target.position + offset;
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref followVelocity,
            smoothTime);
    }
}
