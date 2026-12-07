using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public void Empezar()
    {
        Debug.Log("Boton presionado");

        Time.timeScale = 1;

        PlayerPrefs.SetInt("Puntos", 0);
        PlayerPrefs.SetInt("Vidas", 3);
        PlayerPrefs.Save();

        SceneManager.LoadScene("Nivel1");
    }
}