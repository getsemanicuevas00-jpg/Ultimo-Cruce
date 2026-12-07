using UnityEngine;
using UnityEngine.SceneManagement;

public class Meta : MonoBehaviour
{
    public SistemaPuntos sistemaPuntos;
    public SistemaVidas sistemaVidas;
    public GameObject textoVictoria;

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Meta"))
        {
            if (sistemaPuntos.gotas >= sistemaPuntos.gotasNecesarias)
            {
                PlayerPrefs.SetInt("Puntos", sistemaPuntos.puntos);
                PlayerPrefs.SetInt("Vidas", sistemaVidas.vidas);
                PlayerPrefs.Save();

                if (SceneManager.GetActiveScene().name == "Nivel1")
                {
                    SceneManager.LoadScene("Nivel2");
                }
                else
                {
                    textoVictoria.SetActive(true);
                    Time.timeScale = 0;
                    GetComponent<MovAjolote>().enabled = false;
                }
            }
        }
    }
}