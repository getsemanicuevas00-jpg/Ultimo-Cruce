using UnityEngine;

public class MovBasura : MonoBehaviour
{
    public float velocidad = 3f;

    void Update()
    {
        transform.position += Vector3.right * velocidad * Time.deltaTime;

        if (transform.position.x > 10)
        {
            transform.position = new Vector3(-10, transform.position.y, 0);
        }

        if (transform.position.x < -10)
        {
            transform.position = new Vector3(10, transform.position.y, 0);
        }
    }
}