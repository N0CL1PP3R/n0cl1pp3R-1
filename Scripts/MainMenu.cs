using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Charger la scène du jeu
    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene"); // mets le nom de ta scène de jeu
    }

    // Ouvrir un menu d’options (à créer)
    public void OpenOptions()
    {
        Debug.Log("Options ouvertes !");
        // Ici tu peux activer un panel d’options
    }

    // Quitter le jeu
    public void QuitGame()
    {
        Debug.Log("Quitter le jeu !");
        Application.Quit();
    }
}