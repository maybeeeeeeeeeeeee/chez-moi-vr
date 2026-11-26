using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    public TMP_Text texteInfos;
    public TMP_Text texteMessage;
    public GameObject panneauFin;
    public TMP_Text titreFin;
    public TMP_Text texteFin;

    float finMessage;

    void Start()
    {
        panneauFin.SetActive(false);
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm.enJeu)
            texteInfos.text = "Vies : " + gm.vies + "   Temps : " + (int)gm.temps + "   Camion : " + gm.camion.liste.Count + "/3";
        else
            texteInfos.text = "";

        if (Time.time > finMessage) texteMessage.text = "";
    }

    public void Message(string m, float duree)
    {
        texteMessage.text = m;
        finMessage = Time.time + duree;
    }

    public void Fin(string titre, string texte)
    {
        panneauFin.SetActive(true);
        titreFin.text = titre;
        texteFin.text = texte;
    }
}
