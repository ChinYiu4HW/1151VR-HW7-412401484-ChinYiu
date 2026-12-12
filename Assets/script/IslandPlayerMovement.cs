using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class IslandPlayerMovement : MonoBehaviour
{
    [Header("移動設定")]
    public float moveSpeed = 6f;
    public float rotationSpeed = 12f;

    [Header("重力與地形貼合")]
    public float gravity = -20f;
    public float groundedStickVelocity = -2f;

    [Header("相機跟隨（選填）")]
    [Tooltip("若指定主相機，WASD 會依相機視角方向移動；留空則依世界座標")]
    public Transform cameraTransform;

    private CharacterController controller;
    private Vector3 verticalVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    private void Update()
    {
        HandleMovement();
        HandleGravity();
    }

    private void HandleMovement()
    {
        //WASD
        float horizontal = Input.GetAxisRaw("Horizontal"); 
        float vertical = Input.GetAxisRaw("Vertical");     

        Vector3 inputDir = new Vector3(horizontal, 0f, vertical).normalized;

        if (inputDir.sqrMagnitude > 0.001f)
        {
            Vector3 moveDirection;

            if (cameraTransform != null)
            {
                
                Vector3 camForward = cameraTransform.forward;
                Vector3 camRight = cameraTransform.right;
                camForward.y = 0f;
                camRight.y = 0f;
                camForward.Normalize();
                camRight.Normalize();

                moveDirection = (camForward * inputDir.z + camRight * inputDir.x).normalized;
            }
            else
            {
                moveDirection = inputDir;
            }

            
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );

            // 水平移動
            controller.Move(moveDirection * moveSpeed * Time.deltaTime);
        }
    }

    private void HandleGravity()
    {
        if (controller.isGrounded && verticalVelocity.y < 0f)
        {
            
            verticalVelocity.y = groundedStickVelocity;
        }
        else
        {
            verticalVelocity.y += gravity * Time.deltaTime;
        }

        controller.Move(verticalVelocity * Time.deltaTime);
    }
}