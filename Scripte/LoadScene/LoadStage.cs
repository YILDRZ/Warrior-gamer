using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadStage : MonoBehaviour
{
       
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Stage2"))
        {
            SceneManager.LoadScene(1);
        }
         if (collision.CompareTag("Stage"))
        {
            SceneManager.LoadScene(0);
            
        }
    }
}
