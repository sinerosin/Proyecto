using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class CartelCP1 : MonoBehaviour
{
    [Header("Configuración")]
    public string playerTag = "Player"; 


    public GameObject InformacionCP1;

    private bool jugadorCerca = false;

    void Update()
    {
        
        if (jugadorCerca)
        {
            InformacionCP1.SetActive(true);
        }
        else
        {
            InformacionCP1.SetActive(false);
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
