using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;
using System.Collections;

public class Mapa : MonoBehaviour
{
    [Header("Botones de Niveles (Mundos)")]
    public GameObject btnNivel1;
    public GameObject btnNivel2;
    public GameObject btnNivel3;

    [Header("Estrellas Nivel 1")]
    public GameObject estrellasNivel1_1;
    public GameObject estrellasNivel1_2;
    public GameObject estrellasNivel1_3;

    private string userToken;
    private int currentSlot;
    public Image panelBrillo;

    [System.Serializable]
    private class GameSlotData
    {
        public int slot_number;
        public int nivel_id;
        public int checkpoint_id;
        public int vidas_actuales;
    }

    [System.Serializable]
    private class GameSlotList
    {
        public GameSlotData[] slots;
    }

    void Start()
    {
        // Recuperamos el token y el slot que eligió el jugador en el menú principal
        userToken = PlayerPrefs.GetString("jwt_token", "");
        currentSlot = PlayerPrefs.GetInt("current_slot", 1);

        ConfiguracionInicial();

        // Llamar a la API para ver el progreso real
        StartCoroutine(CargarProgresoMapa());
    }

    private void ConfiguracionInicial()
    {

        btnNivel1.SetActive(true);
 
        btnNivel2.SetActive(false);
        btnNivel3.SetActive(false);

        estrellasNivel1_1.SetActive(false);
        estrellasNivel1_2.SetActive(false);
        estrellasNivel1_3.SetActive(false);

        float brilloGuardado = PlayerPrefs.GetFloat("brillo", 0.5f);
        Color c = panelBrillo.color;
        panelBrillo.color = new Color(c.r, c.g, c.b, brilloGuardado);

        int completadoLocal = PlayerPrefs.GetInt("Nivel1_Completado_" + currentSlot, 0);
        if (completadoLocal == 1)
        {
            // Si lo completó, encendemos las 3 estrellas y el botón del Nivel 2 al instante
            estrellasNivel1_1.SetActive(true);
            estrellasNivel1_2.SetActive(true);
            estrellasNivel1_3.SetActive(true);
            btnNivel2.SetActive(true);
        }
    }

    private IEnumerator CargarProgresoMapa()
    {
        // Hacemos una petición para obtener las partidas del usuario
        using (UnityWebRequest request = UnityWebRequest.Get(ApiConfig.BaseUrl + "/game-slots"))
        {
            request.SetRequestHeader("Authorization", "Bearer " + userToken);

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogWarning("Error al obtener el progreso del mapa: " + request.error);
            }
            else
            {
                Debug.Log("[MAPA JSON RESPUESTA]: " + request.downloadHandler.text);
                string jsonResult = "{\"slots\":" + request.downloadHandler.text + "}";
                GameSlotList partidasGuardadas = JsonUtility.FromJson<GameSlotList>(jsonResult);
                Debug.Log("[Mapa)" + currentSlot);
                // Buscamos la información exacta del slot en el que estamos jugando
                foreach (GameSlotData partida in partidasGuardadas.slots)
                {
                    if (partida.slot_number == currentSlot)
                    {
                        if (partida.nivel_id == 1)
                        {
                            if (partida.checkpoint_id >= 1) estrellasNivel1_1.SetActive(true);
                            if (partida.checkpoint_id >= 2) estrellasNivel1_2.SetActive(true);
                        }
                        else if (partida.nivel_id >= 2)
                        {
                            estrellasNivel1_1.SetActive(true);
                            estrellasNivel1_2.SetActive(true);
                            estrellasNivel1_3.SetActive(true);

                            btnNivel2.SetActive(true);
                        }
                        ActualizarInterfazMapa(partida.nivel_id, partida.checkpoint_id);
                        break;
                    }
                }
            }
        }
    }

    private void ActualizarInterfazMapa(int nivel_id, int checkpoint_id)
    {
        
    }


    public void CargarNivel1()
    {
        SceneManager.LoadScene("AparicionScene");
    }

    public void ClickNivel2()
    {

        btnNivel3.SetActive(true);
    }
    public void Return()
    {
        SceneManager.LoadScene("MenuScene");
    }
}