using UnityEngine;
using UnityEngine.InputSystem;

public class PlacementInput : MonoBehaviour
{
    [SerializeField] private LevelSession session;
    [SerializeField] private TileCursor tileCursor;
    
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
        if (!context.performed)
        {
            session.Placement.TryPlace();
        }
    }

    private void Update()
    {
        if (!session.Placement.IsPlacing) return;
        session.Placement.MoveTo(tileCursor.GetTilePosition());
    }
}
