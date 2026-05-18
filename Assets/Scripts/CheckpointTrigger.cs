using UnityEngine;

public class CheckpointTrigger : MonoBehaviour
{
    [Header("Configuración del Checkpoint")]
    public int idDelCheckpoint;
    public int idSkillADesbloquear;

    private bool yaActivado = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!yaActivado && collision.CompareTag("Player"))
        {
            pjMovs jugador = collision.GetComponent<pjMovs>();

            if (jugador != null)
            {
                if (jugador.vidaActual == 0)
                {
                    Debug.Log("[Aviso Admin] Guardado automático ignorado en el spawn inicial para evitar conflictos de red.");
                    return;
                }
                yaActivado = true;
                Debug.Log("¡Checkpoint " + idDelCheckpoint + " alcanzado!");

                int vidasGuardar = jugador.vidaActual;

                // Desbloqueamos localmente la habilidad para uso inmediato
                if (idSkillADesbloquear == 1) jugador.tieneDobleSalto = true;
                if (idSkillADesbloquear == 2) jugador.tieneDash = true;

                // Llamamos a la API para guardar el progreso definitivo de forma segura
                LevelManager.instance.GuardarCheckpoint(idDelCheckpoint, vidasGuardar, idSkillADesbloquear);
            }
        }
    }
}