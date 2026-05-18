using UnityEngine;
using UnityEngine.SceneManagement;

public class navegacion : MonoBehaviour
{
    public static navegacion instance;

    public GameObject LogMenu;
    public GameObject RegMenu;
    public GameObject StartMenu;
    public GameObject WarningBoxLog;
    public GameObject WarningBoxReg;

    private string userToken;
    private int userRoleId;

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
    public void WarningLog()
    {
        WarningBoxLog.SetActive(true);
    }
    public void WarningReg()
    {
        WarningBoxReg.SetActive(true);
    }
    public void OpenLogMenu(){
        StartMenu.SetActive(false);
        WarningBoxLog.SetActive(false);
        LogMenu.SetActive(true);
    }
    public void OpenRegMenu(){
        StartMenu.SetActive(false);
        WarningBoxReg.SetActive(false);
        RegMenu.SetActive(true);
    }
    public void CloseLogMenu()
    {
        StartMenu.SetActive(true);
        LogMenu.SetActive(false);
    }
    public void CloseRegMenu()
    {
        StartMenu.SetActive(true);
        RegMenu.SetActive(false);
    }
    public void openMenu()
    {
        SceneManager.LoadScene("MenuScene");
    }
}
