using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class couple : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Animation coup = gameObject.GetComponent<Animation>();
        Animator coupl = gameObject.GetComponent<Animator>();
        coup.enabled = false;
        coupl.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnMouseOver()
    {
        Animation coup = gameObject.GetComponent<Animation>();
        Animator coupl = gameObject.GetComponent<Animator>();
        coup.enabled = true;
        coupl.enabled = true;

        Debug.Log("wow");
    }
    private void OnMouseExit()
    {
        Animation coup = gameObject.GetComponent<Animation>();
        Animator coupl = gameObject.GetComponent<Animator>();
        coup.enabled = false;
        coupl.enabled = false;
    }
    private void OnMouseDown()
    {
        Debug.Log("lopit");
    }
}
