using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class ResultManager : MonoBehaviour
{
    public TextMeshProUGUI deadValue;
    public TextMeshProUGUI rankValue;
    private Keyboard key;
    private int clickCount = 0;
    private int deadCount;

    private string Rank(int dead)
    {
        string rank;

        if (dead < 0)
        {
            rank = "-";
        }
        else if (dead < 2 )
        {
            rank = "A";
        }
        else if ( dead < 4)
        {
            rank = "B";
        }
        else
        {
            rank = "C";
        }
        return rank;
    }

    private void Awake()
    {
        deadCount = PlayerController.deadCount;
        deadValue.text = "";
        rankValue.text = "";
    }

    private void Update()
    {
        key = Keyboard.current;
        if (key.anyKey.wasPressedThisFrame)
        {
            if (clickCount == 0)
            {
                deadValue.text = deadCount.ToString();
                clickCount++;
            }
            else if (clickCount == 1)
            {
                rankValue.text = Rank(deadCount);
                clickCount++;
            }
        }
    }
}
