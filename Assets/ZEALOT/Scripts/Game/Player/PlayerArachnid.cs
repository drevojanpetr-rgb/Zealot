using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerArachnid : MonoBehaviour
{
    private PlayerStats playerStats;
    private PlayerMovement playerMovement;
    private PlayerDoubleJump playerDoubleJump;
    private PlayerData playerData => PlayerData.Instance;
    private Rigidbody2D rb;
    private Animator animator;

    [Header("Nastavení lezení a odrazu")]
    [SerializeField] private float wallJumpForceX = 10f;        // jak daleko poleti
    [SerializeField] private float wallJumpForceY = 12f;        // jak vysoko poleti
    [SerializeField] private float wallJumpBlendTime = 0.25f;   // jak dlouho se plynule míchá pohyb do vzduchu
    [SerializeField] private float reStickCooldown = 0.2f;      // po jak dlouhy dobe se muze znovu prilepit

    [Header("Sjíždění ze zdi")]
    [SerializeField] private float holdBeforeSlipTime = 0.35f;  // chvilka kdy neklouže vůbec
    [SerializeField] private float minSlideSpeed = 0.5f;        // pomalý začátek skluzu
    [SerializeField] private float maxSlideSpeed = 4.5f;        // rychlý skluz ke konci výdrže

    private bool isSticking = false;
    private float defaultGravity;
    private Vector2 wallNormal;
    private float lastWallJumpTime = -10f;

    private float totalStickDuration = 3f;
    private float timeSticking = 0f;

    void Start()
    {
        playerStats = GetComponent<PlayerStats>();
        playerMovement = GetComponent<PlayerMovement>();
        playerDoubleJump = GetComponent<PlayerDoubleJump>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        defaultGravity = rb.gravityScale;
    }

    void Update()
    {
        if (Keyboard.current == null) return;
        if (playerData == null || !playerData.requiredSkills[2]) return;

        if (isSticking)
        {
            if (playerStats.currentState != PlayerStats.States.isSticking)
            {
                DetachFromWall();
                return;
            }

            // Počítání času na zdi proti ArachnidDuration
            timeSticking += Time.deltaTime;
            if (timeSticking >= totalStickDuration)
            {
                lastWallJumpTime = Time.time;
                DetachFromWall();
                return;
            }

            // Odraz mezerníkem
            if (playerData != null ? Input.GetKeyDown(playerData.keybinds.jumpKey) : Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                WallJump();
            }
            // Když zmáčkne dolů, spadne
            else if ((playerData != null ? Input.GetKeyDown(playerData.keybinds.downKey) : Keyboard.current.sKey.wasPressedThisFrame) || Keyboard.current.downArrowKey.wasPressedThisFrame)
            {
                lastWallJumpTime = Time.time;
                DetachFromWall();
            }
        }
    }

    void FixedUpdate()
    {
        if (isSticking && rb != null)
        {
            // 1. Krátká chvíle na začátku, kdy drží úplně bez skluzu
            if (timeSticking < holdBeforeSlipTime)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }

            // 2. Postupné zrychlování skluzu (0 na začátku -> 1 na konci výdrže)
            float slipDuration = Mathf.Max(0.1f, totalStickDuration - holdBeforeSlipTime);
            float progress = Mathf.Clamp01((timeSticking - holdBeforeSlipTime) / slipDuration);

            // progress * progress udělá pomalý rozjezd a rychlejší konec
            float currentBaseSlide = Mathf.Lerp(minSlideSpeed, maxSlideSpeed, progress * progress);

            float strength = (playerData != null && playerData.arachnidData != null) ? Mathf.Max(0.1f, playerData.arachnidData.ArachnidStrength) : 1f;
            float weightFactor = playerData != null ? Mathf.Max(0.1f, playerData.weight / 100f) : 1f;

            float finalSlideSpeed = (currentBaseSlide * weightFactor) / strength;
            rb.linearVelocity = new Vector2(0f, -finalSlideSpeed);
        }
    }

    private void WallJump()
    {
        lastWallJumpTime = Time.time;
        DetachFromWall();
        AudioManager.Instance?.SFXmusic("WallJump");

        // Zapne plynulé míchání pohybu v PlayerMovement místo tvrdého zamknutí
        if (playerMovement != null)
        {
            playerMovement.TriggerWallJumpLock(wallJumpBlendTime);
        }

        float weightFactor = playerData != null ? Mathf.Max(0.1f, playerData.weight / 100f) : 1f;
        float speedBoost = playerData != null ? playerData.speedBoost : 1f;
        float jumpBoost = playerData != null ? playerData.jumpPowerBoost : 1f;

        Vector2 jumpVelocity = new Vector2(
            (wallNormal.x * wallJumpForceX * speedBoost) / weightFactor,
            (wallJumpForceY * jumpBoost) / weightFactor
        );

        rb.linearVelocity = jumpVelocity;

        // Otočení postavy
        if (wallNormal.x > 0)
        {
            transform.localScale = new Vector3(2, 2, 1);
            playerStats.lastMove = PlayerStats.Movement.right;
            playerStats.lastFlatMove = PlayerStats.Movement.right;
        }
        else if (wallNormal.x < 0)
        {
            transform.localScale = new Vector3(-2, 2, 1);
            playerStats.lastMove = PlayerStats.Movement.left;
            playerStats.lastFlatMove = PlayerStats.Movement.left;
        }

        if (animator != null) animator.SetTrigger("Jump");
    }

    private void DetachFromWall()
    {
        isSticking = false;
        rb.gravityScale = defaultGravity;

        if (animator != null) animator.SetBool("isSticking", false);

        if (playerStats.currentState == PlayerStats.States.isSticking)
        {
            playerStats.currentState = PlayerStats.States.isFree;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (playerData == null || !playerData.requiredSkills[2]) return;
        if (playerStats.currentState != PlayerStats.States.isFree) return;

        if (collision.gameObject.CompareTag("wall"))
        {
            Vector2 normal = collision.contacts[0].normal;

            if (Mathf.Abs(normal.x) > 0.5f)
            {
                // Cooldown platí JEN pro stejnou stranu zdi, od které ses právě odrazil
                bool isSameWallSide = Mathf.Sign(normal.x) == Mathf.Sign(wallNormal.x);
                if (isSameWallSide && Time.time < lastWallJumpTime + reStickCooldown) return;

                isSticking = true;
                AudioManager.Instance?.SFXmusic("WallStick");
                if (animator != null) animator.SetBool("isSticking", true);
                wallNormal = normal;
                timeSticking = 0f;
                totalStickDuration = playerData.arachnidData != null ? playerData.arachnidData.ArachnidDuration : 3f;
                playerStats.currentState = PlayerStats.States.isSticking;

                rb.linearVelocity = Vector2.zero;
                rb.gravityScale = 0f;

                if (playerDoubleJump != null)
                {
                    playerDoubleJump.ResetDoubleJump();
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("wall") && isSticking)
        {
            DetachFromWall();
        }
    }
}