using UnityEngine;
using UnityEngine.SceneManagement;

public class QuitGame : MonoBehaviour
{
    public void SairDoGame()
    {
        SceneManager.LoadScene("TitleScene");
        Time.timeScale = 1f;
    }

    void Awake()
    {
        int numAudioManagers = FindObjectsOfType<AudioManager>().Length;
        if (numAudioManagers > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

}