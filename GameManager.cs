using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour


{
    // Singleton pattern: Un GameManager estático accesible desde cualquier parte del código
    public static GameManager instance;

    private int score = 0;

    void Awake()
    {
        // Asegura que solo haya una instancia del GameManager en la escena
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log("Puntaje actual: " + score);
        // Aquí podrías agregar más lógica, como actualizar la interfaz de usuario, mostrar efectos, etc.
    }

    // Puedes agregar más métodos aquí para manejar otras características globales del juego
}




