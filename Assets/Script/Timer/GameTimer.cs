using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
    private float elapsedTime = 0f;

    [SerializeField]
    private TextMeshProUGUI timerText;

    private void Awake()
    {
        GameManager.Instance.SetGameTimer(this);
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;
        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }


    public float GetGameOverTime()
    {
        return elapsedTime;
    }
}
