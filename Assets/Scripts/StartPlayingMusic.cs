using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StartPlayingMusic : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI[] songTexts;
    [SerializeField] private Color whiteColour= Color.white;
    [SerializeField] private Color GreenColour= Color.green;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] playlistSongs;


    void Start()
    {
        audioSource.volume = 0.4f;
    }
    public void SetVolume(float sliderValue)
    {
        audioSource.volume = sliderValue;
    }
    
    int currentSongIndex = 0;

    public void StartPlayinggggg()
    {
        StartCoroutine(PlaySongs());
    }

    public IEnumerator PlaySongs()
    {
        while(currentSongIndex < playlistSongs.Length)
        {
            audioSource.clip = playlistSongs[currentSongIndex];
            audioSource.Play();
            UpdateColour(currentSongIndex);
            yield return new WaitForSeconds(audioSource.clip.length+4f);
            currentSongIndex++;
        }
    }
    private void UpdateColour(int ActiveSongIndex)
    {
        for(int i=0;i<songTexts.Length;i++)
        {
            if(i==ActiveSongIndex)
            {
                songTexts[i].color = GreenColour;
            }
            else
            {
                songTexts[i].color = whiteColour;
            }
        }
    }
}
