using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public GameObject panneauMenu;
    public GameObject panneauAide;

    void Start()
    {
        Retour();
    }

    void Update()
    {
        if (Keyboard.current.enterKey.wasPressedThisFrame) Jouer();
    }

    public void Jouer()
    {
        SceneManager.LoadScene("Jeu");
    }

    public void AfficherAide()
    {
        panneauMenu.SetActive(false);
        panneauAide.SetActive(true);
    }

    public void Retour()
    {
        panneauMenu.SetActive(true);
        panneauAide.SetActive(false);
    }

    public void Quitter()
    {
        Application.Quit();
    }
}
