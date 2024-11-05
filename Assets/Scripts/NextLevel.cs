using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevel : MonoBehaviour
{
    public string Level;
    public string nextLevel;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StreamWriter f = new StreamWriter("save.txt");
            f.WriteLine(nextLevel);
            f.Close();
            SceneManager.LoadScene(Level);
        }
    }
}
