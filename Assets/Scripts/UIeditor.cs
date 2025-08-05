using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIeditor : MonoBehaviour
{
    public GameObject panel;
    public Slider SoundSlider;
    public Slider MusicSlider;
    AudioManager am;

    [SerializeField] Sprite soundOff;
    [SerializeField] Sprite soundOn;
    [SerializeField] Sprite MusicOn;
    [SerializeField] Sprite MusicOff;
    // Start is called before the first frame update
    void Start()
    {   
        
        SoundSlider.onValueChanged.AddListener(delegate {ValueSoundEffectChange(); });
        MusicSlider.onValueChanged.AddListener(delegate {ValueMusicChange(); });
        am = GameObject.Find("AudioManager").GetComponent<AudioManager>();  
        am.SoundEffectVolume = SoundSlider.value;
        am.MusicVolume = MusicSlider.value;
    }
    

    public void SoundButton(){
        if (GameObject.Find("SoundButton").GetComponent<Image>().sprite == soundOn)
        {
            GameObject.Find("SoundButton").GetComponent<Image>().sprite = soundOff;
            
        }
        else
        {
            GameObject.Find("SoundButton").GetComponent<Image>().sprite = soundOn;
        }
        am.MuteSoundEffect();
        
    }
    public void MusicButton(){
        if (GameObject.Find("MusicButton").GetComponent<Image>().sprite == MusicOn)
        {
            GameObject.Find("MusicButton").GetComponent<Image>().sprite = MusicOff;
        }
        else
        {
            GameObject.Find("MusicButton").GetComponent<Image>().sprite = MusicOn;
        }
        am.MuteSoundMusic();
    }

    public void PanelVisibility(){
        panel.SetActive(!panel.activeSelf);
    }

    public void ValueMusicChange()
    {
        am.MusicVolume = MusicSlider.value;
    }
    public void ValueSoundEffectChange()
    {
        am.SoundEffectVolume = SoundSlider.value;
    }
    public void ScreenChange()
    {
        SceneManager.LoadScene(1);

    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
 