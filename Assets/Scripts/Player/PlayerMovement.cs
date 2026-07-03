using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public FixedJoystick joystick;
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float rotationSpeed = 10f;
    private float verticalVelocity;

    [Header("Crouch Settings")]
    public float crouchHeight = 1f;        // Crouch karte waqt controller ki height
    public float standingHeight = 2f;     // Normal height
    public Vector3 crouchCenter = new Vector3(0, 0.5f, 0); // Crouch mein center point
    public Vector3 standingCenter = new Vector3(0, 1f, 0); // Normal center
    public Transform visualMesh;           // Player ka model
    public float meshYOffsetOnCrouch = 0.5f; 

    private CharacterController controller;
    private Animator anim;
    
    // YAHAN CHANGE KIYA HAI: isCrouching ko public kar diya hai taake GuardFOV isay parh sake
    public bool isCrouching = false; 
    
    private Vector3 originalMeshPos;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
        
        if(visualMesh != null) originalMeshPos = visualMesh.localPosition;
    }

    void Update()
    {
        float h = joystick.Horizontal;
        float v = joystick.Vertical;

        Vector3 moveDirection = new Vector3(h, 0, v);
        float inputMagnitude = moveDirection.magnitude;

        // --- GRAVITY LOGIC ---
        if (controller.isGrounded)
        {
            verticalVelocity = -2f; 
        }
        else
        {
            verticalVelocity -= 9.81f * Time.deltaTime; 
        }

        if (inputMagnitude > 0.1f)
        {
            float currentSpeed = isCrouching ? 1.5f : (inputMagnitude > 0.6f ? runSpeed : walkSpeed);
            
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            Vector3 finalMovement = moveDirection * currentSpeed;
            finalMovement.y = verticalVelocity; 
            
            controller.Move(finalMovement * Time.deltaTime);
        }
        else
        {
            Vector3 finalMovement = Vector3.zero;
            finalMovement.y = verticalVelocity;
            controller.Move(finalMovement * Time.deltaTime);
        }

        anim.SetFloat("Speed", inputMagnitude * (inputMagnitude > 0.6f && !isCrouching ? 2f : 1f));
        anim.SetBool("isCrouching", isCrouching);
    }

    public void ToggleCrouch()
    {
        isCrouching = !isCrouching;
        anim.SetBool("isCrouching", isCrouching);

        if (isCrouching)
        {
            controller.height = crouchHeight; 
            controller.center = crouchCenter; 
            
            walkSpeed = 1.5f;
            runSpeed = 1.5f;
        }
        else
        {
            controller.height = standingHeight; 
            controller.center = standingCenter; 
            
            walkSpeed = 3f;
            runSpeed = 6f;
        }
    }
}