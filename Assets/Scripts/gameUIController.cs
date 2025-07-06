using UnityEngine;
using TMPro;

public class gameUIController : MonoBehaviour
{
    public TextMeshProUGUI fromGoalText;
    public TextMeshProUGUI deadCountText;
    int textFromGoal;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        deadCountText.text = PlayerController.deadCount.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        textFromGoal = (int)PlayerController.fromGoal;
        fromGoalText.text =textFromGoal + "m";
    }
}
