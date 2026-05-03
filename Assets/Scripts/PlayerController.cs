using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 4f;
    public float lookSpeed = 2f;

    private CharacterController controller;
    private float rotX = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Debug.Log("[PlayerController] Started OK");
    }

    void Update()
    {
        // Toggle cursor with ESC
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        // Only rotate when cursor is locked
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            HandleLook();
        }

        HandleMove();
    }

    void HandleLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * lookSpeed;
        float mouseY = Input.GetAxis("Mouse Y") * lookSpeed;
        rotX -= mouseY;
        rotX = Mathf.Clamp(rotX, -80f, 80f);
        transform.localEulerAngles = new Vector3(
            rotX,
            transform.localEulerAngles.y + mouseX,
            0f
        );
    }

    void HandleMove()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // Build movement direction
        Vector3 move = (transform.forward * v) + (transform.right * h);
        move.y = -2f;  // gravity

        // Move using CharacterController — this RESPECTS COLLIDERS
        controller.Move(move * moveSpeed * Time.deltaTime);
    }

    public void AllowExit()
    {
        Debug.Log("[PlayerController] Exit allowed!");
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}