using UnityEngine;
using UnityEngine.AI;

public class Enemigo : MonoBehaviour
{
    private NavMeshAgent NavMeshAgent;
    private Transform playerTransform;

    void Start()
    {
        NavMeshAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        playerTransform = FindAnyObjectByType<Jugador>().transform;
        NavMeshAgent.destination = playerTransform.position;
    }

    private void OnCollisionEnter(Collision collision){
        if(collision.gameObject.CompareTag("Jugador")){
            Debug.Log("Muerto");
        }
    }
}
