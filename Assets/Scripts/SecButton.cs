using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecButton : MonoBehaviour
{
    public GameObject gameobj;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            gameobj.GetComponent<BoxCollider>().enabled = false;
    }
}
