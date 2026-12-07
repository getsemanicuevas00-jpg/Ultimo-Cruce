using UnityEngine;
using UnityEngine.SceneManagement;

public class SistemaVidas : MonoBehaviour
{
    public int vidas = 3;

    public GameObject corazon1;
    public GameObject corazon2;
    public GameObject corazon3;
    public GameObject textoDerrota;

    private Vector3 posicionInicial;

    void Start()
    {
        Time.timeScale = 1;

        posicionInicial = transform.position;

        if (SceneManager.GetActiveScene().name == "Nivel2")
        {
            vidas = PlayerPrefs.GetInt("Vidas", 3);
        }

        ActualizarCorazones();
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Basura"))
        {
            vidas--;

            ActualizarCorazones();

            if (vidas > 0)
            {
                transform.position = posicionInicial;
            }
            else
            {
                textoDerrota.SetActive(true);
                Time.timeScale = 0;
                gameObject.SetActive(false);
            }
        }
    }

    void ActualizarCorazones()
    {
        corazon1.SetActive(vidas >= 1);
        corazon2.SetActive(vidas >= 2);
        corazon3.SetActive(vidas >= 3);
    }
}