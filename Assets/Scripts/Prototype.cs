using UnityEngine;

public class Prototype : MonoBehaviour
{
    public int tapCount = 0;
    public void PressLeft()
    {
        tapCount += 1;
        print("Punch Left! " + tapCount);
    }
    public void PressRight()
    {
        tapCount += 1;
        print("Punch Right! " + tapCount);
    }
}