using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OptionUI : MonoBehaviour
{

    [SerializeField]
    private SoundType type;

    [SerializeField]
    private Slider slider;

    [SerializeField]
    private Toggle toggle;

    private void OnEnable()
    {
        GetVolume();
    }

    private void GetVolume()
    {
        slider.SetValueWithoutNotify(SoundManager.Instance.ObjectSettingVolume(type));
        toggle.SetIsOnWithoutNotify(SoundManager.Instance.CheckMute(type));
    }
}
