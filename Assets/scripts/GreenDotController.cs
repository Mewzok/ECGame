using UnityEngine;
using UnityEngine.InputSystem;

public class GreenDotController : MonoBehaviour
{
    public float spikeHeight = 2f;
    public float spikeSpeed = 10f;
    public float returnSpeed = 10f;

    private Vector3 centerPosition;
    private Vector3 targetPosition;

    private bool spikeUpTriggered;
    private bool spikeDownTriggered;

    private PlayerControls controls;

    private void Awake() {
        controls = new PlayerControls();
    }

    private void OnEnable() {
        controls.Player.SpikeUp.performed += OnSpikeUp;
        controls.Player.SpikeDown.performed += OnSpikeDown;
        controls.Enable();
    }

    private void OnDisable() {
        controls.Player.SpikeUp.performed -= OnSpikeUp;
        controls.Player.SpikeDown.performed -= OnSpikeDown;
        controls.Disable();
    }

    private void OnSpikeUp(InputAction.CallbackContext context) {
        if(context.performed) {
            spikeUpTriggered = true;
        }
    }

    private void OnSpikeDown(InputAction.CallbackContext context) {
        if(context.performed) {
            spikeDownTriggered = true;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        centerPosition = transform.position;
        targetPosition = centerPosition;

        // idle pulse
        // transform.localScale = Vector2.one * (1f + Mathf.Sin(Time.time * 3f) * 0.05f);
    }

    // Update is called once per frame
    void Update()
    {
        /*if (isJumping && rb.linearVelocity.y < maxAscendSpeed) {
            rb.AddForce(Vector2.up * floatForce, ForceMode2D.Force);
        } */

        if(spikeUpTriggered) {
            targetPosition = centerPosition + Vector3.up * spikeHeight;
            spikeUpTriggered = false;
        }

        if(spikeDownTriggered) {
            targetPosition = centerPosition + Vector3.down * spikeHeight;
            spikeDownTriggered = false;
        }

        float moveSpeed = (targetPosition == centerPosition) ? returnSpeed : spikeSpeed;
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        // spike reached, return to center
        if(Vector3.Distance(transform.position, targetPosition) < 0.01f && targetPosition != centerPosition) {
            targetPosition = centerPosition;
        }
    }
}
