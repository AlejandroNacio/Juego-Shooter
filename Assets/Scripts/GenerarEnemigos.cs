using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class GenerarEnemigos : MonoBehaviour
{
    public Transform parentObjectEnemigos;

    public Transform[] puntosInicio;
    private float tiempoEntreEnemigos = 0f;

    public GameObject enemigo;

    public TiempoEnemigos timerEnemigo;
    public float refrescoEnemigo = 1f;
    public float velocidadEnemigo = 3.5f;
    public float dificultadEnemigos = 0;



    void Start()
    {
        timerEnemigo = FindAnyObjectByType<TiempoEnemigos>();
        StartCoroutine("DificultadCreacionEnemigos");
    }

    void Update()
    {
        dificultadEnemigos = timerEnemigo.getTimerEnemigos();

        if(dificultadEnemigos >= 0 && dificultadEnemigos < 30){
            refrescoEnemigo = 2.0f;
            velocidadEnemigo = 3.5f;
        }
        if(dificultadEnemigos >= 30 && dificultadEnemigos < 60){
            refrescoEnemigo = 1.0f;
            velocidadEnemigo = 4.0f;
        }
        if(dificultadEnemigos >= 60){
            refrescoEnemigo = 0.5f;
            velocidadEnemigo = 4.5f;
        }
    }
    IEnumerator DificultadCreacionEnemigos(){
        yield return new WaitForSeconds(refrescoEnemigo);
        CrearEnemigos();
        StartCoroutine("DificultadCreacionEnemigos");
    }
    void CrearEnemigos(){
    
                int aleatorioPuntosInicio = Random.Range(0, 3);
                GameObject nuevoEnemigo;
                nuevoEnemigo = Instantiate(enemigo, puntosInicio[aleatorioPuntosInicio].position, puntosInicio[aleatorioPuntosInicio].rotation, parentObjectEnemigos);
                NavMeshAgent agent = nuevoEnemigo.GetComponent<NavMeshAgent>();
                agent.speed = velocidadEnemigo;
            
    }
}
