using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlacementInput : MonoBehaviour
{
    [SerializeField] private LevelSession session;
    [SerializeField] private TileCursor tileCursor;

    private Vector2Int? currentTilePosition;
    private bool confirmHeld;
    private bool confirmPressed;
    
    public void OnRotateInput(InputAction.CallbackContext context)
    {
        if (!session.Placement.IsPlacing) return;
        if (!context.performed) return;

        InputAction invert = context.action.actionMap.FindAction("Invert", true);
        session.Placement.Rotate(clockwise: !invert.IsPressed());
    }

    public void OnConfirmInput(InputAction.CallbackContext context)
    {
        if (context.canceled) confirmHeld = false;
        else if (session.Placement.IsPlacing && context.performed)
        {
            confirmHeld = true;
            confirmPressed = true;
        }
    }

    public void OnEditInput(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        session.Placement.TryPickUp();
    }

    public void OnCancelInput(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        session.Placement.Cancel();
    }

    public void OnReturnInput(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        session.Placement.TryReturn();
    }

    private void Update()
    {
        bool pressed = confirmPressed;
        confirmPressed = false;
        
        Vector2Int? newTilePosition = tileCursor.GetTilePosition();
        bool positionChanged = currentTilePosition != newTilePosition;
        if (positionChanged)
        {
            session.Placement.MoveTo(newTilePosition);
            currentTilePosition = newTilePosition;
        }
        
        if (!pressed && !(confirmHeld && positionChanged)) return;
        
        bool isOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        if (!isOverUI) session.Placement.TryPlace();
    }
}
