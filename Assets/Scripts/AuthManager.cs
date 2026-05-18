using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;
using System.Text.RegularExpressions;
using System.Text;

public class AuthManager : MonoBehaviour
{
    public navegacion nav;

    //Login variables
    [Header("Login")]
    public TMP_InputField emailLoginField;
    public TMP_InputField passwordLoginField;
    public TMP_Text warningLoginText;

    //Register variables
    [Header("Register")]
    public TMP_InputField usernameRegisterField;
    public TMP_InputField emailRegisterField;
    public TMP_InputField passwordRegisterField;
    public TMP_InputField passwordRegisterVerifyField;
    public TMP_Text warningRegisterText;

    // Clases serializables para comunicarse en formato JSON con la API de Express
    [System.Serializable]
    private class AuthPayload
    {
        public string username;
        public string email;
        public string password;
    }

    [System.Serializable]
    private class AuthResponse
    {
        public string token;
        public string role_name;
        public int role_id;
        public string message;
    }

    public void LoginButton()
    {
        StartCoroutine(Login(emailLoginField.text, passwordLoginField.text));
    }
    public void RegisterButton()
    {
        StartCoroutine(Register(emailRegisterField.text, passwordRegisterField.text, usernameRegisterField.text));
    }
    private IEnumerator Login(string _username, string _password)
    {
        //Validar campos locales vacíos
        if (string.IsNullOrEmpty(_username) || string.IsNullOrEmpty(_password))
        {
            warningLoginText.text = "Faltan credenciales";
            if (navegacion.instance != null) navegacion.instance.WarningLog();
            yield break;
        }

        //Preparar el JSON a enviar
        AuthPayload payload = new AuthPayload { username = _username, password = _password };
        string jsonToSend = JsonUtility.ToJson(payload);

        //Configurar la petición HTTP POST nativa
        using (UnityWebRequest request = new UnityWebRequest(ApiConfig.BaseUrl + "/login", "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonToSend);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            // Esperar respuesta del servidor
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogWarning($"Error en Login: {request.error} - {request.downloadHandler.text}");

                // Intentar extraer el mensaje de error personalizado enviado por Node.js
                string errorMessage = "credenciales invalidos";
                try
                {
                    AuthResponse errorRes = JsonUtility.FromJson<AuthResponse>(request.downloadHandler.text);
                    if (!string.IsNullOrEmpty(errorRes.message)) errorMessage = errorRes.message;
                }
                catch { }

                warningLoginText.text = errorMessage;
                if (navegacion.instance != null) navegacion.instance.WarningLog();
            }
            else
            {
                // Éxito: Extraer token y rol devueltos por Express
                AuthResponse response = JsonUtility.FromJson<AuthResponse>(request.downloadHandler.text);

                Debug.Log($"Usuario Logueado exitosamente. Rol ID: {response.role_id}");
                warningLoginText.text = "";

                // Almacenar de forma persistente el Token JWT para usarlo en otras escenas
                PlayerPrefs.SetString("jwt_token", response.token);
                PlayerPrefs.SetInt("user_role_id", response.role_id);
                PlayerPrefs.Save();

                // Cargar la escena principal
                SceneManager.LoadScene("MenuScene");
            }
        }
    }
    private IEnumerator Register(string _email, string _password, string _username)
    {
        if (string.IsNullOrEmpty(_username))
        {
            warningRegisterText.text = "Falta el nombre de usuario";
            if (navegacion.instance != null) navegacion.instance.WarningReg();
            yield break;
        }
        else if (string.IsNullOrEmpty(_email))
        {
            warningRegisterText.text = "Falta el correo";
            if (navegacion.instance != null) navegacion.instance.WarningReg();
            yield break;
        }
        else if (!Regex.IsMatch(_email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            warningRegisterText.text = "Formato de correo invalido";
            if (navegacion.instance != null) navegacion.instance.WarningReg();
            yield break;
        }
        else if (passwordRegisterField.text != passwordRegisterVerifyField.text)
        {
            warningRegisterText.text = "Las passwords no coinciden";
            if (navegacion.instance != null) navegacion.instance.WarningReg();
            yield break;
        }
        else if (string.IsNullOrEmpty(_password))
        {
            warningRegisterText.text = "Falta la password";
            if (navegacion.instance != null) navegacion.instance.WarningReg();
            yield break;
        }
        else if (_password.Length <= 4)
        {
            warningRegisterText.text = "La contraseña debe tener más de 4 caracteres";
            if (navegacion.instance != null) navegacion.instance.WarningReg();
            yield break;
        }
        AuthPayload payload = new AuthPayload { username = _username, email = _email, password = _password };
        string jsonToSend = JsonUtility.ToJson(payload);

        using (UnityWebRequest request = new UnityWebRequest(ApiConfig.BaseUrl + "/register", "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonToSend);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogWarning($"Error en Registro: {request.error} - {request.downloadHandler.text}");

                string errorMessage = "Error al registrar usuario";

                try
                {
                    AuthResponse errorRes = JsonUtility.FromJson<AuthResponse>(request.downloadHandler.text);
                    if (!string.IsNullOrEmpty(errorRes.message)) errorMessage = errorRes.message;
                }
                catch { }

                warningRegisterText.text = errorMessage;
                if (navegacion.instance != null) navegacion.instance.WarningReg();
            }
            else
            {
                Debug.Log("Usuario y email registrados exitosamente en la Base de Datos.");
                warningRegisterText.text = "";

                StartCoroutine(Login(_username, _password));
            }
        }
    }
}
