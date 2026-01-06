using System.Collections.Generic;
using UnityEngine;

public class NumberGenerator : MonoBehaviour
{
    public List<int> target0 = new List<int>();
    public List<int> target1 = new List<int>();
    public List<int> target2 = new List<int>();
    public List<int> target3 = new List<int>();
    public List<int> target4 = new List<int>();
    public List<int> target5 = new List<int>();

    public void pass0(int faceNum, int bodyNum, int headNum, int hairNum, int legNum)
    {
        target0.Add(faceNum);
        target0.Add(bodyNum);
        target0.Add(headNum);
        target0.Add(hairNum);
        target0.Add(legNum);
    }

    public void pass1(int faceNum, int bodyNum, int headNum, int hairNum, int legNum)
    {
        target1.Add(faceNum);
        target1.Add(bodyNum);
        target1.Add(headNum);
        target1.Add(hairNum);
        target1.Add(legNum);
    }

    public void pass2(int faceNum, int bodyNum, int headNum, int hairNum, int legNum)
    {
        target2.Add(faceNum);
        target2.Add(bodyNum);
        target2.Add(headNum);
        target2.Add(hairNum);
        target2.Add(legNum);
    }

    public void pass3(int faceNum, int bodyNum, int headNum, int hairNum, int legNum)
    {
        target3.Add(faceNum);
        target3.Add(bodyNum);
        target3.Add(headNum);
        target3.Add(hairNum);
        target3.Add(legNum);
    }

    public void pass4(int faceNum, int bodyNum, int headNum, int hairNum, int legNum)
    {
        target4.Add(faceNum);
        target4.Add(bodyNum);
        target4.Add(headNum);
        target4.Add(hairNum);
        target4.Add(legNum);
    }

    public void pass5(int faceNum, int bodyNum, int headNum, int hairNum, int legNum)
    {
        target5.Add(faceNum);
        target5.Add(bodyNum);
        target5.Add(headNum);
        target5.Add(hairNum);
        target5.Add(legNum);
    }
}
