using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 6f;
    public float runSpeed = 12f;
   
    public float crouchSpeed = 0.5f;

    public float jumpForce = 5f;
    public LayerMask groundMask;

    public float crouchHeight = 1f;
    public float normalHeight = 2f;

    public float mouseSensitivity = 2f;
    public Transform mCamera;
    public float minLookX = -90f;
    public float maxLookX = 60f;

    private Rigidbody mRig;
    private float currentLookX = 0f;
    private CapsuleCollider mCapsule;
    public float cameraHeight;

    void Start()
    {
        mRig = GetComponent<Rigidbody>();
        mCapsule = GetComponent<CapsuleCollider>();

        cameraHeight = mCamera.localPosition.y;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        bool isCrouching = Input.GetKey(KeyCode.LeftControl);
        Crouching(isCrouching);

        if(Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            Jump();
        }

        if(h != 0 || v != 0)
        {
            Move(h, v, isRunning, isCrouching);
        }

        if(mouseX != 0 || mouseY != 0)
        {
            MouseLook(mouseX, mouseY);
        }
        else
        {
            mRig.angularVelocity = Vector3.zero;
        }
    }

    private void Move(float moveX, float moveZ, bool isRun, bool isCrouch)
    {
        //Vector3 movement = new Vector3(moveX, 0f, moveZ);
        Vector3 movement = (transform.forward * moveZ) + (transform.right * moveX);
        //mRig.velocity = movement * walkSpeed;

        if (isRun && !isCrouch)
        {
            mRig.linearVelocity = movement * runSpeed + new Vector3(0f, mRig.linearVelocity.y, 0f);
        }
        else if (isCrouch)
        {
            mRig.linearVelocity = movement * crouchSpeed + new Vector3(0f, mRig.linearVelocity.y, 0f);
        }
        else
        {
            mRig.linearVelocity = movement * walkSpeed + new Vector3(0f, mRig.linearVelocity.y, 0f);
        }
    }

    private void MouseLook(float mouseX, float mouseY)
    {
        //Look Y
        transform.Rotate(0f, mouseX, 0f);

        //Look X
        currentLookX -= mouseY;
        currentLookX = Mathf.Clamp(currentLookX, minLookX, maxLookX);
        mCamera.localRotation = Quaternion.Euler(currentLookX, 0f, 0f);
    }

    private void Jump()
    {
        mRig.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    private bool IsGrounded()
    {
        bool isGrounded = Physics.Raycast(transform.position + new Vector3(0f, 0.05f, 0f), Vector3.down, 0.1f, groundMask);
        return isGrounded;
    }

    private void Crouching(bool isCrouch)
    {
        if (isCrouch)
        {
            mCapsule.height = crouchHeight;
            mCapsule.center = new Vector3(0f, crouchHeight * 0.5f, 0f);

            mCamera.localPosition = new Vector3(0f, cameraHeight - (normalHeight - crouchHeight), 0f);
        }
        else
        {
            mCapsule.height = normalHeight;
            mCapsule.center = new Vector3(0f, normalHeight * 0.5f, 0f);

            mCamera.localPosition = new Vector3(0f, cameraHeight, 0f);
        }
    }
}
