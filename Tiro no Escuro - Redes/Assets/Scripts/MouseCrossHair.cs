using UnityEngine;

public class MouseCrossHair : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Texture2D crossHair;

    private Vector2 cursorHotSpot;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera = GetComponent<Camera>();
        cursorHotSpot = new Vector2(crossHair.width / 2, crossHair.height / 2);
        Cursor.SetCursor(crossHair, cursorHotSpot, CursorMode.Auto);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
