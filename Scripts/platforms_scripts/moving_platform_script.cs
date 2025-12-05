using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Vector3 pointA;
    public Vector3 pointB;
    public float speed = 2f;
    private bool goingToB = true;

    void Update()
    {
        if (goingToB)
            transform.position = Vector3.MoveTowards(transform.position, pointB, speed * Time.deltaTime);
        else
            transform.position = Vector3.MoveTowards(transform.position, pointA, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, pointA) < 0.1f) goingToB = true;
        if (Vector3.Distance(transform.position, pointB) < 0.1f) goingToB = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Attache directement le joueur à la plateforme
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Détache le joueur quand il quitte la plateforme
            collision.transform.SetParent(null);
        }
    }
}
