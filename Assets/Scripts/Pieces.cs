using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

// Place des pieces (image Assets/Resources/piece.png) dans la scene Jeu.
// Rien a faire dans l'editeur : le script se lance tout seul quand la scene Jeu est chargee.
public class Pieces : MonoBehaviour
{
    const int nombre = 15;          // nombre de pieces
    const float taille = 0.3f;      // diametre en metres
    const float hauteur = 0.8f;     // hauteur au-dessus du sol
    const float distanceRamassage = 0.8f;

    static Sprite sprite;

    float decalage;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        SceneManager.sceneLoaded += (scene, mode) => { if (scene.name == "Jeu") Creer(); };
        if (SceneManager.GetActiveScene().name == "Jeu") Creer();
    }

    static void Creer()
    {
        if (sprite == null)
        {
            Texture2D tex = Resources.Load<Texture2D>("piece");
            if (tex == null) { Debug.LogWarning("Pieces : image Resources/piece.png introuvable"); return; }
            sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width / taille);
        }

        // Les points sont pris sur la NavMesh (construite dans GameManager.Awake), donc la ou on peut marcher.
        NavMeshTriangulation nav = NavMesh.CalculateTriangulation();
        if (nav.indices.Length == 0) { Debug.LogWarning("Pieces : pas de NavMesh"); return; }

        GameObject parent = new GameObject("Pieces");
        for (int i = 0; i < nombre; i++)
        {
            int t = Random.Range(0, nav.indices.Length / 3) * 3;
            Vector3 a = nav.vertices[nav.indices[t]], b = nav.vertices[nav.indices[t + 1]], c = nav.vertices[nav.indices[t + 2]];
            float u = Random.value, v = Random.value;
            if (u + v > 1) { u = 1 - u; v = 1 - v; }
            Vector3 pos = a + u * (b - a) + v * (c - a) + Vector3.up * hauteur;

            GameObject piece = new GameObject("Piece " + (i + 1));
            piece.transform.SetParent(parent.transform);
            piece.transform.position = pos;
            piece.AddComponent<SpriteRenderer>().sprite = sprite;
            piece.AddComponent<Pieces>().decalage = Random.value * 10f;
        }
    }

    void Update()
    {
        // La piece tourne et flotte.
        transform.Rotate(0, 120f * Time.deltaTime, 0);
        transform.position += Vector3.up * Mathf.Sin((Time.time + decalage) * 2f) * 0.1f * Time.deltaTime;

        // Le joueur la ramasse en passant a cote.
        Camera cam = Camera.main;
        if (cam == null) return;
        Vector3 d = cam.transform.position - transform.position;
        d.y = 0; // distance au sol seulement (la tete est plus haute que la piece)
        if (d.magnitude < distanceRamassage)
            Destroy(gameObject);
    }
}
