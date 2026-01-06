
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Path : MonoBehaviour
{
    Stage stage;
    public Target target;

    public bool stun = false;

    public float speed = 0f;
    public float actionTimer = 0f;
    public float actionDuration = 0f;
    public int currentAction = 0;

    public Transform endLocation;

    void Start()
    {
        stage = FindObjectOfType<Stage>();
        target = GetComponent<Target>();
        SetNewAction();

    }

    void Update()
    {
        if (!stun)
        {
            actionTimer += Time.deltaTime;
        }
        

        if (actionTimer >= actionDuration)
        {
            SetNewAction();
        }

        PerformAction();
    }

    void SetNewAction()
    {
        actionTimer = 0f;
        currentAction = Random.Range(1, 4);
        actionDuration = Random.Range(3f, 9f);
    }

    void PerformAction()
    {
        switch (currentAction)
        {
            case 1:
                Walk();
                break;
            case 2:
                Run();
                break;
            case 3:
                Stop();
                break;
        }
    }

    void Walk()
    {
        GoTo(1f);
    }

    void Run()
    {
        GoTo(4f);
    }

    public void Stop()
    {
        GoTo(0f);
    }

    void GoTo(float speed)
    {
        Vector3 direction = (endLocation.position - transform.position).normalized;
        transform.position += direction * speed * Time.deltaTime;

        if (Vector3.Distance(transform.position, endLocation.position) < 0.1f && gameObject.tag == "NPC")
        {
            Destroy(gameObject);
        }
        if (Vector3.Distance(transform.position, endLocation.position) < 0.1f && gameObject.tag == "Target")
        {
            target.SpawnAgain();
        }
    }

    public void GoLeft()
    {
        if (transform.localScale.x > 0)
        {
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
    }

    public void GoRight()
    {
        if (transform.localScale.x < 0)
        {
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
    }
}
