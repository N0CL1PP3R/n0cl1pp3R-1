using UnityEngine;
using UnityEngine.SceneManagement;

public class Play_button_script : MonoBehaviour
{
    // Appelé par le bouton Play (OnClick)
    public void OnPlayClicked()
    {
        SceneManager.LoadScene("Level_Selection");
    }

    // Optionnel: quitter le jeu depuis un autre bouton
    public void OnQuitClicked()
    {
        Application.Quit();
        // En Editor, Application.Quit ne ferme pas l'éditeur.
        // Debug.Log pour confirmer l'appel:
        Debug.Log("Quit requested.");
    }
}
