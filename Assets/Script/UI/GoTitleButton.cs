using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoTitleButton : MonoBehaviour
{
    public void OnClicked()
    {
        GameManager.Instance.BackToTitleButtonClicked();
    }
}
