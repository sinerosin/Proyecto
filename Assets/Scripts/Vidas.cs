using UnityEngine;
using UnityEngine.UI;

public class Vidas : MonoBehaviour
{
    public GameObject vida1;
    public GameObject vida2;
    public GameObject vida3;

    public Image panelBrillo;

    public void Start() {
        float brilloGuardado = PlayerPrefs.GetFloat("brillo", 0.5f);
        Color c = panelBrillo.color;
        panelBrillo.color = new Color(c.r, c.g, c.b, brilloGuardado);
    }
    public void actualizaVida(int vidaActual)
    {
        if (vidaActual > 2)
        {
            vida1.SetActive(true);
            vida2.SetActive(true);
            vida3.SetActive(true);
        }
        else if (vidaActual > 1)
        {
            vida1.SetActive(true);
            vida2.SetActive(true);
            vida3.SetActive(false);
        }
        else
        {
            vida1.SetActive(true);
            vida2.SetActive(false);
            vida3.SetActive(false);
        }
    }
}
