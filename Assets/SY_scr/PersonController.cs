using UnityEngine;
using System.Collections;
using System.Collections.Generic;
// 이 스크립트는 PC에서 테스트할 때만 켜고, VR 빌드 시에는 끄세요.
[RequireComponent(typeof(CharacterController))]
public class DebugPCMover : MonoBehaviour
{
    [Header("PC Control Settings")]
    public float moveSpeed = 5.0f;
    public float mouseSensitivity = 2.0f;
    public Transform cameraTransform; // 메인 카메라를 넣으세요

    private CharacterController characterController;
    private float xRotation = 0f;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        
        // 마우스 커서 숨기고 고정하기 (ESC 누르면 풀림)
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // 1. 마우스 회전 (시점 조절)
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // 위아래 각도 제한

        // 카메라는 위아래로 끄덕끄덕
        if(cameraTransform != null)
            cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        
        // 몸통(플레이어)은 좌우로 도리도리
        transform.Rotate(Vector3.up * mouseX);

        // 2. 키보드 이동 (WASD)
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        characterController.Move(move * moveSpeed * Time.deltaTime);
    }
}