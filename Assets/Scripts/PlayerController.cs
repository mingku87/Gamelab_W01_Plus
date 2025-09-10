using Unity.Mathematics;
using UnityEngine;

public class PlayerController : SingletonObject<PlayerController>
{
    [SerializeField] private GameObject ghost;
    private Transform cameraTransform => CameraMove.Instance.transform;
    private Rigidbody rb => GetComponent<Rigidbody>();
    private bool isGrounded = false;
    public int jumpCount = GameConstant.maxJumpCount;
    private int jumpLimitCount = GameConstant.playerJumpLimitCount;
    [SerializeField] private Vector3 savePoint;
    private bool isDead;

    protected override void Awake()
    {
        base.Awake();

        GameManager.Instance.OnStageStart += Initialize;
        GameManager.Instance.OnStageRestart += Restart;
    }

    void Update()
    {
        if (isDead) return;
        if (GameManager.canMove == false)
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
            return;
        }

        LookForward();
        Move();
        Jump();
        ApplyGravity();

        Vector3 pos = transform.position;
        ghost.transform.position = new Vector3(-pos.x + 15f, pos.y, pos.z);

        if (Input.GetKeyDown(KeyCode.K))
        {
            GameManager.Instance.ClearStage();
            GameManager.Instance.StartStage();
        }
        if (Input.GetKeyDown(KeyCode.L)) GameManager.Instance.ChangeDifficulty();
        if (Input.GetKeyDown(KeyCode.J)) Die();
    }

    private void LookForward()
    {
        Vector3 dir = Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up);
        if (dir.sqrMagnitude < 0.01f) return;
        quaternion target = Quaternion.LookRotation(dir, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, target, 50 * Time.deltaTime);
    }

    private void Move()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 moveDir = (forward * moveZ + right * moveX).normalized;
        Vector3 velocity = moveDir * GameConstant.playerSpeed;

        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);

        if (GameManager.isClear) return;

        if (transform.position.y < -10) Die();
    }

    private void Jump()
    {
        if (jumpCount == 0) return;
        if (jumpLimitCount == 0) return;
        if (Input.GetKeyDown(KeyCode.Space) == false) return;

        rb.linearVelocity = new Vector3(rb.linearVelocity.x, GameConstant.playerJumpForce, rb.linearVelocity.z);
        jumpCount--;
        isGrounded = false;

        if (GameManager.isClear) return;
    }

    void ApplyGravity()
    {
        if (isGrounded == true) return;

        float multiplier = rb.linearVelocity.y > 0 ?
            GameConstant.playerGravityMultiplier : GameConstant.playerFallMultiplier;
        rb.linearVelocity += Vector3.up * Physics.gravity.y * multiplier * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(GameConstant.groundTag))
        {
            isGrounded = true;
            jumpCount = GameConstant.maxJumpCount;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(GameConstant.groundTag))
        {
            isGrounded = false;
        }
    }

    public void Restart()
    {
        Initialize();
        transform.position = savePoint;
    }

    public void Initialize()
    {
        rb.linearVelocity = Vector3.zero;

        jumpLimitCount = GameConstant.playerJumpLimitCount;
        isDead = false;
    }

    public void Die()
    {
        if (isDead) return;

        rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
        isDead = true;
        GameManager.Instance.RestartStage();
    }
}