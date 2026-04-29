using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 4f;
    public float lookSpeed = 2f;

    private CharacterController cc;
    private float rotX   = 0f;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible   = false;
        Debug.Log("[PlayerController] Started OK");
    }

    void Update()
    {
        HandleLook();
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

        Vector3 move = (transform.forward * v) + (transform.right * h);
        move.y = -2f;

        cc.Move(move * moveSpeed * Time.deltaTime);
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