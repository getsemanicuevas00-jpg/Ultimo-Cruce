using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class SistemaPuntos : MonoBehaviour
{
    public int puntos = 0;
    public int gotas = 0;
    public int gotasNecesarias = 3;

    public TMP_Text textoPuntos;
    public TMP_Text textoGotas;

    void Start()
    {
        if (SceneManager.GetActiveScene().name == "Nivel2")
        {
            puntos = PlayerPrefs.GetInt("Puntos", 0);
        }

        ActualizarTexto();
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Gota"))
        {
            gotas++;
            puntos += 100;

            Destroy(otro.gameObject);
            ActualizarTexto();
        }
    }

    void ActualizarTexto()
    {
        textoPuntos.text = "Puntos: " + puntos;
        textoGotas.text = gotas + "/" + gotasNecesarias;
    }
}