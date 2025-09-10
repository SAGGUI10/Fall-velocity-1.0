using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickeableObjet : MonoBehaviour
{

    public bool isPickable = true;
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "PlayerInteractionZone")
        {
            other.GetComponentInParent<PickUpObjets>().ObjectToPickUp = this.gameObject;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "PlayerInteractionZone")
        {
            other.GetComponentInParent<PickUpObjets>().ObjectToPickUp = null;
        }
    }
}

