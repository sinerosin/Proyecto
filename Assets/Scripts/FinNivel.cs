using UnityEngine;
using UnityEngine.InputSystem;

public class FinNivel : MonoBehaviour
{
    [Header("Configuración de Fin de Nivel")]
    public int idSiguienteNivel = 2; 
    public GameObject mensajePulsarF; 

    private bool jugadorCerca = false;

    private void Update()
    {
        if (jugadorCerca && Keyboard.current != null)
        {
            if (Keyboard.current.fKey.wasPressedThisFrame)
            {
                Debug.Log("Saliendo del nivel y guardando progreso...");

                int slotActual = PlayerPrefs.GetInt("current_slot", 1);
                PlayerPrefs.SetInt("Nivel1_Completado_" + slotActual, 1);

                LevelManager.instance.CompletarNivel(idSiguienteNivel);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorCerca = true;
            if (mensajePulsarF != null) mensajePulsarF.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorCerca = false;
            if (mensajePulsarF != null) mensajePulsarF.SetActive(false);
        }
    }
}