using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPC : MonoBehaviour
{
    Stage stage;
    // Start is called before the first frame update
    void Start()
    {
        stage = FindObjectOfType<Stage>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseDown()
    {
        stage.clicked = 0;
        stage.Wrong();
    }
}
