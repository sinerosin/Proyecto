using UnityEngine;

public class Perseguir : MonoBehaviour
{
    public float velocidad = 5f;
    public float rangoDeteccion = 8f;
    public string playerTag = "Player";

    private Transform jugador;
    private Animator animator;
    private Rigidbody2D rb;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        GameObject playerObj = GameObject.FindGameObjectWithTag(playerTag);
        if (playerObj != null) jugador = playerObj.transform;
    }

    void Update()
    {
        if (jugador == null) return;

        float distancia = Vector2.Distance(transform.position, jugador.position);

        // Si el jugador entra en su rango de visión, lo persigue
        if (distancia <= rangoDeteccion)
        {
            float direccionX = jugador.position.x - transform.position.x;
            float signoX = Mathf.Sign(direccionX); 

            rb.linearVelocity = new Vector2(signoX * velocidad, rb.linearVelocity.y);

            // Girar sprite hacia el jugador
            transform.localScale = new Vector3(signoX, 1, 1);

            if (animator != null) animator.SetBool("run", true);
        }
        else
        {
         
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            if (animator != null) animator.SetBool("run", false);
        }
    }
}
