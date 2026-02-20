using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    public CarMovement carmovement;
    public TextMeshProUGUI score;
    void Update()
    {
        score.text = carmovement.Score.ToString();
    }
}
