using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Controls player movement, collectible pickup, win/lose state,
/// and custom Jump, Speed Boost, and Restart mechanics.
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Movement & UI (Tutorial)")]
    public float speed = 10f;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;

    [Header("Custom Modification: Jump, Boost & Restart")]
    public float jumpForce = 6f;
    public float groundCheckDistance = 0.6f;
    public float boostMultiplier = 2f;
    public float boostDuration = 1.5f;
    public float boostCooldown = 3f;

    private Rigidbody rb;
    private int count;
    private int totalPickUps;
    private float movementX;
    private float movementY;

    private bool isGameOver;
    private bool hasPlayerInputMove;
    private float boostTimeRemaining;
    private float boostCooldownRemaining;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;

        GameObject[] pickUps = GameObject.FindGameObjectsWithTag("PickUp");
        totalPickUps = pickUps.Length > 0 ? pickUps.Length : 12;

        SetCountText();

        if (winTextObject != null)
        {
            winTextObject.SetActive(false);
        }
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
        hasPlayerInputMove = movementVector.sqrMagnitude > 0.001f;
    }

    void Update()
    {
        if (IsRestartPressed())
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        if (isGameOver)
        {
            return;
        }

        if (!hasPlayerInputMove)
        {
            ReadFallbackMovement(out movementX, out movementY);
        }

        if (boostTimeRemaining > 0f)
        {
            boostTimeRemaining -= Time.deltaTime;
        }

        if (boostCooldownRemaining > 0f)
        {
            boostCooldownRemaining -= Time.deltaTime;
        }

        if (IsJumpPressed() && IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        if (IsBoostPressed() && boostCooldownRemaining <= 0f)
        {
            boostTimeRemaining = boostDuration;
            boostCooldownRemaining = boostDuration + boostCooldown;
        }
    }

    private bool IsRestartPressed()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            return true;
        }
#if ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(KeyCode.R);
#else
        return false;
#endif
    }

    private bool IsJumpPressed()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            return true;
        }
#if ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(KeyCode.Space);
#else
        return false;
#endif
    }

    private bool IsBoostPressed()
    {
        if (Keyboard.current != null && Keyboard.current.leftShiftKey.wasPressedThisFrame)
        {
            return true;
        }
#if ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(KeyCode.LeftShift);
#else
        return false;
#endif
    }

    private void ReadFallbackMovement(out float x, out float y)
    {
        x = 0f;
        y = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) y += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) y -= 1f;
            return;
        }

#if ENABLE_LEGACY_INPUT_MANAGER
        x = Input.GetAxisRaw("Horizontal");
        y = Input.GetAxisRaw("Vertical");
#endif
    }

    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance);
    }

    void SetCountText()
    {
        if (countText != null)
        {
            countText.text = "Count: " + count.ToString();
        }

        if (count >= totalPickUps && !isGameOver)
        {
            isGameOver = true;

            if (winTextObject != null)
            {
                winTextObject.SetActive(true);
                TextMeshProUGUI winText = winTextObject.GetComponent<TextMeshProUGUI>();
                if (winText != null)
                {
                    winText.text = "You Win!\nPress R to Restart";
                }
            }

            GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
            if (enemy != null)
            {
                Destroy(enemy);
            }
        }
    }

    void FixedUpdate()
    {
        if (isGameOver)
        {
            return;
        }

        float currentSpeed = boostTimeRemaining > 0f ? speed * boostMultiplier : speed;
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * currentSpeed);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count++;
            SetCountText();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && !isGameOver)
        {
            isGameOver = true;

            if (winTextObject != null)
            {
                winTextObject.SetActive(true);
                TextMeshProUGUI winText = winTextObject.GetComponent<TextMeshProUGUI>();
                if (winText != null)
                {
                    winText.text = "You Lose!\nPress R to Restart";
                }
            }

            // Disable visuals and physics instead of destroying so R-to-Restart keeps working.
            MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
            if (meshRenderer != null)
            {
                meshRenderer.enabled = false;
            }

            Collider playerCollider = GetComponent<Collider>();
            if (playerCollider != null)
            {
                playerCollider.enabled = false;
            }

            rb.isKinematic = true;
        }
    }
}
