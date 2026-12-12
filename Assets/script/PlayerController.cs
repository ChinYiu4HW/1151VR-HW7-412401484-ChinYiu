using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("移動速度與小島範圍")]
    public float moveSpeed = 6.0f;
    public float turnSpeed = 12.0f;
    public Vector3 islandCenter = Vector3.zero;
    public float islandRadius = 15.0f;

    [Header("動畫設定")]
    public Animator animator;
    public string speedParamName = "Speed";
    public string catchJumpTriggerName = "CatchJump";

    void Start()
    {
        Application.targetFrameRate = 60;
        Time.timeScale = 1f;

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    void Update()
    {
        float h = 0f;
        float v = 0f;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) h -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) h += 1f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) v += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) v -= 1f;

        Vector3 moveDir = new Vector3(h, 0f, v);
        if (moveDir.sqrMagnitude > 1f)
        {
            moveDir.Normalize();
        }

        float currentSpeed = moveDir.magnitude;

        if (animator != null && !string.IsNullOrEmpty(speedParamName))
        {
            animator.SetFloat(speedParamName, currentSpeed);
        }

        if (currentSpeed > 0.001f)
        {
            Vector3 nextPos = transform.position + moveDir * (moveSpeed * Time.deltaTime);

            Vector3 flatOffset = nextPos - islandCenter;
            flatOffset.y = 0f;
            if (flatOffset.magnitude > islandRadius)
            {
                Vector3 clamped = flatOffset.normalized * islandRadius;
                nextPos.x = islandCenter.x + clamped.x;
                nextPos.z = islandCenter.z + clamped.z;
            }

            transform.position = nextPos;

            Quaternion targetRotation = Quaternion.LookRotation(moveDir, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }
    }

    public void PlayCatchJumpAnimation()
    {
        if (animator != null && !string.IsNullOrEmpty(catchJumpTriggerName))
        {
            animator.SetTrigger(catchJumpTriggerName);
        }
    }
}