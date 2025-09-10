using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementEnemy : MonoBehaviour

{
    public float rutina;
    public float cronometro;
    public Animator anim;
    public Quaternion angulo;
    public float grado;

    public GameObject target;
    public GameObject limite;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        target = GameObject.Find("Astronaut");
        limite = GameObject.FindWithTag("Pared");
    }


    private void Comportamiento_enemigo()
    {   
        if (limite != null && Vector3.Distance(transform.position, limite.transform.position) > 3)
        {

            if (Vector3.Distance(transform.position, target.transform.position)> 2)
            {
            

                anim.SetBool("run",false);
                cronometro += 1 * Time.deltaTime;
                if (cronometro >= 2)
                {
                    rutina = Random.Range(0,2);
                    cronometro = 0;
                }
                switch (rutina)
                {
                    case 0:
                    anim.SetBool("walk",false);
                    break;

                    case 1:
                    grado = Random.Range(0, 360);
                    angulo = Quaternion.Euler(0, grado, 0);
                    rutina++;
                    break;

                    case 2:
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, angulo, 4f);
                    transform.Translate(Vector3.forward * 1 * Time.deltaTime);
                    anim.SetBool("walk", true);
                    break;
            
                }
            } 
            else
            {
                var lookpos = target.transform.position - transform.position;
                lookpos.y = 0;
                var rotation = Quaternion.LookRotation(lookpos);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, rotation, 3);
                anim.SetBool("walk", false);

                anim.SetBool("run", true);
                transform.Translate(Vector3.forward * 2 * Time.deltaTime);
            }
        }
        else
        {
            anim.SetBool("walk",false);
            anim.SetBool("run", false);

            transform.Rotate(0,180,0);

            transform.Translate(Vector3.forward * 0.2f);
            cronometro = 0;
        }

    }
    void Update()
    {
        Comportamiento_enemigo();
    }
}