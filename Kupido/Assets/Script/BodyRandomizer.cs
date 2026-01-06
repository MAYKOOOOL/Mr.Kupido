using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BodyRandomizer : MonoBehaviour
{
    Stage stage;

    public List<Sprite> faceSprite = new List<Sprite>();
    public List<Sprite> bodySprite = new List<Sprite>();
    public List<Sprite> headSprite = new List<Sprite>();
    public List<Sprite> hairSprite = new List<Sprite>();
    public List<Sprite> legSprite = new List<Sprite>();

    public SpriteRenderer face;
    public SpriteRenderer body;
    public SpriteRenderer head;
    public SpriteRenderer hair;
    public SpriteRenderer leg;

    void Start()
    {
        stage = FindObjectOfType<Stage>();

        face.sprite = faceSprite[Random.Range(0, faceSprite.Count)];
        body.sprite = bodySprite[Random.Range(0, bodySprite.Count)];
        head.sprite = headSprite[Random.Range(0, headSprite.Count)];
        hair.sprite = hairSprite[Random.Range(0, hairSprite.Count)];
        leg.sprite = legSprite[Random.Range(0, legSprite.Count)];
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
