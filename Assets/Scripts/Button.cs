using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Button : MonoBehaviour
{
    public static int n;
    public GameObject[] g = new GameObject[n];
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
            foreach(GameObject gameObject in g)
            {
                if (gameObject.activeSelf)
                    gameObject.SetActive(false);
                else
                    gameObject.SetActive(true);
            }
    }
}
