
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;

    private int count;

    private float movementX;
    private float movementY;

    [Header("Movement")]
    public float speed = 10f;

    [Header("Jump")]
    public float jumpForce = 7f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private bool isGrounded;

    [Header("Potion Effects")]
    private PlayerPotionEffects potionEffects;

    [Header("UI")]
    public TextMeshProUGUI countText;
    public GameObject winTextObject;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        potionEffects = GetComponent<PlayerPotionEffects>();

        count = 0;

        SetCountText();

        if (winTextObject != null)
        {
            winTextObject.SetActive(false);
        }
    }

    // Movement input from the Input System.
    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector =
            movementValue.Get<Vector2>();

        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    // Jump input from the Input System.
    void OnJump(InputValue jumpValue)
    {
        if (!jumpValue.isPressed)
            return;

        if (!isGrounded)
            return;

        float multiplier = 1f;

        if (potionEffects != null)
        {
            multiplier = potionEffects.jumpMultiplier;
        }

        Vector3 jumpVelocity =
            Vector3.up * jumpForce * multiplier;

        rb.AddForce(jumpVelocity, ForceMode.Impulse);

        isGrounded = false;
    }

    private void FixedUpdate()
    {
        Vector3 movement =
            new Vector3(movementX, 0f, movementY);

        rb.AddForce(movement * speed);

        // Check whether the player is touching the ground.
        if (groundCheck != null)
        {
            isGrounded = Physics.CheckSphere(
                groundCheck.position,
                groundCheckRadius,
                groundLayer,
                QueryTriggerInteraction.Ignore);
        }
    }

    // Collect ingredients.
    private void OnTriggerEnter(Collider other)
    {
        // Collect the old PickUp objects for redundency
        if (other.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);

            count++;

            SetCountText();
        }

        // Enemy-tagged trigger hazards.
        if (other.CompareTag("Enemy"))
        {
            HandleEnemyHit();
        }
    }

    void SetCountText()
    {
        if (countText != null)
        {
            countText.text =
                "Count: " + count.ToString() + "/12";
        }

        if (count >= 12)
        {
            if (winTextObject != null)
            {
                TextMeshProUGUI winText =
                    winTextObject.GetComponent<TextMeshProUGUI>();

                if (winText != null)
                {
                    winText.text = "You Win!";
                }

                winTextObject.SetActive(true);
            }

            GameObject enemy =
                GameObject.FindGameObjectWithTag("Enemy");

            if (enemy != null)
            {
                Destroy(enemy);
            }
        }
    }

    private void HandleEnemyHit()
    {
        PlayerPotionEffects effects =
            GetComponent<PlayerPotionEffects>();

        if (effects != null && effects.HasFireResistance())
        {
            Debug.Log("Fire resistance prevented death!");
            return;
        }

        if (winTextObject != null)
        {
            TextMeshProUGUI winText =
                winTextObject.GetComponent<TextMeshProUGUI>();

            if (winText != null)
            {
                winText.text = "You Lose!";
            }

            winTextObject.SetActive(true);
        }

        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy")) // compatabiltiy for new potion effects
        {
            HandleEnemyHit();
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;

            Gizmos.DrawWireSphere(
                groundCheck.position,
                groundCheckRadius);
        }
    }
}
