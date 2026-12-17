using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] public CharacterController characterController;
    [SerializeField] private float speed = 5;
    [SerializeField] private float backMoveSpeed = 3f;
    [SerializeField] private float sideMoveSpeed = 3f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] float gravity = -10f;
    [SerializeField] private float mouseSense = 200f;
    private float jumpVelocity;
    private Vector3 movement;
    private bool jumpPressed;

    //player health script for damage
    public PlayerHealthScript phs;


    //Gonna Start Testing changing the angle for movement
    //Most likely going to need to nerf strafing and back strafing because movement is a little cooked
    //(I might fix but if one of you guys is interested in attempting go for it on your own branch).
    //-Nik

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (Input.GetButtonDown("Jump"))
        {
            jumpPressed = true;
        }
        float mouseX = Input.GetAxis("Mouse X") * mouseSense * Time.deltaTime;
        transform.Rotate(Vector3.up * mouseX);
    }
    private void FixedUpdate()
    {
        movement.x = Input.GetAxis("Horizontal");
        movement.y = Input.GetAxis("Vertical");

        Vector3 input = new Vector3(movement.x, 0, movement.y).normalized;

        float currentDirectionalSpeed = input.z < 0 ? backMoveSpeed : speed;
        Vector3 move = new Vector3(input.x * sideMoveSpeed, 0, input.z * currentDirectionalSpeed);
        move = transform.TransformDirection(move);

        if (characterController.isGrounded && jumpVelocity < 0)
        {
            jumpVelocity = -3f;
        }
        
        if (jumpPressed && characterController.isGrounded) {
            jumpVelocity = Mathf.Sqrt(jumpHeight * -gravity);
        }
        jumpPressed = false;

        jumpVelocity += gravity * Time.deltaTime;

        Vector3 velocity = move;
        velocity.y = jumpVelocity;

        characterController.Move(velocity * Time.deltaTime);
    }

    //hi its me aurora again hijacking your script
    //dropping how the player takes damagage here and referencing the player health script hereee

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            phs.TakeDamage(1);
        }
    }
}
