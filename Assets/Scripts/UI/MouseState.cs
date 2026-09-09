using UnityEngine;

public class MouseState : MonoBehaviour
{
    private void Start()
    {
        if (!Cursor.visible)
        {
            Cursor.visible = true;
        }
    }
}
