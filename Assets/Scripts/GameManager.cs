using Unity.AI.Navigation;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public XROrigin joueur;
    public Transform pointDeDepart;
    public Camion camion;
    public HUD hud;
    public NavMeshSurface navMesh;
    public Souvenir miroir;
    public Light soleil;
    public float dureePartie = 120f;
    public int vies = 3;

    public float temps;
    public bool enJeu;
    public Transform tete;

    float total;

    void Awake()
    {
        Instance = this;
        navMesh.BuildNavMesh();
    }

    void Start()
    {
        tete = joueur.Camera.transform;
        total = dureePartie + Sauvegarde.Bonus();
        temps = total;
        enJeu = true;
        miroir.gameObject.SetActive(Sauvegarde.Miroir());
        hud.Message("Mets 3 souvenirs dans le camion et évite les ombres", 6f);
    }

    void Update()
    {
        if (!enJeu)
        {
            if (Keyboard.current.rKey.wasPressedThisFrame) Rejouer();
            if (Keyboard.current.mKey.wasPressedThisFrame) RetourMenu();
            return;
        }

        temps -= Time.deltaTime;
        soleil.intensity = Mathf.Lerp(0.3f, 1.2f, temps / total);

        if (temps <= 0) Perdre("Le temps est fini");
    }

    public void Attrape(Souvenir s)
    {
        AudioManager.Instance.Jouer(AudioManager.Instance.sonCapture);
        hud.Message(s.nom + "\n" + s.texte, 4f);
    }

    public void Depose(Souvenir s)
    {
        AudioManager.Instance.Jouer(AudioManager.Instance.sonDepot);
        if (camion.Plein() || s.categorie == Categorie.Secret) Gagner();
    }

    public void Touche()
    {
        if (!enJeu) return;

        vies--;
        AudioManager.Instance.Jouer(AudioManager.Instance.sonTouche);
        joueur.transform.position = pointDeDepart.position;

        if (vies <= 0) Perdre("Les ombres t'ont attrapé");
        else hud.Message("Une ombre t'a touché", 3f);
    }

    void Gagner()
    {
        enJeu = false;
        Fin fin = Fins.Calculer(camion.liste);
        AudioManager.Instance.Jouer(AudioManager.Instance.sonVictoire);
        hud.Fin(Fins.Titre(fin), Fins.Phrase(fin));
    }

    void Perdre(string raison)
    {
        enJeu = false;
        Sauvegarde.AjouterDefaite();
        AudioManager.Instance.Jouer(AudioManager.Instance.sonDefaite);
        hud.Fin("Perdu", raison + "\nBonus : 30 secondes en plus à la prochaine partie");
    }

    public void Rejouer()
    {
        SceneManager.LoadScene("Jeu");
    }

    public void RetourMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}
