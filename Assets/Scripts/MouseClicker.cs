using UnityEngine;

public class MouseClicker : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))  // left click
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 10f))
            {
                // Try to interact with whatever was clicked
                var interactable = hit.collider.GetComponent<InteractableObject>();
                if (interactable != null) interactable.Interact();

                var keyhole = hit.collider.GetComponent<Puzzle_HiddenKey>();
                if (keyhole != null) keyhole.TryUnlock();
            }
        }
    }
}