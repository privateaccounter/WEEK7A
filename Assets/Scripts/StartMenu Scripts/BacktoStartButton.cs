using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToStartButton : MonoBehaviour
{
    public void GoToStart()
    {
        SceneManager.LoadScene("StartScene");
    }
}
