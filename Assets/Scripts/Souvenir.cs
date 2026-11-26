using UnityEngine;
using UnityEngine.AI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Souvenir : MonoBehaviour
{
    public string nom;
    public string texte;
    public Categorie categorie;
    public float distanceFuite = 3f;

    NavMeshAgent agent;
    XRGrabInteractable grab;
    Rigidbody rb;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        grab = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
        grab.selectEntered.AddListener(Attrape);
        grab.selectExited.AddListener(Lache);
    }

    void Start()
    {
        agent.enabled = true;
    }

    void Update()
    {
        if (!agent.enabled || !GameManager.Instance.enJeu) return;

        Vector3 j = GameManager.Instance.tete.position;
        j.y = transform.position.y;

        if (Vector3.Distance(transform.position, j) < distanceFuite)
        {
            Vector3 dir = (transform.position - j).normalized;
            agent.SetDestination(transform.position + dir * 2f);
        }
    }

    public bool EstTenu()
    {
        return grab.isSelected;
    }

    void Attrape(SelectEnterEventArgs args)
    {
        agent.enabled = false;
        GameManager.Instance.Attrape(this);
    }

    void Lache(SelectExitEventArgs args)
    {
        rb.isKinematic = false;
        Invoke("Repartir", 2f);
    }

    void Repartir()
    {
        if (EstTenu()) return;
        rb.isKinematic = true;
        transform.rotation = Quaternion.identity;
        agent.enabled = true;
    }
}
