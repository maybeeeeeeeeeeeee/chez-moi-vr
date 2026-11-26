using System.Collections.Generic;
using UnityEngine;

public class Camion : MonoBehaviour
{
    public int places = 3;
    public List<Categorie> liste = new List<Categorie>();

    public bool Plein()
    {
        return liste.Count >= places;
    }

    void OnTriggerStay(Collider other)
    {
        Souvenir s = other.GetComponent<Souvenir>();
        if (s == null || s.EstTenu() || Plein() || !GameManager.Instance.enJeu) return;

        liste.Add(s.categorie);
        s.gameObject.SetActive(false);
        GameManager.Instance.Depose(s);
    }
}
