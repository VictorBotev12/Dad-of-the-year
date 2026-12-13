using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class Death : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!(collision.GetComponentInParent<Player>() == null))
        {
            SceneManager.LoadScene("ba");
        }
    }

}