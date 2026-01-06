using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
    Stage stage;
    Path path;

    public bool isClicked = false;
    public bool spawn = false;
    public float spawnTimer = 0f; // Timer for respawn
    public float clickedTimer = 0f; // Timer for isClicked
    public GameObject particle;
    public bool correct = false;
    private bool isParticleActive = false;

    void Start()
    {
        stage = FindObjectOfType<Stage>();
        path = GetComponent<Path>();
    }

    void Update()
    {
        HandleSpawnTimer();
        HandleClickedTimer();
        SetCorrect();
    }

    // Handles the timer for respawning the target
    void HandleSpawnTimer()
    {
        if (spawn)
        {
            spawnTimer += Time.deltaTime;

            if (spawnTimer >= 5f)
            {
                Respawn();
            }
        }
    }

    // Handles the timer for the isClicked state
    void HandleClickedTimer()
    {
        if (isParticleActive)
        {
            clickedTimer += Time.deltaTime;

            if (clickedTimer >= 10f)
            {
                particle.SetActive(false);
                isParticleActive = false;
                isClicked = false;
                path.stun = false;
                clickedTimer = 0f; // Reset clicked timer
            }
        }
    }

    public void SpawnAgain()
    {
        spawn = true;
    }

    void Respawn()
    {
        bool isSpawnedLeft = Random.Range(0, 2) == 0;
        Transform spawnLocation;

        if (isSpawnedLeft)
        {
            spawnLocation = stage.spawnLeftLocation[Random.Range(0, stage.spawnLeftLocation.Count)];
            path.endLocation = stage.spawnRightLocation[Random.Range(0, stage.spawnRightLocation.Count)];

            path.GoRight();
        }
        else
        {
            spawnLocation = stage.spawnRightLocation[Random.Range(0, stage.spawnRightLocation.Count)];
            path.endLocation = stage.spawnLeftLocation[Random.Range(0, stage.spawnLeftLocation.Count)];

            path.GoLeft();
        }

        transform.position = spawnLocation.position;
        spawn = false;
        spawnTimer = 0f; // Reset spawn timer
    }

    void OnMouseDown()
    {
        if (!isClicked && !correct)
        {
            particle.SetActive(true);
            isClicked = true;
            isParticleActive = true;
            path.stun = true;
            stage.clicked += 1;
            clickedTimer = 0f; // Reset clicked timer when clicked
        }
    }

    public void Wrong()
    {
        // Disable particle effect and stun when wrong method is called
        particle.SetActive(false);
        isParticleActive = false;
        isClicked = false;
        path.stun = false;
        stage.clicked = 0;
        clickedTimer = 0f;
    }

    void SetCorrect()
    {
        // When correct is true, disable all 2D colliders and destroy the object if it respawns
        if (correct)
        {
            particle.SetActive(true);
            // Disable all 2D colliders
            Collider2D[] colliders = GetComponents<Collider2D>();
            foreach (Collider2D collider in colliders)
            {
                collider.enabled = false;
            }

            if(spawn == true)
            {
                gameObject.SetActive(false);
            }
            
        }
    }
}
