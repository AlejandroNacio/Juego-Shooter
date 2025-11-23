using UnityEngine;
using TMPro;

public class Puntos : MonoBehaviour
{
    int puntos = 0;
    public TMP_Text ValorPuntos;

    void Start()
    {
        puntos = 0;
        ValorPuntos.text = puntos.ToString();
    }

    public void SumarPuntos()
    {
        puntos++;
        ValorPuntos.text = puntos.ToString();
    }
}

