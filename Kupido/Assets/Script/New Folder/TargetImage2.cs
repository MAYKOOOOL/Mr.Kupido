using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TargetImage2 : MonoBehaviour
{
    public List<Sprite> faceSprites = new List<Sprite>();
    public List<Sprite> bodySprites = new List<Sprite>();
    public List<Sprite> headSprites = new List<Sprite>();
    public List<Sprite> hairSprites = new List<Sprite>();
    public List<Sprite> legSprites = new List<Sprite>();

    public Image faceUI;
    public Image bodyUI;
    public Image headUI;
    public Image hairUI;
    public Image legUI;

    public int faceNum;
    public int bodyNum;
    public int headNum;
    public int hairNum;
    public int legNum;

    NumberGenerator numberGenerator;
    void Start()
    {
        numberGenerator = FindObjectOfType<NumberGenerator>();

        faceNum = Random.Range(0, faceSprites.Count);
        bodyNum = Random.Range(0, bodySprites.Count);
        headNum = Random.Range(0, headSprites.Count);
        hairNum = Random.Range(0, hairSprites.Count);
        legNum = Random.Range(0, legSprites.Count);

        faceUI.sprite = faceSprites[faceNum];
        bodyUI.sprite = bodySprites[bodyNum];
        headUI.sprite = headSprites[headNum];
        hairUI.sprite = hairSprites[hairNum];
        legUI.sprite = legSprites[legNum];

        numberGenerator.pass2 (faceNum, bodyNum, headNum, hairNum, legNum);
    }

}
