using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuInicio : MonoBehaviour
{
	    public void Jugar()
    {

        SceneManager.LoadScene("MainScene");
    }


    public void Creditos()
    {
      SceneManager.LoadScene("Creditos");
    }

    public void Salir()
    {
        Debug.Log("Salir del juego");
        Application.Quit(); 
    }
}
