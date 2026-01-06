using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Instruction : MonoBehaviour
{
    public Sprite[] pages;
    public Image frame;

    private int current = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void NextPages()
    {
        if (pages.Length == 0) return;
        {
            current = (current + 1) % pages.Length;
            frame.sprite = pages[current];
        }
    }

    public void PrevPages()
    {
        if (pages.Length == 0) return;
        {
            current = (current - 1 + pages.Length) % pages.Length;
            frame.sprite = pages[current];
        }
    }
}
