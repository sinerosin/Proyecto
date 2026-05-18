using UnityEngine;

public class PuntoSpawn : MonoBehaviour
{
    [Header("Identificador")]
    
    public string idDeEsteSpawn;
    public string playerTag = "Player";

    void Start()
    {
        
        if (DatosSpawn.spawnDestino == idDeEsteSpawn)
        {
            GameObject jugador = GameObject.FindGameObjectWithTag(playerTag);

            if (jugador != null)
            {
                
                jugador.transform.position = transform.position;
                Debug.Log("Jugador teletransportado a: " + idDeEsteSpawn);
            }
        }
    }
}
