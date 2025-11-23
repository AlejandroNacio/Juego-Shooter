using UnityEngine;
using TMPro;

public class TiempoEnemigos : MonoBehaviour
{
    float timerEnemigo = 0;
    public TMP_Text textoTimerValor;

    void Start()
    {
        timerEnemigo = 0;
    }

    void Update()
    {
        timerEnemigo += Time.deltaTime;
        textoTimerValor.text = timerEnemigo.ToString("f1"); 
    }

    public float getTimerEnemigos(){
        return timerEnemigo;
    }
}
