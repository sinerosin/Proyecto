using UnityEngine;

public class Mele : MonoBehaviour
{
    public float rangoAtaque = 1.2f;
    public float tiempoEntreAtaques = 1.5f;
    private float siguienteAtaque = 0f;
    public string playerTag = "Player";

    private Transform jugador;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
        GameObject playerObj = GameObject.FindGameObjectWithTag(playerTag);
        if (playerObj != null) jugador = playerObj.transform;
    }

    void Update()
    {
        if (jugador == null) return;

        float distancia = Vector2.Distance(transform.position, jugador.position);

        // Si está a distancia de ataque y ya terminó el cooldown
        if (distancia <= rangoAtaque && Time.time >= siguienteAtaque)
        {
            if (animator != null) animator.SetTrigger("atq");

            pjMovs scriptJugador = jugador.GetComponent<pjMovs>();

            if (scriptJugador != null)
            {
                scriptJugador.RecibirDano(1);
            }

            siguienteAtaque = Time.time + tiempoEntreAtaques;
        }
    }
}
