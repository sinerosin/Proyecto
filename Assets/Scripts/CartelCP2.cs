using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class CartelCP2 : MonoBehaviour
{
    [Header("Configuración")]
    public string playerTag = "Player"; 


    public GameObject InformacionCP2;

    private bool jugadorCerca = false;

    void Update()
    {
        // Si el jugador está cerca 
        if (jugadorCerca)
        {
            InformacionCP2.SetActive(true);
        }
        else
        {
            InformacionCP2.SetActive(false);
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
