using UnityEngine;

public class Puerta : MonoBehaviour
{
    public SistemaPuntos sistemaPuntos;
    public Sprite puertaCerrada;
    public Sprite puertaAbierta;

    void Update()
    {
        if (sistemaPuntos.gotas >= sistemaPuntos.gotasNecesarias)
        {
            GetComponent<SpriteRenderer>().sprite = puertaAbierta;
        }
        else
        {
            GetComponent<SpriteRenderer>().sprite = puertaCerrada;
        }
    }
}