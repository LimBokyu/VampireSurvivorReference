using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public enum SoundType { sfx, bgm }
public class SoundManager : MonoBehaviour
{
    [SerializeField]
    private AudioSource sfxSource;
    [SerializeField]
    private AudioSource bgmSource;

    [SerializeField]
    private AudioClip titleBGM;

    [SerializeField]
    private AudioClip gameBGM;

    private bool isMutedBGM = false;
    private bool isMutedSFX = false;

    [SerializeField]
    private float sfxVolume;

    [SerializeField]
    private float bgmVolume;

    [SerializeField]
    private AudioMixer audioMixer;

    static private SoundManager instance;

    static public SoundManager Instance
    {
        get
        {
            if (instance == null)
                return null;
            return instance;
        }
    }

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            GetPlayerPrefs();
        }
        else
        {
            Destroy(this);
            return;
        }
    }

    public void GetPlayerPrefs()
    {
        sfxVolume = PlayerPrefs.GetFloat("sfxVolume", 1f);
        bgmVolume = PlayerPrefs.GetFloat("bgmVolume", 1f);
        bool sfxmute = PlayerPrefs.GetInt("sfxMute", 0) == 0 ? false : true;
        bool bgmmute = PlayerPrefs.GetInt("bgmMute",0) == 0 ? false : true;
        isMutedBGM = bgmmute;
        isMutedSFX = sfxmute;
    }

    private void Start()
    {
        SettingPlayerPrefs();
        ChangeBGM(titleBGM);
    }

    private void SettingPlayerPrefs()
    {
        SetBGMMuted(isMutedBGM);
        SetSFXMuted(isMutedSFX);
    }

    public void SavePlayerPrefs()
    {
        PlayerPrefs.SetFloat("sfxVolume", sfxVolume);
        PlayerPrefs.SetFloat("bgmVolume", bgmVolume);

        int sfxmute = isMutedSFX ? 1 : 0;
        int bgmmute = isMutedBGM ? 1 : 0;
        PlayerPrefs.SetInt("sfxMute", sfxmute);
        PlayerPrefs.SetInt("bgmMute", bgmmute);
        PlayerPrefs.Save();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        switch (scene.name)
        {
            case "TitleScene":
                ChangeBGM(titleBGM);
                break;
            case "GameScene":
                ChangeBGM(gameBGM);
                break;
        }

    }

    public void SetSFXMuted(bool value)
    {
        isMutedSFX = value;

        float volume = isMutedSFX ? 0f : sfxVolume;
        float db = volume <= 0.0001f ? -80f : Mathf.Log10(volume) * 20f;

        audioMixer.SetFloat("SFXVolume", db);
    }

    public void SetBGMMuted(bool value)
    {
        isMutedBGM = value;

        float volume = isMutedBGM ? 0f : bgmVolume;
        float db = volume <= 0.0001f ? -80f : Mathf.Log10(volume) * 20f;

        audioMixer.SetFloat("BGMVolume", db);
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = volume;

        float db = volume <= 0.0001f ? -80f : Mathf.Log10(volume) * 20f;

        if (isMutedSFX)
            db = -80f;

        audioMixer.SetFloat("SFXVolume", db);
    }

    public void SetBGMVolume(float volume)
    {
        bgmVolume = volume;

        float db = volume <= 0.0001f ? -80f : Mathf.Log10(volume) * 20f;

        if (isMutedBGM)
            db = -80f;

        audioMixer.SetFloat("BGMVolume", db);
    }

    public void ChangeBGM(AudioClip clip)
    {
        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }

    public float ObjectSettingVolume(SoundType type)
    {
        float returnVolume;

        switch (type)
        {
            case SoundType.bgm:
                returnVolume = bgmVolume;
                break;
            case SoundType.sfx:
                returnVolume = sfxVolume;
                break;
            default:
                returnVolume = 0f;
                break;
        }

        return returnVolume;
    }

    public bool CheckMute(SoundType type)
    {
        switch (type)
        {
            case SoundType.bgm:
                return isMutedBGM;
            case SoundType.sfx:
                return isMutedSFX;
            default:
                break;
        }

        return false;
    }

    private void OnApplicationQuit()
    {
        SavePlayerPrefs();
    }
}
