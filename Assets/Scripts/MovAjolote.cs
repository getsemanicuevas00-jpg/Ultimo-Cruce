using UnityEngine;

public class MovAjolote : MonoBehaviour
{
    public LayerMask obstaculos;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            Mover(Vector3.up);
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            Mover(Vector3.down);
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            Mover(Vector3.left);
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            Mover(Vector3.right);
        }
    }

    void Mover(Vector3 direccion)
    {
        Vector3 destino = transform.position + direccion;

        if (Physics2D.OverlapBox(destino,
            new Vector2(0.7f, 0.7f), 0, obstaculos) == null)
        {
            transform.position = destino;
        }
    }
}