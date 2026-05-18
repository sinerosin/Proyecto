using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class EnemyBase : MonoBehaviour
{
    [Header("Base de Datos")]
    public int idEnemigoBD; 

    [Header("Estadísticas de Vida")]
    public int vidaMaxima = 1;
    private int vidaActual;

    private Animator animator;

    // Clases para leer el JSON
    [System.Serializable] private class EnemyData { public int id; public string nombre; public int vida_maxima; }
    [System.Serializable] private class EnemyList { public EnemyData[] enemies; }

    void Start()
    {
        animator = GetComponent<Animator>();
        vidaActual = vidaMaxima; 

        // Pedimos las stats a la API
        StartCoroutine(CargarStatsDeBD());
    }

    private IEnumerator CargarStatsDeBD()
    {
        string token = PlayerPrefs.GetString("jwt_token", "");
        using (UnityWebRequest request = UnityWebRequest.Get(ApiConfig.BaseUrl + "/enemies"))
        {
            request.SetRequestHeader("Authorization", "Bearer " + token);
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string json = "{\"enemies\":" + request.downloadHandler.text + "}";
                EnemyList enemigosBD = JsonUtility.FromJson<EnemyList>(json);

                foreach (EnemyData enemigo in enemigosBD.enemies)
                {
                    if (enemigo.id == idEnemigoBD)
                    {
                        vidaMaxima = enemigo.vida_maxima;
                        vidaActual = vidaMaxima; 
                        break;
                    }
                }
            }
        }
    }

    public void RecibirDano(int cantidad)
    {
        vidaActual -= cantidad;
        if (vidaActual > 0)
        {
            if (animator != null) animator.SetTrigger("hit");
            Debug.Log(gameObject.name + " recibió daño. Vida: " + vidaActual);
        }
        else Morir();
    }

    private void Morir()
    {
        Debug.Log(gameObject.name + " ha muerto.");
        Destroy(gameObject);
    }
}