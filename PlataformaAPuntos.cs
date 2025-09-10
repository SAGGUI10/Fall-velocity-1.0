using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlataformaAPuntos : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public Transform pointC;
    public float speed = 2.0f;
    public float initialDelay = 5.0f;  // Tiempo de retraso antes de que la plataforma comience a moverse

    private bool movingToB = true;

    void Start()
    {
        Invoke("StartMoving", initialDelay);
    }

    void StartMoving()
    {
        StartCoroutine(MovePlatform());
    }

    IEnumerator MovePlatform()
    {
        while (true)
        {
            // Mover de A a B y viceversa cinco veces
            for (int i = 0; i < 5; i++)
            {
                yield return StartCoroutine(MoveToPoint(movingToB ? pointB : pointA));
                movingToB = !movingToB;
                yield return new WaitForSeconds(2.0f);
            }

            // Mover de A a C una vez
            yield return StartCoroutine(MoveToPoint(pointC));
            yield return StartCoroutine(MoveToPoint(pointA));

            // Reiniciar el ciclo
            movingToB = true;
        }
    }

    IEnumerator MoveToPoint(Transform target)
    {
        while (Vector3.Distance(transform.position, target.position) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
            yield return null;
        }
        transform.position = target.position;
    }
}


