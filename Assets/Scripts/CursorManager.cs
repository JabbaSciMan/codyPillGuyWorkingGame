using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorManager : MonoBehaviour
{
      private Camera _cam;
      private float speed = 1000;
      [SerializeField] private Texture2D cursorTexture;
      [SerializeField] private Texture2D cursorTexture1;

      private Vector2 cursorHotspot;

    
    void Start()
    {
        cursorHotspot = new Vector2(cursorTexture.width / 2, cursorTexture.height / 2);
        Cursor.SetCursor(cursorTexture, cursorHotspot, CursorMode.Auto); 
        _cam = Camera.main;    
    }

    void Update()
    {
        

        var mousePosition = _cam.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0;

        transform.position = Vector2.MoveTowards(transform.position, mousePosition, speed * Time.deltaTime);

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Cursor.SetCursor(cursorTexture1, cursorHotspot, CursorMode.Auto); 
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Cursor.SetCursor(cursorTexture, cursorHotspot, CursorMode.Auto); 
        }
    }
}