using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DestroyEvent : MonoBehaviour
{
    public UnityEvent OnObjectDestroyed;

    void OnDestroy()
    {
        OnObjectDestroyed.Invoke();
    }
}

