using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomCursor : MonoBehaviour
{
    public Texture2D crosshairTexture;
    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(gameObject);

        // Set the hotspot to the center of the texture
        Vector2 hotspot = new Vector2(crosshairTexture.width / 2, crosshairTexture.height / 2);

        // Apply the custom cursor with the defined hotspot
        Cursor.SetCursor(crosshairTexture, hotspot, CursorMode.Auto);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
