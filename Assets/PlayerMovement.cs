using UnityEngine;
using System.Collections;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;

    [SerializeField] private SawSkill sawSkill;

    public float moveSpeed = 5f;
    public static float DefaultSpeed = 5f;
    public static Vector3 DefaultScale = new Vector3(1f, 0.5f, 1f);

    public float horizontal;
    public float vertical;
    private Vector2 moveInput;

    private CorePointer corePointer;
    private UIManager uiManager;
    private PlayerHealth playerHealth;

    void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        corePointer = GetComponentInChildren<CorePointer>();
        playerHealth = FindFirstObjectByType<PlayerHealth>();

        DefaultScale = transform.localScale;

        sawSkill.gameObject.SetActive(false);

        // Optional: auto-find if not assigned
        if (uiManager == null)
        {
            uiManager = FindFirstObjectByType<UIManager>();
        }
    }

    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
        vertical = Input.GetAxisRaw("Vertical");

        moveInput = new Vector2(horizontal, vertical).normalized;

        // press esc key to reset player movement speed and scale

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            uiManager.ShowPauseUI();
        }

        if (playerHealth.ultPoints >= 100 && Input.GetKeyDown(KeyCode.E))
        {
            Debug.LogWarning("PRESSED E");
            StartCoroutine(ActivateSawSkill());
            playerHealth.ultPoints = 0;
            playerHealth.UpdateUlt();
        }

        Flip(horizontal);

        EntityAnim anim = GetComponentInChildren<EntityAnim>();

        if (vertical > 0) // W key - up
        {
            corePointer.gameObject.SetActive(false);
            anim.SetWalkAnimation(false); 
            anim.SetWalkUpAnimation(true);
        }
        else if (vertical < 0 || horizontal != 0) // A S D key - down
        {
            corePointer.gameObject.SetActive(false);
            anim.SetWalkAnimation(true);
            anim.SetWalkUpAnimation(false); // If you have a down animation, you might use SetWalkDownAnimation instead
        }
        else
        {
            corePointer.gameObject.SetActive(true);
            anim.SetWalkAnimation(false);
            anim.SetWalkUpAnimation(false);
        }
    }

    IEnumerator ActivateSawSkill()
    {
        PlayerHealth playerHealth = FindAnyObjectByType<PlayerHealth>();

        sawSkill.transform.position = playerHealth.transform.position ;
        sawSkill.isEnabled = true;
        sawSkill.gameObject.SetActive(true);

        yield return new WaitForSeconds(10f); // Wait 10 seconds

        sawSkill.gameObject.SetActive(false);
        sawSkill.isEnabled = true;
    }

    public void Flip(float direction)
    {
        if (corePointer == null) return;
        // Flip the parent object
        if (direction < 0)
        {
            transform.localScale = new Vector3(-DefaultScale.x, DefaultScale.y, DefaultScale.z);
            corePointer.transform.localScale = new Vector3(-1, -1, 1);
        }
        else if (direction > 0)
        {
            transform.localScale = new Vector3(DefaultScale.x, DefaultScale.y, DefaultScale.z);
            corePointer.transform.localScale = Vector3.one;
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }
    

}
