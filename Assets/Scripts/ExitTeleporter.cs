using UnityEngine;

public class ExitTeleporter : MonoBehaviour

   
{
    private GameObject currentTeleporter;
    public string SceneToLoad = "";

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (currentTeleporter != null)
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(SceneToLoad);
            }
        }
    }
        private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            currentTeleporter = collision.gameObject;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (collision.gameObject == currentTeleporter)
            {
                currentTeleporter = null;
            }
        }
    }
}