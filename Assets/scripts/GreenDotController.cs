using UnityEngine;
using UnityEngine.InputSystem;

public class GreenDotController : MonoBehaviour
{
    public float floatForce = 5f; // how strong the upward force is
    public float maxAscendSpeed = 5f; // prevents infinite upward acceleration
    private Rigidbody2D rb;

    private PlayerControls controls;
    private bool isJumping = false;

    private void Awake() {
        controls = new PlayerControls();
    }

    private void OnEnable() {
        controls.Player.Enable();
        controls.Player.Jump.started += ctx => isJumping = true;
        controls.Player.Jump.canceled += ctx => isJumping = false;
    }

    private void OnDisable() {
        controls.Player.Jump.started -= ctx => isJumping = true;
        controls.Player.Jump.canceled -= ctx => isJumping = false;
        controls.Player.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // idle pulse
        // transform.localScale = Vector2.one * (1f + Mathf.Sin(Time.time * 3f) * 0.05f);
    }

    // Update is called once per frame
    void Update()
    {
        if (isJumping && rb.linearVelocity.y < maxAscendSpeed) {
            rb.AddForce(Vector2.up * floatForce, ForceMode2D.Force);
        }
    }
}
