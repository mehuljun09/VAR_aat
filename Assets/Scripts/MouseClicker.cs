using UnityEngine;
using UnityEngine.EventSystems;

public class MouseClicker : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))  // left click
        {
            // Don't raycast if clicking on UI
            if (EventSystem.current.IsPointerOverGameObject())
                return;

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 10f))
            {
                var interactable = hit.collider.GetComponent<InteractableObject>();
                if (interactable != null) interactable.Interact();

                var keyhole = hit.collider.GetComponent<Puzzle_HiddenKey>();
                if (keyhole != null) keyhole.TryUnlock();
            }
        }
    }
}