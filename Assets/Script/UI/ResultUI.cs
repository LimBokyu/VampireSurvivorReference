using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public class ResultUI : MonoBehaviour
{
    private int level;
    private int killCount;
    private float time;

    [SerializeField]
    private TextMeshProUGUI timeText;
    [SerializeField]
    private TextMeshProUGUI killCountText;
    [SerializeField]
    private TextMeshProUGUI levelText;

    private void Awake()
    {
        GameManager.Instance.GetResultUI(this);
        gameObject.SetActive(false);
    }

    private void GetResult()
    {
        time = GameManager.Instance.GetGameOverTime();
        killCount = GameManager.Instance.GetKillCount();
        level = GameManager.Instance.GetPlayerLevel();
    }

    public void ShowResult()
    {
        GetResult();
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);

        timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

        killCountText.text = killCount.ToString();
        levelText.text = level.ToString();
    }
}
