using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class ControleDeÀudio : MonoBehaviour

{
    public int Volume;
    public int VolumeMaxSFX;
    public bool musica;

    public Slider volumeSlider;
    public Slider volumesSFXSlider;
    public Toggle ToggleMusica;
    public TMP_Text textoMusica;


    void Start()
    {
        musica = ToggleMusica.isOn;
        Volume = (int) volumeSlider.value;
        VolumeMaxSFX = (int) volumesSFXSlider.value;
    }
    
    void Update()
    {
        musica = ToggleMusica.isOn;
        Volume = (int) volumeSlider.value;
        VolumeMaxSFX = (int) volumesSFXSlider.value;
        
        if (musica)
        {
            textoMusica.text = "ligado";
            textoMusica.color = Color.green;
        }
        else
        {
            textoMusica.text = "Desligado";
            textoMusica.color = Color.red;
        }
    }
}
