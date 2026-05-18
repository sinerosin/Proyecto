using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class AdminManager : MonoBehaviour
{
    [Header("Referencias Principales")]
    public pjMovs jugador;
    public Transform puntoSpawnEnemigos;
    public Image panelBrillo;

    [Header("Menús UI (Paneles)")]
    public GameObject menuEnemigos;

    [Header("Catálogo de Enemigos")]
    public GameObject[] prefabsEnemigos; 

    void Start()
    {
        menuEnemigos.SetActive(false);

        float brilloGuardado = PlayerPrefs.GetFloat("brillo", 0.5f);
        Color c = panelBrillo.color;
        panelBrillo.color = new Color(c.r, c.g, c.b, brilloGuardado);
    }

    void Update()
    {
        if (Keyboard.current == null) return;
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Debug.Log("Admin: Volviendo al menú principal...");
            SceneManager.LoadScene("MenuScene");
        }

        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            menuEnemigos.SetActive(!menuEnemigos.activeSelf);
        }
    }

    public void ActivarDobleSalto()
    {
        if (jugador != null) jugador.tieneDobleSalto = true;
        Debug.Log("Admin: Doble Salto ACTIVADO");
    }

    public void DesactivarDobleSalto()
    {
        if (jugador != null) jugador.tieneDobleSalto = false;
        Debug.Log("Admin: Doble Salto DESACTIVADO");
    }

    public void ActivarDash()
    {
        if (jugador != null) jugador.tieneDash = true;
        Debug.Log("Admin: Dash ACTIVADO");
    }

    public void DesactivarDash()
    {
        if (jugador != null) jugador.tieneDash = false;
        Debug.Log("Admin: Dash DESACTIVADO");
    }

    public void DesbloquearTodasLasSkills()
    {
        if (jugador != null)
        {
            jugador.tieneDobleSalto = true;
            jugador.tieneDash = true;
        }
        Debug.Log("Admin: Todas las skills DESBLOQUEADAS");
    }

    public void BloquearTodasLasSkills()
    {
        if (jugador != null)
        {
            jugador.tieneDobleSalto = false;
            jugador.tieneDash = false;
        }
        Debug.Log("Admin: Todas las skills BLOQUEADAS");
    }

    public void SpawnearEnemigo(int indice)
    {
        if (indice >= 0 && indice < prefabsEnemigos.Length)
        {
            if (puntoSpawnEnemigos != null)
            {
                GameObject nuevoEnemigo = Instantiate(prefabsEnemigos[indice], puntoSpawnEnemigos.position, Quaternion.identity);

                Rigidbody2D rb = nuevoEnemigo.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
                }

                Debug.Log("Admin: Spawneado enemigo dummy: " + prefabsEnemigos[indice].name);
            }
            else
            {
                Debug.LogWarning("Admin: ¡Falta asignar el Punto de Spawn de Enemigos!");
            }
        }
    }

    public void DestruirTodosLosEnemigos()
    {
        EnemyBase[] enemigosEnEscena = FindObjectsByType<EnemyBase>(FindObjectsSortMode.None);
        foreach (EnemyBase enemigo in enemigosEnEscena)
        {
            Destroy(enemigo.gameObject);
        }
        Debug.Log("Admin: Zona limpia. Todos los enemigos destruidos.");
    }
}