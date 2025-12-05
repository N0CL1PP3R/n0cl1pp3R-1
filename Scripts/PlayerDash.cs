using UnityEngine;

public class PlayerDash : MonoBehaviour
{
    public float dashSpeed = 20f;
    public float dashDuration = 0.15f;
    public float doubleTapTime = 0.3f;
    public float dashCooldown = 1f;

    private Rigidbody2D rb;
    private float lastTapTimeLeft = -1f;
    private float lastTapTimeRight = -1f;

    public bool IsDashing { get; private set; }
    private bool canDash = true;
    private float dashEndTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        HandleDashInput();
        HandleDashState();
    }

    private void HandleDashInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (Time.time - lastTapTimeLeft <= doubleTapTime && canDash)
                StartDash(-1f);
            lastTapTimeLeft = Time.time;
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (Time.time - lastTapTimeRight <= doubleTapTime && canDash)
                StartDash(1f);
            lastTapTimeRight = Time.time;
        }
    }

    private void StartDash(float dirX)
    {
        IsDashing = true;
        canDash = false;
        dashEndTime = Time.time + dashDuration;

        rb.linearVelocity = new Vector2(dirX * dashSpeed, rb.linearVelocity.y);

        Invoke(nameof(ResetDashCooldown), dashCooldown);
    }

    private void HandleDashState()
    {
        if (IsDashing && Time.time >= dashEndTime)
        {
            IsDashing = false;
        }
    }

    private void ResetDashCooldown()
    {
        canDash = true;
    }
}
