using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;
    public pjMovs jugadorScript;

    private string userToken;
    private int currentSlot;

    // Clases JSON
    [System.Serializable] public class SkillData { public int id; public string nombre; }
    [System.Serializable] public class GameSlotData { public int slot_number; public int vidas_actuales; public SkillData[] habilidades_desbloqueadas; }
    [System.Serializable] public class GameSlotList { public GameSlotData[] slots; }

    [System.Serializable] public class ProgressPayload { public int checkpoint_id; }
    [System.Serializable] public class LevelPayload { public int level_id; }
    [System.Serializable] public class LivesPayload { public int vidas; }
    [System.Serializable] public class SkillPayload { public int skill_id; }

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);

        userToken = PlayerPrefs.GetString("jwt_token", "");
        currentSlot = PlayerPrefs.GetInt("current_slot", 1);
    }

    private void Start()
    {
        StartCoroutine(CargarDatosIniciales());
    }

    private IEnumerator CargarDatosIniciales()
    {
        using (UnityWebRequest request = UnityWebRequest.Get(ApiConfig.BaseUrl + "/game-slots"))
        {
            request.SetRequestHeader("Authorization", "Bearer " + userToken);
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string jsonResult = "{\"slots\":" + request.downloadHandler.text + "}";
                GameSlotList partidas = JsonUtility.FromJson<GameSlotList>(jsonResult);

                foreach (GameSlotData partida in partidas.slots)
                {
                    if (partida.slot_number == currentSlot)
                    {
                        // Buscar qué habilidades tiene desbloqueadas
                        bool dobleSalto = false;
                        bool dash = false;
                        foreach (SkillData skill in partida.habilidades_desbloqueadas)
                        {
                            if (skill.id == 1) dobleSalto = true;
                            if (skill.id == 2) dash = true;
                        }

                        // Enviamos los datos al jugador
                        if (jugadorScript != null)
                        {
                            jugadorScript.SetDatosInicio(partida.vidas_actuales, dobleSalto, dash);
                        }
                        break;
                    }
                }
            }
        }
    }

    // Se llama desde los Checkpoints
    public void GuardarCheckpoint(int cpId, int vidasJugador, int skillIdADesbloquear)
    {
        StartCoroutine(PeticionGuardarProgreso(cpId));
        StartCoroutine(PeticionGuardarVidas(vidasJugador));
        if (skillIdADesbloquear > 0)
        {
            StartCoroutine(PeticionDesbloquearSkill(skillIdADesbloquear));
        }
    }

    // Se llama desde la puerta final
    public void CompletarNivel(int proximoNivelId)
    {
        StartCoroutine(PeticionCompletarNivel(proximoNivelId));
    }

    private IEnumerator PeticionGuardarProgreso(int cpId)
    {
        ProgressPayload payload = new ProgressPayload { checkpoint_id = cpId };
        using (UnityWebRequest request = new UnityWebRequest(ApiConfig.BaseUrl + $"/game-slots/{currentSlot}/progress", "PATCH"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(JsonUtility.ToJson(payload));
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", "Bearer " + userToken);
            yield return request.SendWebRequest();
        }
    }

    private IEnumerator PeticionGuardarVidas(int vidas)
    {
        LivesPayload payload = new LivesPayload { vidas = vidas };
        using (UnityWebRequest request = new UnityWebRequest(ApiConfig.BaseUrl + $"/game-slots/{currentSlot}/lives", "PATCH"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(JsonUtility.ToJson(payload));
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", "Bearer " + userToken);
            yield return request.SendWebRequest();
        }
    }

    private IEnumerator PeticionDesbloquearSkill(int skillId)
    {
        SkillPayload payload = new SkillPayload { skill_id = skillId };
        using (UnityWebRequest request = new UnityWebRequest(ApiConfig.BaseUrl + $"/game-slots/{currentSlot}/skills", "POST"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(JsonUtility.ToJson(payload));
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", "Bearer " + userToken);
            yield return request.SendWebRequest();
        }
    }

    private IEnumerator PeticionCompletarNivel(int proximoNivelId)
    {
        LevelPayload payload = new LevelPayload { level_id = proximoNivelId };
        using (UnityWebRequest request = new UnityWebRequest(ApiConfig.BaseUrl + $"/game-slots/{currentSlot}/progress", "PATCH"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(JsonUtility.ToJson(payload));
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", "Bearer " + userToken);
            yield return request.SendWebRequest();

            // Tras guardar que superamos el nivel, volvemos al mapa
            UnityEngine.SceneManagement.SceneManager.LoadScene("MapaScene");
        }
    }
}