using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    protected Vector3 currentMovement;
    Vector2 currentMovementInput;
    Rigidbody characterController;
    protected Animator playerAnimator;
    AudioSource gunshotAudio;

    [SerializeField] float acceleration = 10f;
    [SerializeField] float maxSpeed = 5f;
    [SerializeField] float deceleration = 3f;

    public bool IsMoving => playerAnimator.GetBool("running") || playerAnimator.GetBool("stopping");

    // FIXED: Merged duplicate OnEnable methods into one "protected virtual" method
    protected virtual void OnEnable()
    {
        EventManager.Instance.Subscribe("PlayerKilled", HandleDeath);
    }

    void OnDisable()
    {
        EventManager.Instance.Unsubscribe("PlayerKilled", HandleDeath);
    }

    public bool HasWon { get; set; } = false;

    private void HandleDeath(object data)
    {
        if (HasWon) return; // Ignore death if won
        KillPlayer();
    }

    public void KillPlayer()
    {
        if (PlayerIsDead() || HasWon) return;

        if (gunshotAudio != null) gunshotAudio.Play();

        playerAnimator.SetBool("die", true);
        currentMovement = Vector3.zero;
        characterController.linearVelocity = Vector3.zero;
        GetComponent<Collider>().enabled = false;
    }

    public bool PlayerIsDead()
    {
        return playerAnimator.GetBool("die");
    }

    void Awake()
    {
        characterController = GetComponent<Rigidbody>();
        playerAnimator = GetComponent<Animator>();

        Transform gunshotTransform = transform.Find("Gunshot");
        if (gunshotTransform != null)
        {
            gunshotAudio = gunshotTransform.GetComponent<AudioSource>();
            gunshotAudio.playOnAwake = false;
            gunshotAudio.loop = false;
        }
    }

    void FixedUpdate()
    {
        if (!PlayerIsDead())
        {
            PlayerMovement();
        }
    }

    // REMOVED: The empty "protected virtual void OnEnable()" that was causing the duplicate error.

    void PlayerMovement()
    {
        if (currentMovement != Vector3.zero)
        {
            characterController.AddForce(currentMovement.normalized * acceleration, ForceMode.Acceleration);
        }
        else
        {
            playerAnimator.SetBool("stopping", true);
            characterController.AddForce(-characterController.linearVelocity.normalized * deceleration, ForceMode.Acceleration);
        }

        if (characterController.linearVelocity.magnitude > maxSpeed)
        {
            characterController.linearVelocity = characterController.linearVelocity.normalized * maxSpeed;
        }

        if (characterController.linearVelocity.magnitude < 0.1f)
        {
            playerAnimator.SetBool("stopping", false);
            characterController.linearVelocity = Vector3.zero;
        }
    }

    public void OnMove(InputValue value)
    {
        if (PlayerIsDead()) return;

        currentMovementInput = value.Get<Vector2>();
        playerAnimator.SetBool("running", currentMovementInput != Vector2.zero);

        currentMovement.x = currentMovementInput.x;
        currentMovement.z = Mathf.Abs(currentMovementInput.y);
    }
}