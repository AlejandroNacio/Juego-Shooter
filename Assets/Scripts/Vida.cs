using UnityEngine;
using TMPro;   
using UnityEngine.SceneManagement;

public class Vida : MonoBehaviour
{
    
    public int vidas = 2;
    public TMP_Text textoVidaValor;
    public Jugador jugador;
    public TiempoEnemigos timerEnemigos;
    public Transform puntoInicial;
    public Transform[] enemigos;   

    void Start()
    {
        vidas = 2;
        textoVidaValor.text = vidas.ToString();

        jugador = FindAnyObjectByType<Jugador>();         
      //  timerEnemigos = FindAnyObjectByType<TiempoEnemigos>();
    }

    void Update()
    {
        if (vidas == 0)
        {
            SceneManager.LoadScene("MenuInicio");
        }
    }

    public void QuitaVida()
    {
        vidas--;
        textoVidaValor.text = vidas.ToString();


        jugador.characterController.enabled = false;
        jugador.transform.position = puntoInicial.position;
        jugador.characterController.enabled = true;
    }

    void DestruirTodosLosEnemigos()
    {
        if (enemigos != null)
        {
            foreach (Transform enemigo in enemigos)
            {
                Destroy(enemigo.gameObject);
            }
        }
    }
}

