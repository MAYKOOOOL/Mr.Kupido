
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class Stage : MonoBehaviour
{
    public List<Transform> spawnLeftLocation = new List<Transform>();
    public List<Transform> spawnRightLocation = new List<Transform>();
    public List<GameObject> match1 = new List<GameObject>();
    public GameObject boyPrefab;
    public GameObject boyTargetPrefab;
    public GameObject girlPrefab;
    public GameObject girlTargetPrefab;

    Path path;

    bool first = false;
    bool second = false;
    public int targetNeeded = 0;
    public int stageLevel = 0;

    public TextMeshProUGUI text;
    public float spawnTimer = 0f;
    public float targetTimer = 0f;
    public float gameTimer = 120f;
    public float oras = 0f;
    public Transform endLocation;

    public GameObject check1;
    public GameObject check2;
    public GameObject check3;

    public int clicked = 0;
    int currentTargetNum = 0;
    int paired = 0;

    public GameObject winscreen;
    public GameObject losescreen;
    public GameObject couple;
    public GameObject button;

    public TextMeshProUGUI timeText;
    public TextMeshProUGUI highscoreTimeText;

    private float completionTime = 0f;
    private const string HighscoreKey = "HighscoreTime";

    public Wrong wrong;
    void Start()
    {
        Time.timeScale = 1;
        path = FindObjectOfType<Path>();
        LoadHighscore();
    }



    void Spawn()
    {

        bool isSpawnedOnLeft = Random.Range(0, 2) == 0;

        Transform spawnLocation;

        if (isSpawnedOnLeft)
        {
            spawnLocation = spawnLeftLocation[Random.Range(0, spawnLeftLocation.Count)];
        }
        else
        {
            spawnLocation = spawnRightLocation[Random.Range(0, spawnRightLocation.Count)];
        }

        GameObject spawnedObject = null;

        if (Random.Range(0, 2) == 0)
        {
            spawnedObject = Instantiate(boyPrefab, spawnLocation.position, Quaternion.identity);
        }
        else
        {
            spawnedObject = Instantiate(girlPrefab, spawnLocation.position, Quaternion.identity);
        }

        Path pathScript = spawnedObject.GetComponent<Path>();

        if (isSpawnedOnLeft)
        {
            pathScript.endLocation = spawnRightLocation[Random.Range(0, spawnRightLocation.Count)];
        }
        else
        {
            pathScript.endLocation = spawnLeftLocation[Random.Range(0, spawnLeftLocation.Count)];
            pathScript.GoLeft();
        }
    }

    void TargetSpawn()
    {
        bool isSpawnedOnLeft = Random.Range(0, 2) == 0;
        Transform spawnLocation;

        if (isSpawnedOnLeft)
        {
            spawnLocation = spawnLeftLocation[Random.Range(0, spawnLeftLocation.Count)];
        }
        else
        {
            spawnLocation = spawnRightLocation[Random.Range(0, spawnRightLocation.Count)];
        }

        GameObject spawnedObject = null;

        if (currentTargetNum % 2 == 0)
        {
            spawnedObject = Instantiate(boyTargetPrefab, spawnLocation.position, Quaternion.identity);
        }
        else
        {
            spawnedObject = Instantiate(girlTargetPrefab, spawnLocation.position, Quaternion.identity);
        }

        TargetRandomizer targetRandomizer = spawnedObject.GetComponent<TargetRandomizer>();

        if (targetRandomizer != null)
        {
            targetRandomizer.targetNum = currentTargetNum;

            currentTargetNum = (currentTargetNum + 1) % 6;
        }

        Path pathScript = spawnedObject.GetComponent<Path>();

        if (isSpawnedOnLeft)
        {
            pathScript.endLocation = spawnRightLocation[Random.Range(0, spawnRightLocation.Count)];
        }
        else
        {
            pathScript.endLocation = spawnLeftLocation[Random.Range(0, spawnLeftLocation.Count)];
            pathScript.GoLeft();
        }

        match1.Add(spawnedObject);
    }

  
    void Update()
    {
        if (paired == 3) // Game Win Condition
        {
            check3.SetActive(true);
            winscreen.SetActive(true);
            button.SetActive(false);
            couple.SetActive(true);
            PositionCouple();
            Time.timeScale = 0;
            if (completionTime == 0f) // Record the first time the game is won
            {
                completionTime = 120f - gameTimer; // Calculate completion time
                CheckHighscore();
                DisplayResults();
            }
        }

        gameTimer -= Time.deltaTime;
        text.text = gameTimer.ToString("F0");


        if (gameTimer <= 0)
        {
            Debug.Log("Game Over");
            couple.SetActive(true);
            button.SetActive(false);
            PositionCouple();
            losescreen.SetActive(true);
            Time.timeScale = 0;
        }


        //npc spawner
        //spawnTimer += Time.deltaTime;
        //if (spawnTimer >= 1f)
        //{
        //    Spawn();
        //    spawnTimer = 0f;
        //}

        //target spawner
        targetTimer += Time.deltaTime;
        if (targetTimer >= Random.Range(2f, 5f) && targetNeeded >= 0)
        {
            TargetSpawn();
            targetTimer = 0f;
            targetNeeded--;
        }

        if(clicked >= 2)
        {
            CheckMatchPairs();
            clicked = 0;
        }
        

    }

    void CheckMatchPairs()
    {
        if (IsClicked(match1[0]) && IsClicked(match1[1]))
        {
            Debug.Log("Pair 1 (match1[0] and match1[1]) clicked!");
            paired += 1;
            ActivatePairEffect(1);
        }
        else if (IsClicked(match1[2]) && IsClicked(match1[3]))
        {
            paired += 1;
            Debug.Log("Pair 2 (match1[2] and match1[3]) clicked!");
            ActivatePairEffect(2);
        }
        else if (IsClicked(match1[4]) && IsClicked(match1[5]))
        {
            paired += 1;
            Debug.Log("Pair 3 (match1[4] and match1[5]) clicked!");
            ActivatePairEffect(3);
        }
        else
        {
            wrong.wrong();
            Wrong();
            clicked = 0;
        }
    }

    public void Wrong()
    {

        foreach (GameObject obj in match1)
        {
            Target targetScript = obj.GetComponent<Target>();
            if (targetScript != null && targetScript.isClicked)
            {
                targetScript.Wrong(); // Call the Wrong method
            }
        }
    }

    bool IsClicked(GameObject obj)
    {
        Target targetScript = obj.GetComponent<Target>();
        return targetScript != null && targetScript.isClicked;
    }

    // Example of a method to activate effects for a pair
    void ActivatePairEffect(int pairNumber)
    {
        if (pairNumber == 1)
        {
            check1.SetActive(true);
            SetCorrect(match1[0]);
            SetCorrect(match1[1]);
        }

        if (pairNumber == 2)
        {
            check2.SetActive(true);
            SetCorrect(match1[2]);
            SetCorrect(match1[3]);
        }

        if (pairNumber == 3)
        {
            check3.SetActive(true);
            SetCorrect(match1[4]);
            SetCorrect(match1[5]);
        }
    }

    void SetCorrect(GameObject obj)
    {
        Target targetScript = obj.GetComponent<Target>();
        if (targetScript != null)
        {
            targetScript.correct = true;
            targetScript.particle.SetActive(true);
        }
    }


    void GoTo(float speed)
    {
        Vector3 direction = (endLocation.position - transform.position).normalized;
        transform.position += direction * speed * Time.deltaTime;
    }

    void PositionCouple()
    {
        couple.GetComponent<RectTransform>().anchoredPosition = new Vector2(-400, couple.GetComponent<RectTransform>().anchoredPosition.y);
    }

    void CheckHighscore()
    {
        float highscore = PlayerPrefs.GetFloat(HighscoreKey, float.MaxValue);

        if (completionTime < highscore) // Check if the current time is a new high score
        {
            PlayerPrefs.SetFloat(HighscoreKey, completionTime);
            PlayerPrefs.Save();
            Debug.Log("New: " + completionTime);
        }
    }

    void LoadHighscore()
    {
        float highscore = PlayerPrefs.GetFloat(HighscoreKey, float.MaxValue);
        highscoreTimeText.text = (highscore < float.MaxValue) ? highscore.ToString("F2") + "s" : "None";
    }

    void DisplayResults()
    {
        timeText.text = completionTime.ToString("F2") + "s";
        highscoreTimeText.text = PlayerPrefs.GetFloat(HighscoreKey).ToString("F2") + "s";
    }
}
