using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Options : MonoBehaviour
{
    public static Options Instance;

    public Slider sliderVol;
    public float sliderValueVol;
    public Image imagenMute;
    public Image imagenVol;

    public Slider sliderBri;
    public float sliderValueBri;
    public Image panelBrillo;

    public Toggle toggle;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this; 
        }
        else
        {
            Destroy(this); 
        }
    }

    void Start()
    {
        sliderVol.value = PlayerPrefs.GetFloat("volumenAudio", 0.5f);
        AudioListener.volume =sliderVol.value;
        checkMuted();
        sliderBri.value = PlayerPrefs.GetFloat("brillo", 0.5f);
        panelBrillo.color = new Color(panelBrillo.color.r, panelBrillo.color.g, panelBrillo.color.b, sliderBri.value);
        if (Screen.fullScreen)
        {
            toggle.isOn = true;
        }
        else
        {
            toggle.isOn = false;
        }
    }

    public void ChangeSlider(float value)
    {
        sliderValueVol= value;
        PlayerPrefs.SetFloat("volumenAudio", sliderValueVol);
        AudioListener.volume=1-sliderVol.value;
        if (Musica.instancia != null)
        {
            Musica.instancia.ActualizarVolumen(sliderValueVol);
        }
        checkMuted();
    }
    public void checkMuted()
    {
        if (sliderValueVol == 1)
        {
            imagenMute.enabled = true;
            imagenVol.enabled = false;
        }
        else
        {
            imagenMute.enabled = false;
            imagenVol.enabled = true;
        }
    }
    public void ChangeSliderBri(float value)
    {
       
        sliderValueBri = value;
        PlayerPrefs.SetFloat("brillo", sliderValueBri);
        panelBrillo.color = new Color(panelBrillo.color.r, panelBrillo.color.g, panelBrillo.color.b, sliderBri.value);
    }
    public void fullScreen(bool myScreen)
    {
        Screen.fullScreen = myScreen;
    }
    public void regresar()
    {
        SceneManager.LoadScene("MenuScene");
    }

}
