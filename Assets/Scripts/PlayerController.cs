using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController), typeof(Gravity))]
public class BaseChar : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumppower = 1.5f;

    private CharacterController controller;
    private Gravity gravityScript;

    private Vector3 directionInnput;
    private float lastInputY = 0f;
    private bool jumpRequested = false;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        gravityScript = GetComponent<Gravity>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        directionInnput = context.ReadValue<Vector3>();

        if (directionInnput.y > 0f && lastInputY <= 0f)
        {
            jumpRequested = true;
        }

        lastInputY = directionInnput.y;
    }

    void Update()
    {
        if (jumpRequested)
        {
            if (controller.isGrounded)
            {
                float jumpVelocity = Mathf.Sqrt(jumppower * -2f * gravityScript.GravityY);
                gravityScript.VerticalVelocity = new Vector3(0f, jumpVelocity, 0f);
            }
            jumpRequested = false;
        }

        Vector3 move = transform.right * directionInnput.x + transform.forward * directionInnput.z;
        controller.Move(move * speed * Time.deltaTime);
    }
}
