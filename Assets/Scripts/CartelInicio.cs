using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class CartelInicio : MonoBehaviour
{
    [Header("Configuración")]
    public string playerTag = "Player"; 


    public GameObject InformacionIni;

    private bool jugadorCerca = false;

    void Update()
    {
        // Si el jugador está cerca 
        if (jugadorCerca)
        {
                InformacionIni.SetActive(true);
        }
        else
        {
            InformacionIni.SetActive(false);
        }
    }

    // Detecta cuando el jugador ENTRA en la zona del prop
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            jugadorCerca = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            jugadorCerca = false;
        }
    }
}
