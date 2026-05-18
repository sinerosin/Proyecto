using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;
using System.Collections;

public class SpawnMenu : MonoBehaviour
{
    [Header("Configuración")]
    public string EscenaJuego = "Lvl1Scene";

    [Header("Botones de Spawn (GameObjects)")]
    public GameObject btnInicio; 
    public GameObject btnCP1;    
    public GameObject btnCP2;    

    private string userToken;
    private int currentSlot;

    // Clases para parsear el JSON de la API
    [System.Serializable]
    private class GameSlotData
    {
        public int slot_number;
        public int nivel_id;
        public int checkpoint_id;
    }

    [System.Serializable]
    private class GameSlotList
    {
        public GameSlotData[] slots;
    }

    void Start()
    {
        // Recuperamos el token y el slot actual guardado en PlayerPrefs
        userToken = PlayerPrefs.GetString("jwt_token", "");
        currentSlot = PlayerPrefs.GetInt("current_slot", 1);

        // Configuración inicial
        btnInicio.SetActive(true);
        btnCP1.SetActive(false);
        btnCP2.SetActive(false);

        // Llamamos a la API para verificar el progreso
        StartCoroutine(CargarProgresoSpawn());
    }

    private IEnumerator CargarProgresoSpawn()
    {
        using (UnityWebRequest request = UnityWebRequest.Get(ApiConfig.BaseUrl + "/game-slots"))
        {
            request.SetRequestHeader("Authorization", "Bearer " + userToken);

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogWarning("Error al obtener el progreso de los spawns: " + request.error);
            }
            else
            {
                string jsonResult = "{\"slots\":" + request.downloadHandler.text + "}";
                GameSlotList partidasGuardadas = JsonUtility.FromJson<GameSlotList>(jsonResult);

                foreach (GameSlotData partida in partidasGuardadas.slots)
                {
                    if (partida.slot_number == currentSlot)
                    {
                        ActualizarBotonesSpawn(partida.nivel_id, partida.checkpoint_id);
                        break;
                    }
                }
            }
        }
    }

    private void ActualizarBotonesSpawn(int nivel_id, int checkpoint_id)
    {
        bool desbloquearCP1 = (nivel_id >= 2) || (nivel_id == 1 && checkpoint_id >= 1);
        bool desbloquearCP2 = (nivel_id >= 2) || (nivel_id == 1 && checkpoint_id >= 2);

        if (btnCP1 != null) btnCP1.SetActive(desbloquearCP1);
        if (btnCP2 != null) btnCP2.SetActive(desbloquearCP2);
    }
    public void irAlInicio()
    {
        DatosSpawn.spawnDestino = "SpawnIni";
        SceneManager.LoadScene(EscenaJuego);
    }

    public void irAlCP1()
    {
        DatosSpawn.spawnDestino = "SpawnCP1";
        SceneManager.LoadScene(EscenaJuego);
    }

    public void irAlCP2()
    {
        DatosSpawn.spawnDestino = "SpawnCP2";
        SceneManager.LoadScene(EscenaJuego);
    }
    public void retun()
    {
        SceneManager.LoadScene("MapaScene");
    }
}