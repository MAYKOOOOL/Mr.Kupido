using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetRandomizer : MonoBehaviour
{
    public int targetNum = 0;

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

    private NumberGenerator numberGenerator;

    void Start()
    {
        numberGenerator = FindObjectOfType<NumberGenerator>();

        // Find the corresponding number set based on targetNum and assign the sprites
        switch (targetNum)
        {
            case 0:
                AssignSprites(numberGenerator.target0);
                break;
            case 1:
                AssignSprites(numberGenerator.target1);
                break;
            case 2:
                AssignSprites(numberGenerator.target2);
                break;
            case 3:
                AssignSprites(numberGenerator.target3);
                break;
            case 4:
                AssignSprites(numberGenerator.target4);
                break;
            case 5:
                AssignSprites(numberGenerator.target5);
                break;
            default:
                Debug.LogError("Invalid targetNum");
                break;
        }
    }

    // Assign sprites based on the list of numbers
    void AssignSprites(List<int> targetList)
    {
        int faceNum = targetList[0];
        int bodyNum = targetList[1];
        int headNum = targetList[2];
        int hairNum = targetList[3];
        int legNum = targetList[4];

        // Assign the appropriate sprites based on the numbers
        face.sprite = faceSprite[faceNum];
        body.sprite = bodySprite[bodyNum];
        head.sprite = headSprite[headNum];
        hair.sprite = hairSprite[hairNum];
        leg.sprite = legSprite[legNum];
    }
}
