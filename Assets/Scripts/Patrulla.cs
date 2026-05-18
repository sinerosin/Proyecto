using UnityEngine;

public class Patrulla : MonoBehaviour
{
    public float velocidad = 2f;
    [Header("Puntos de Ruta (Arrastra aquí 2 objetos vacíos)")]
    public Transform[] puntosPatrulla;

    private int siguientePunto = 0;
    private Animator animator;
    private Rigidbody2D rb;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (puntosPatrulla.Length == 0) return;

        Transform puntoObjetivo = puntosPatrulla[siguientePunto];

        // Calculamos dirección hacia el siguiente punto de patrulla
        Vector2 direccion = (puntoObjetivo.position - transform.position).normalized;

        // Movimiento usando linearVelocity
        rb.linearVelocity = new Vector2(direccion.x * velocidad, rb.linearVelocity.y);

        // Girar el sprite según la dirección
        if (direccion.x > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (direccion.x < 0) transform.localScale = new Vector3(-1, 1, 1);

        if (animator != null) animator.SetBool("run", true);

        float distanciaX = Mathf.Abs(transform.position.x - puntoObjetivo.position.x);

        // Si la distancia horizontal es muy pequeña, cambiamos de punto
        if (distanciaX < 0.2f)
        {
            siguientePunto = (siguientePunto + 1) % puntosPatrulla.Length;
        }
    }
}
