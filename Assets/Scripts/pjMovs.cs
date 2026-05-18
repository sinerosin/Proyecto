using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class pjMovs : MonoBehaviour
{
    private Rigidbody2D Rigidbody2D;
    private float x;
    public float jumpForce;
    private bool Ground;
    private Animator Animator;

    [Header("Interfaz")]
    public Vidas uiManager;

    [Header("Configuración de Vida")]
    public int vidaMaxima = 3;
    public int vidaActual; 
    public float tiempoInvulnerabilidad = 1.5f;
    private bool esInvulnerable = false;

    [Header("Habilidades Desbloqueadas")]
    public bool tieneDobleSalto = false;
    public bool tieneDash = false;

    [Header("Configuración de Ataque")]
    public Transform puntoAtaque;
    public float radioAtaque = 0.5f;
    public LayerMask capaEnemigos;
    public int danoAtaque = 1;
    public float tiempoAnimacionAtaque = 0.4f;
    public float tiempoEntreAtaques = 0.5f;
    private float siguienteAtaque = 0f;
    private bool estaAtacando = false;

    [Header("Configuración de Salto")]
    public int maxSaltos = 2;
    private int saltosRealizados = 0;

    [Header("Configuración de Dash")]
    public float velocidadDash = 20f;
    public float tiempoDash = 0.2f;
    public float tiempoCooldownDash = 6f;
    private bool puedeHacerDash = true;
    private bool estaDasheando = false;

    void Start()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
        Animator = GetComponent<Animator>();
    }

    // Método llamado por LevelManager cuando recibe los datos de la base de datos
    public void SetDatosInicio(int vidasBD, bool dobleSaltoDesbloqueado, bool dashDesbloqueado)
    {
        vidaActual = vidasBD;
        if (vidaActual <= 0)
        {
            vidaActual = vidaMaxima;
        }
        tieneDobleSalto = dobleSaltoDesbloqueado;
        tieneDash = dashDesbloqueado;

        if (uiManager != null) uiManager.actualizaVida(vidaActual);
        Debug.Log($"Datos cargados: Vidas={vidaActual}, DobleSalto={tieneDobleSalto}, Dash={tieneDash}");
    }

    void Update()
    {
        if (estaAtacando || estaDasheando) return;

        x = 0;
        Animator.SetBool("running", false);
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            {
                transform.localScale = new Vector3(-1.0f, 1.0f, 1.0f);
                x = -4;
                Animator.SetBool("running", true);
            }
            else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            {
                x = 4;
                Animator.SetBool("running", true);
                transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
            }

            if (Keyboard.current.eKey.wasPressedThisFrame && puedeHacerDash && tieneDash)
            {
                StartCoroutine(EjecutarDash());
            }
        }

        Debug.DrawRay(transform.position, Vector3.down * 0.9f, Color.red);
        if (Physics2D.Raycast(transform.position, Vector3.down * 0.1f, 0.9f))
        {
            Ground = true;
            saltosRealizados = 0;
        }
        else
        {
            Ground = false;
            if (saltosRealizados == 0) saltosRealizados = 1;
        }

        Animator.SetBool("air", !Ground);

        int limiteSaltos = tieneDobleSalto ? maxSaltos : 1;
        if ((Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame) && (Ground || saltosRealizados < limiteSaltos))
        {
            jump();
        }

        if (Time.time >= siguienteAtaque)
        {
            if ((Keyboard.current.jKey.wasPressedThisFrame || (Keyboard.current.qKey.wasPressedThisFrame)) && Ground)
            {
                StartCoroutine(Atacar());
                siguienteAtaque = Time.time + tiempoEntreAtaques;
            }
        }
    }

    public void RecibirDano(int cantidad)
    {
        if (esInvulnerable) return;

        vidaActual -= cantidad;
        if (uiManager != null) uiManager.actualizaVida(vidaActual);
        if (Animator != null) Animator.SetTrigger("hit");

        if (vidaActual <= 0) Morir();
        else StartCoroutine(RutinaInvulnerabilidad());
    }

    private IEnumerator RutinaInvulnerabilidad()
    {
        esInvulnerable = true;
        yield return new WaitForSeconds(tiempoInvulnerabilidad);
        esInvulnerable = false;
    }

    private void Morir()
    {
        Debug.Log("¡GAME OVER! Volviendo al mapa...");
        this.enabled = false;
        Rigidbody2D.linearVelocity = Vector2.zero;
        if (Animator != null) Animator.SetTrigger("death");

        StartCoroutine(VolverAlMapaTrasMuerte());
    }

    private IEnumerator VolverAlMapaTrasMuerte()
    {
        yield return new WaitForSeconds(2f); 
        SceneManager.LoadScene("MapaScene");
    }

    private void jump()
    {
        Rigidbody2D.linearVelocity = new Vector2(Rigidbody2D.linearVelocity.x, 0);
        Rigidbody2D.AddForce(Vector2.up * jumpForce);
        saltosRealizados++;
        Animator.SetTrigger("jump");
    }

    private IEnumerator Atacar()
    {
        estaAtacando = true;
        Rigidbody2D.linearVelocity = new Vector2(0, Rigidbody2D.linearVelocity.y);
        Animator.SetTrigger("attack");

        Collider2D[] enemigosDanados = Physics2D.OverlapCircleAll(puntoAtaque.position, radioAtaque, capaEnemigos);
        foreach (Collider2D enemigo in enemigosDanados)
        {
            EnemyBase scriptEnemigo = enemigo.GetComponent<EnemyBase>();
            if (scriptEnemigo != null) scriptEnemigo.RecibirDano(danoAtaque);
        }

        yield return new WaitForSeconds(tiempoAnimacionAtaque);
        estaAtacando = false;
    }

    private IEnumerator EjecutarDash()
    {
        puedeHacerDash = false;
        estaDasheando = true;
        Animator.SetTrigger("dash");

        float gravedadOriginal = Rigidbody2D.gravityScale;
        Rigidbody2D.gravityScale = 0f;
        float direccion = transform.localScale.x;
        Rigidbody2D.linearVelocity = new Vector2(direccion * velocidadDash, 0f);

        yield return new WaitForSeconds(tiempoDash);

        Rigidbody2D.gravityScale = gravedadOriginal;
        estaDasheando = false;
        yield return new WaitForSeconds(tiempoCooldownDash);
        puedeHacerDash = true;
    }

    private void OnDrawGizmosSelected()
    {
        if (puntoAtaque == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(puntoAtaque.position, radioAtaque);
    }

    private void FixedUpdate()
    {
        if (estaAtacando || estaDasheando) return;
        Rigidbody2D.linearVelocity = new Vector2(x, Rigidbody2D.linearVelocity.y);
    }
}