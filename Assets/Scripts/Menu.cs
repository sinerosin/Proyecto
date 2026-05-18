using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;
using System.Collections;
using TMPro; 
public class Menu : MonoBehaviour
{
    private Menu instance;

    [Header("Paneles Principales")]
    public GameObject PlayerMenu;
    public GameObject GameSlotsMenu;
    public GameObject AdminMenu;

    [Header("Textos de los Slots (TMP)")]
    public TMP_Text textSlot1;
    public TMP_Text textSlot2;
    public TMP_Text textSlot3;

    public GameObject btnDeleteSlot1;
    public GameObject btnDeleteSlot2;
    public GameObject btnDeleteSlot3;

    public Image panelBrillo;

    private string userToken;
    private int userRoleId;

    [System.Serializable]
    public class SkillData
    {
        public int id;
        public string nombre;
    }

    [System.Serializable]
    private class GameSlotData
    {
        public int id;
        public int slot_number;
        public int vidas_actuales;
        public string fecha_guardado;
        public int nivel_id;
        public string nivel_nombre;
        public int checkpoint_id;
        public string checkpoint_nombre;
        public SkillData[] habilidades_desbloqueadas;
    }

    [System.Serializable]
    private class GameSlotList
    {
        public GameSlotData[] slots;
    }

    [System.Serializable]
    public class SavePayload
    {
        public int slot_number;
        public int level_id;
        public int vidas_actuales;
    }
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != null)
        {
            Debug.Log("Instancia creada, destruyendo el objeto");
            Destroy(this);
        }
        userToken = PlayerPrefs.GetString("jwt_token", "");
        userRoleId = PlayerPrefs.GetInt("user_role_id", 2);
    }
    void Start()
    {
       
        if (userRoleId == 1){
            AdminMenu.SetActive(true);
        }
        else if (userRoleId == 2) {
            PlayerMenu.SetActive(true);
        }
        CargarAjustesLocales();
    }
    private void CargarAjustesLocales()
    {
        
        float volumenGuardado = PlayerPrefs.GetFloat("volumenAudio", 0.5f);
        AudioListener.volume = volumenGuardado;

        
        if (panelBrillo != null)
        {
            float brilloGuardado = PlayerPrefs.GetFloat("brillo", 0.5f);
            Color c = panelBrillo.color;
            panelBrillo.color = new Color(c.r, c.g, c.b, brilloGuardado);
        }
    }

    public void openGameSlots()
    {
        PlayerMenu.SetActive(false);
        GameSlotsMenu.SetActive(true);

        //LLamada a la base de datos
        StartCoroutine(CargarEstadoPartidas());
    }
    public void closeGameSlots()
    {
        PlayerMenu.SetActive(true);
        GameSlotsMenu.SetActive(false);
    }

    private IEnumerator CargarEstadoPartidas()
    {
        //Mostrar estado de carga por defecto
        textSlot1.text = "Cargando...";
        textSlot2.text = "Cargando...";
        textSlot3.text = "Cargando...";

        btnDeleteSlot1.SetActive(false);
        btnDeleteSlot2.SetActive(false);
        btnDeleteSlot3.SetActive(false);

        // Petición a la API
        using (UnityWebRequest request = UnityWebRequest.Get(ApiConfig.BaseUrl + "/game-slots"))
        {
            request.SetRequestHeader("Authorization", "Bearer " + userToken);

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogWarning("Error al obtener las partidas: " + request.error);
                textSlot1.text = "Nueva partida";
                textSlot2.text = "Nueva partida";
                textSlot3.text = "Nueva partida";
            }
            else
            {
                string jsonResult = "{\"slots\":" + request.downloadHandler.text + "}";
                GameSlotList partidasGuardadas = JsonUtility.FromJson<GameSlotList>(jsonResult);

                //Por defecto
                textSlot1.text = "Nueva partida";
                textSlot2.text = "Nueva partida";
                textSlot3.text = "Nueva partida";

                //Verificamos los datos recibidos y cambiamos el texto a Continuar si el slot está ocupado
                foreach (GameSlotData partida in partidasGuardadas.slots)
                {
                    if (partida.slot_number == 1)
                    {
                        textSlot1.text = "Partida 1";
                        btnDeleteSlot1.SetActive(true);
                    }
                    if (partida.slot_number == 2)
                    {
                        textSlot2.text = "Partida 2";
                        btnDeleteSlot2.SetActive(true);
                    }
                    if (partida.slot_number == 3)
                    {
                        textSlot3.text = "Partida 3";
                        btnDeleteSlot3.SetActive(true);
                    }
                }
            }
        }
    }
    public void guardarSlot(int numeroSlot)
    {
        StartCoroutine(GuardarPartidaEnServidor(numeroSlot, 1, 3));
    }
    private IEnumerator GuardarPartidaEnServidor(int slot, int level, int vidas)
    {
        // Preparamos los datos
        SavePayload datos = new SavePayload { slot_number = slot, level_id = level ,vidas_actuales=vidas};
        string json = JsonUtility.ToJson(datos);

        Debug.Log($"Intentando guardar en Slot {slot}...");

        //Configuramos la petición
        using (UnityWebRequest request = new UnityWebRequest(ApiConfig.BaseUrl + "/game-slots", "POST"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();

            // Cabeceras
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", "Bearer " + userToken);

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error al guardar: " + request.downloadHandler.text);
            }
            else
            {
                Debug.Log("Partida guardada con éxito en el servidor.");
                PlayerPrefs.SetInt("current_slot", slot);
                startGame(); 
            }
        }
    }
    public void borrarSlot(int numeroSlot)
    {
        StartCoroutine(BorrarPartidaEnServidor(numeroSlot));
    }

    private IEnumerator BorrarPartidaEnServidor(int slot)
    {
        using (UnityWebRequest request = UnityWebRequest.Delete(ApiConfig.BaseUrl + "/game-slots/" + slot))
        {
            request.SetRequestHeader("Authorization", "Bearer " + userToken);

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error al borrar el slot " + slot + ": " + request.downloadHandler.text);
            }
            else
            {
                Debug.Log("Partida " + slot + " borrada con éxito.");
                // Recargamos visualmente los slots
                StartCoroutine(CargarEstadoPartidas());
            }
        }
    }
    public void openMenu()
    {
        SceneManager.LoadScene("MenuScene");
    }
    public void openOptions()
    {
        SceneManager.LoadScene("ConfigScene");
    }
    public void StartAdmin()
    {
        SceneManager.LoadScene("AdminTest");
    }
    public void startGame()
    {
        SceneManager.LoadScene("MapaScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
