using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class SplashToMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(TakeToMenu());
    }
    IEnumerator TakeToMenu()
    {
        yield return new WaitForSeconds(7);
        SceneManager.LoadScene("MainMenu");
    }
    // Update is called once per frame
   
}
