using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlataformController : MonoBehaviour
{
    public Rigidbody plataformRB;
    public Transform[] plataformPositions;
    public float plataformSpeed;

    private int actualPosition = 0;
    private int nextPoisition = 1;

    public bool moveToTheNext = true;
    public float waitTime;
    void Update()
    {
        MovePlataform();
    }

    void MovePlataform()
    {
        if (moveToTheNext)
        {
            StopCoroutine(waitForMove(0));
            plataformRB.MovePosition(Vector3.MoveTowards(plataformRB.position, plataformPositions[nextPoisition].position, plataformSpeed * Time.deltaTime));
        }


        if (Vector3.Distance(plataformRB.position, plataformPositions[nextPoisition].position) <= 0)
        {
            StartCoroutine(waitForMove(waitTime));
            actualPosition = nextPoisition;
            nextPoisition++;
            if (nextPoisition > plataformPositions.Length - 1)
            {
                nextPoisition = 0;
            }
        }
    }
    IEnumerator waitForMove(float time)
    {
        moveToTheNext = false;
        yield return new WaitForSeconds(time);
        moveToTheNext = true;
    }
}

