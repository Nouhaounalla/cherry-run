using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    private static BackgroundMusic instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            AudioSource src = GetComponent<AudioSource>();
            if (src != null && !src.isPlaying)
                src.Play();
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }
}