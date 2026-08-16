using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    private Vector3 offset;
    private Transform playerTransform;

    public float zoomSpeed = 15f;             // 鼠标滚轮缩放灵敏度
    public float rotationSpeed = 3f;          // 水平旋转灵敏度
    public float verticalRotationSpeed = 2f;  // 垂直旋转灵敏度

    public float minVerticalAngle = -30f;  // 垂直旋转限制
    public float maxVerticalAngle = 50f;

    public float currentRotationX = 10f;  // 当前的垂直旋转角度
    public float currentRotationY = 0f;  // 当前的水平旋转角度
    public float currentDistance = 5f;  // 摄像头到玩家的距离

    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        offset = transform.position - playerTransform.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = playerTransform.position + offset;

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        Camera.main.fieldOfView -= scroll * zoomSpeed;
        Camera.main.fieldOfView = Mathf.Clamp(Camera.main.fieldOfView, 37, 70);

        // 获取鼠标的水平和垂直移动量
        float deltaX = Input.GetAxis("Mouse X");
        float deltaY = Input.GetAxis("Mouse Y");

        // 水平旋转：根据鼠标X轴的移动调整摄像头水平旋转
        currentRotationY += deltaX * rotationSpeed;

        // 垂直旋转：根据鼠标Y轴的移动调整摄像头垂直旋转
        currentRotationX -= deltaY * verticalRotationSpeed;
        currentRotationX = Mathf.Clamp(currentRotationX, minVerticalAngle, maxVerticalAngle);  // 限制垂直旋转角度

        // 计算摄像头的位置：根据旋转角度和距离计算摄像头新位置
        Quaternion rotation = Quaternion.Euler(currentRotationX, currentRotationY, 0);
        transform.position = playerTransform.position + rotation * offset;

        // 计算玩家头顶的位置
        Vector3 playerHeadPosition = playerTransform.position + Vector3.up * 1.4f;

        // 更新摄像头的朝向：始终看向玩家的头顶
        transform.LookAt(playerHeadPosition);
    }
}