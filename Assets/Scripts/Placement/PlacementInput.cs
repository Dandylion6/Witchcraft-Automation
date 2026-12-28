using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlacementInput : MonoBehaviour
{
    [SerializeField] private LevelSession session;
    [SerializeField] private TileCursor tileCursor;

    private bool confirmQueued;
    
    public void OnRotateInput(InputAction.CallbackContext context)
    {
        if (!session.Placement.IsPlacing) return;
        if (!context.performed) return;

        InputAction invert = context.action.actionMap.FindAction("Invert", true);
        session.Placement.Rotate(clockwise: !invert.IsPressed());
    }

    public void OnConfirmInput(InputAction.CallbackContext context)
    {
        if (!session.Placement.IsPlacing) return;
        if (context.performed)
        {
            confirmQueued = true;
        }
    }

    private void Update()
    {
        bool confirm = confirmQueued;
        confirmQueued = false;
        
        if (!session.Placement.IsPlacing) return;
        session.Placement.MoveTo(tileCursor.GetTilePosition());

        bool isOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        if (confirm && !isOverUI)
        {
            session.Placement.TryPlace();
        }
    }
}
