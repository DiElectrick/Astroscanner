using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class Track
{
    public AudioClip clip;
    public string displayName;
}

public class MusicPlayer : MonoBehaviour
{
    [SerializeField] List<Track> tracks = new();
    [SerializeField] AudioSource audioSource;
    [SerializeField] Slider volumeSlider;
    [SerializeField] Button nextButton;
    [SerializeField] Button pauseButton;
    [SerializeField] Button playButton;
    [SerializeField] TextMeshProUGUI trackNameText;

    int currentTrackIndex = 0;

    void Start()
    {
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        nextButton.onClick.AddListener(NextTrack);
        pauseButton.onClick.AddListener(Pause);
        playButton.onClick.AddListener(Play);

        volumeSlider.value = 0.75f;
        audioSource.volume = 0.03f;

        if (tracks.Count > 0)
        {
            Play();
            UpdateTrackName();
        }
    }

    void Update()
    {
        if (!audioSource.isPlaying && audioSource.time == 0 && tracks.Count > 0)
            NextTrack();
    }

    void OnVolumeChanged(float value)
    {
        audioSource.volume = value * 0.04f;
    }


    void NextTrack()
    {
        currentTrackIndex = (currentTrackIndex + 1) % tracks.Count;
        PlayCurrentTrack();
        UpdateTrackName();
    }

    void Play()
    {
        if (tracks.Count > 0 && !audioSource.isPlaying)
        {
            if (audioSource.time > 0)
                audioSource.UnPause();
            else
                PlayCurrentTrack();
        }
    }

    void Pause()
    {
        audioSource.Pause();
    }

    void PlayCurrentTrack()
    {
        audioSource.clip = tracks[currentTrackIndex].clip;
        audioSource.Play();
    }

    void UpdateTrackName()
    {
        trackNameText.text = tracks[currentTrackIndex].displayName;
    }
}