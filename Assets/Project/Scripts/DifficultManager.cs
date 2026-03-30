using TMPro;
using UnityEngine;

public class DifficultManager : MonoBehaviour
{
    public int score = 0;
    public float timer = 0f;
    public float interval = 0.1f;

    public TextMeshProUGUI textScore;
    public Movement speed;

    public int difficult = 0; //0 = start, 1 = easy, 2 = medium, 3 = hard

    private void Update()
    {
        //scoreChange
        timer += Time.deltaTime;
        if(timer > interval)
        {
            score += (int)(1 * (speed.speed * 0.1f));
            timer -= interval;
        }

        textScore.text = score.ToString();

        //speedChange
        PlayerSpeedCalculate();

        //difficultChange
        if (score > 3000) difficult = 3;
        else if (score > 500) difficult = 2;
    }

    public void PlayerSpeedCalculate()
    {
        float deltaSpeed = score * 0.04f;
        if (deltaSpeed > 10 && deltaSpeed <= 50) speed.speed = deltaSpeed;
    }
}
