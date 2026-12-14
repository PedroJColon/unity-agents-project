using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class Menu : MonoBehaviour
{
    
    public bool isPaused = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 0.0f;
        isPaused = true;
    }


    public void Play()
    {
        Time.timeScale += 1.0f;
        isPaused = false;


    }

    public void ResetSim()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Stop()
    {
        Time.timeScale = 0.0f;
        isPaused = true;

    }
}
