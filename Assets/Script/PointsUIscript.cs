using TMPro;
using UnityEngine;

public class PointsUI : MonoBehaviour
{
    public TextMeshProUGUI pointsText;

    void Update()
    {
        pointsText.text = "Points: " + EnemyTarget.enemiesKilled;
    }
}