using UnityEngine;
using UnityEngine.InputSystem;

public class TileCursor : MonoBehaviour
{
    private Camera currentCamera;
    private Plane floorPlane;

    public bool TryGetTilePosition(out Vector2Int position)
    {
        position = Vector2Int.zero;
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        
        Ray ray = currentCamera.ScreenPointToRay(mousePosition);
        if (!floorPlane.Raycast(ray, out float enterDistance)) return false;
        
        Vector3 worldPosition = ray.GetPoint(enterDistance);
        position = new Vector2Int(Mathf.FloorToInt(worldPosition.x), Mathf.FloorToInt(worldPosition.z));
        return true;
    }

    public Vector2Int? GetTilePosition()
    {
        if (!TryGetTilePosition(out Vector2Int position)) return null;
        return position;
    }
    
    private void Awake()
    {
        currentCamera = Camera.main;
        floorPlane = new Plane(Vector3.up, Vector3.zero);
    }
}
