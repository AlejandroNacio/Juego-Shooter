using UnityEngine;

public class Bala : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Enemigo"))
        {
            Puntos puntosScript = FindObjectOfType<Puntos>();
            if(puntosScript != null)
            {
                puntosScript.SumarPuntos();
            }

            Destroy(collision.gameObject);
        }

        Destroy(gameObject);
    }
}


