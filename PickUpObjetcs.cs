using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUpObjets : MonoBehaviour
{

    public GameObject ObjectToPickUp;
    public GameObject PickedObjet;
    public Transform interactioZone;



    // Update is called once per frame
    void Update()
    {
        if (ObjectToPickUp != null && ObjectToPickUp.GetComponent<PickeableObjet>().isPickable == true && PickedObjet == null)
        {
            if (Input.GetKeyDown(KeyCode.C))
            {
                PickedObjet = ObjectToPickUp;
                PickedObjet.GetComponent<PickeableObjet>().isPickable = false;
                PickedObjet.transform.SetParent(interactioZone);
                PickedObjet.transform.position = interactioZone.position;
                PickedObjet.GetComponent<Rigidbody>().useGravity = false;
                PickedObjet.GetComponent<Rigidbody>().isKinematic = true;
            }
        }
        else if (PickedObjet != null)
        {
            if (Input.GetKeyDown(KeyCode.C))
            {
                PickedObjet.GetComponent<PickeableObjet>().isPickable = true;
                PickedObjet.transform.SetParent(null);
                PickedObjet.GetComponent<Rigidbody>().useGravity = true;
                PickedObjet.GetComponent<Rigidbody>().isKinematic = false;
                PickedObjet = null;
            }
        }
    }
}

