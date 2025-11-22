using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Dipanggil tombol PLAY
    public void PlayGame()
    {
        SceneManager.LoadScene("carcustome"); // nama harus sama persis dengan nama scene
    }

    // Dipanggil tombol QUIT
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Keluar game");
    }
}
