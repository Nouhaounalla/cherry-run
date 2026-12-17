using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
public class ItemCollector : MonoBehaviour
{
    private int cherries = 0;
    private int totalCherries = 0;
    private bool gameEnded = false;

    [Header("UI")]
    [SerializeField] private Text cherriesText;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip fallSound;
    [SerializeField] private AudioClip victorySound;
    [SerializeField, Range(0f, 1f)] private float collectVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] private float jumpVolume = 0.6f;
    [SerializeField, Range(0f, 1f)] private float fallVolume = 1f;
    [SerializeField, Range(0f, 1f)] private float victoryVolume = 1f;

    [Header("Mouvement")]
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float fallLimit = -10f;
    [SerializeField] private float restartDelay = 1.5f;
    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        totalCherries = GameObject.FindGameObjectsWithTag("Cherry").Length;
        UpdateText();
    }

    private void Update()
    {
        if (gameEnded)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            PlaySound(jumpSound, jumpVolume);
        }

        if (transform.position.y < fallLimit)
        {
            gameEnded = true;
            PlaySound(fallSound, fallVolume);
            Invoke(nameof(RestartLevel), restartDelay);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (gameEnded)
            return;

        if (collision.gameObject.CompareTag("Cherry"))
        {
            Destroy(collision.gameObject);
            cherries++;
            UpdateText();

            if (cherries >= totalCherries)
            {
                gameEnded = true;
                PlaySound(victorySound, victoryVolume);
                rb.velocity = Vector2.zero;
                Invoke(nameof(RestartLevel), restartDelay);
            }
            else
            {
                PlaySound(collectSound, collectVolume);
            }
        }
    }

    private void PlaySound(AudioClip clip, float volume)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip, volume);
    }

    private void UpdateText()
    {
        if (cherriesText != null)
            cherriesText.text = "Cherries: " + cherries + " / " + totalCherries;
    }

    private void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}