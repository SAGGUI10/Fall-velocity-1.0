using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthAndDamage : MonoBehaviour
{
    public int vida = 100;
    public bool invencible = false;
    public float tiempoInvencible = 1f;
    public float tiempoFrenado = 0.2f;
    public GameObject canvas;


    private Animator anim;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }
    private void Update()
    {
        if(vida <= 0)
        {
            if (canvas != null)
            {
                canvas.SetActive(true);
            
            }
            
        }
    }
    public void RestarVida(int cantidad)
    {
        if (!invencible && vida > 0)
        {
            vida -= cantidad;
            anim.Play("Damage");
            StartCoroutine(Invulnerabilidad());
            StartCoroutine(FrenarVelocidad());
            if (vida == 0)
            {
                GameOver();
            }
        }
    }

    void GameOver()
    {
        Debug.Log("GAME OVER!!");
        Time.timeScale = 0;
    }

    IEnumerator Invulnerabilidad()
    {
        invencible = true;
        yield return new WaitForSeconds(tiempoInvencible);
        invencible = false;
    }

    IEnumerator FrenarVelocidad()
    {
        var velocidadActual = GetComponent<PlayerControler>().playerSpeed;
        GetComponent<PlayerControler>().playerSpeed = 0;
        yield return new WaitForSeconds(tiempoFrenado);
        GetComponent<PlayerControler>().playerSpeed = velocidadActual;
    }
}
