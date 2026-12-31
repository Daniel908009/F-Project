using UnityEngine;
using TMPro;
using System.Drawing;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TMP_Text GameOverPointsText;


    private void OnEnable()
    {
        if (PointsScript.Instance != null)
            GameOverPointsText.text = "Points: " + PointsScript.Instance.GetNumberOfPoints();
    }
}
