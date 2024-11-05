using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public bool Continue = false;
    public bool Startm = false;
    public bool Settings = false;
    public bool Quit = false;
    public bool Return = false;
    public Color nohover;
    public Color hover;
    public bool quit = true;
    string level;
    int quality;

    TextMesh textmesh;

    void Start()
    {
        if (File.Exists("settings.txt"))
        {
            StreamReader f = new StreamReader("settings.txt");
            quality = int.Parse(f.ReadLine());
            QualitySettings.SetQualityLevel(quality, true);
            f.Close();
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        textmesh = GetComponent<TextMesh>();
        textmesh.color = nohover;
    }

    private void OnMouseEnter()
    {
        textmesh.color = hover;
    }
    
    private void OnMouseExit()
    {
        textmesh.color = nohover;
    }

    private void OnMouseDown()
    {
        if (Continue == true)
        {
            if (File.Exists("save.txt"))
            {
                StreamReader f = new StreamReader("save.txt");
                level = f.ReadLine();
                f.Close();
            }
            else
                level = "Level 1";
            SceneManager.LoadScene(level);
        }
        if (Startm == true)
        {
            StreamWriter f = new StreamWriter("save.txt");
            level = "Level 1";
            f.WriteLine(level);
            f.Close();
            SceneManager.LoadScene(level);
        }
        if (Settings == true)
            SceneManager.LoadScene("Settings");
        if (Quit == true)
            Application.Quit();
        if (Return == true)
            SceneManager.LoadScene("Main menu");
    }
}
