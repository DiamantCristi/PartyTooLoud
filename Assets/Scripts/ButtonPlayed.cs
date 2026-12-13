using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonPlayed : MonoBehaviour
{
    [SerializeField] private Button playButton;
    public bool isGameStarted = false;


    public void PlayOnce()
    {
        playButton.gameObject.SetActive(false);
        isGameStarted = true;
    }

}


