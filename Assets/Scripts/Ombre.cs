using UnityEngine;
using UnityEngine.AI;

public class Ombre : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float distanceVue = 4f;

    NavMeshAgent agent;
    Transform cible;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.enabled = true;
        cible = pointA;
    }

    void Update()
    {
        if (!GameManager.Instance.enJeu)
        {
            agent.isStopped = true;
            return;
        }

        Vector3 j = GameManager.Instance.tete.position;
        j.y = transform.position.y;
        float d = Vector3.Distance(transform.position, j);

        if (d < 0.8f)
        {
            GameManager.Instance.Touche();
        }
        else if (d < distanceVue)
        {
            agent.SetDestination(j);
        }
        else
        {
            agent.SetDestination(cible.position);
            if (Vector3.Distance(transform.position, cible.position) < 0.5f)
            {
                if (cible == pointA) cible = pointB;
                else cible = pointA;
            }
        }
    }
}
