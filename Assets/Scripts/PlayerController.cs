using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float lookSpeed = 2f;
    private float rotX = 0f;

    void Start()
    {
        Debug.Log("[PlayerController] Started OK");
    }

    void Update()
    {
        // Toggle cursor lock with ESC key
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

        // Only rotate camera when cursor is locked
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
        rotX  = Mathf.Clamp(rotX, -80f, 80f);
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
        transform.position += transform.forward * v * moveSpeed * Time.deltaTime;
        transform.position += transform.right   * h * moveSpeed * Time.deltaTime;

        // Lock to floor
        transform.position = new Vector3(
            transform.position.x,
            1.6f,
            transform.position.z
        );
    }

    public void AllowExit()
    {
        Debug.Log("[PlayerController] Exit allowed!");
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;
    }
}