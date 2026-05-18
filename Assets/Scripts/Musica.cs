using UnityEngine;

public class Musica : MonoBehaviour
{
    public static Musica instancia;
    private AudioSource miAudioSource;

    void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(this.gameObject);
            return;
        }
        instancia = this;
        DontDestroyOnLoad(this.gameObject);

        miAudioSource = GetComponent<AudioSource>();

        float volumenGuardado = PlayerPrefs.GetFloat("volumenAudio", 0.5f);
        if (miAudioSource != null)
        {
            miAudioSource.volume = 1f - volumenGuardado;
        }
    }

    public void ActualizarVolumen(float nuevoVolumen)
    {
        if (miAudioSource != null)
        {
            miAudioSource.volume = 1f - nuevoVolumen;
        }
    }
}
