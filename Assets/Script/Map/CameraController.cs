using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private float moveSpeed;

    [SerializeField] private float xOffset;

    public float screenWidth { get; private set; }

    // 相机最左位置
    private float maxLeftPosX;

    private Transform targetTransform;

    public void Init(Transform targetTransform)
    {
        this.targetTransform = targetTransform;
        Camera camera = GetComponent<Camera>();
        this.screenWidth = camera.aspect * camera.orthographicSize * 2f;
        this.maxLeftPosX = screenWidth / 2;
    }

    private void LateUpdate()
    {
        if (targetTransform != null)
        {
            Vector3 targetPos = transform.position;
            targetPos.x = Mathf.Clamp(targetTransform.position.x + xOffset, maxLeftPosX, float.MaxValue);
            transform.position = Vector3.Lerp(transform.position, targetPos, moveSpeed);
        }
    }
}
