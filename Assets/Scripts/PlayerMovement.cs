using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    [Header("Movement Settings")]
    [SerializeField] float moveSpeed = 5.0f;
    [SerializeField] float jumpSpeed = 10.0f;

    [Header("Ground Check")]
    [SerializeField] float groundCheckDistance = 0.5f;
    [SerializeField] LayerMask Ground;


    [Header("References")]
    [SerializeField] Animator animator;

    Rigidbody rb;
    Vector3 movementVector;
    bool jumpPressed;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        animator.SetFloat("walkSpeed", movementVector.magnitude);
        animator.SetBool("isGrounded", IsGrounded());
        animator.SetFloat("verticalVelocity", rb.linearVelocity.y);
    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && IsGrounded())
            jumpPressed = true;
        //if (ctx.performed)
          //  jumpPressed = true;
    }

    public void OnMovement(InputAction.CallbackContext ctx)
    {
        Vector2 inputVector = ctx.ReadValue<Vector2>();
        movementVector = new Vector3(inputVector.x, 0, inputVector.y);

        if (movementVector != Vector3.zero)
            animator.transform.forward = movementVector.normalized;
    }

    private void FixedUpdate()
    {
        
        Vector3 velocity = new Vector3(movementVector.x * moveSpeed, rb.linearVelocity.y, movementVector.z * moveSpeed);
        rb.linearVelocity = velocity;

        
        if (jumpPressed)
        {
            rb.AddForce(Vector3.up * jumpSpeed, ForceMode.Impulse);
            jumpPressed = false;
        }
    }

    private bool IsGrounded()
    {
        if (!TryGetComponent(out BoxCollider box)) return false;
        Vector3 center = box.bounds.center;
        float halfHeight = box.bounds.extents.y;
        float castDistance = halfHeight + groundCheckDistance;
        return Physics.Raycast(center, Vector3.down, castDistance, Ground);
    }

    private void OnCollisionEnter(Collision collision)
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        
    }






}