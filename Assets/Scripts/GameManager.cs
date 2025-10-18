using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager singleton;

    private GroundPiece[] allGroundPieces;

    [Header("Level Completion Effects")]
    public ParticleSystem levelCompleteParticle;
    public AudioSource levelCompleteAudio;
    public Transform ballTransform;

    private void Awake()
    {
        if (singleton == null)
        {
            singleton = this;
        }
        else if (singleton != this)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        SetupNewLevel();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnLevelFinishedLoading;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnLevelFinishedLoading;
    }

    private void OnLevelFinishedLoading(Scene scene, LoadSceneMode mode)
    {
        SetupNewLevel();
    }

    private void SetupNewLevel()
    {
        allGroundPieces = FindObjectsOfType<GroundPiece>();
    }

    public void CheckComplete()
    {
        foreach (GroundPiece ground in allGroundPieces)
        {
            if (!ground.isColored)
                return;
        }

        Debug.Log("Level Complete!");
        NextLevel();
    }

    private void NextLevel()
    {
        // Play particle at ball position
        if (levelCompleteParticle != null && ballTransform != null)
        {
            levelCompleteParticle.transform.position = ballTransform.position;
            levelCompleteParticle.Play();
        }

        // Play sound effect
        if (levelCompleteAudio != null)
        {
            levelCompleteAudio.Play();
        }

        StartCoroutine(LoadNextSceneAfterDelay(2.5f));
    }

    private IEnumerator LoadNextSceneAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex >= SceneManager.sceneCountInBuildSettings)
        {
            nextSceneIndex = 0;
        }

        SceneManager.LoadScene(nextSceneIndex);
    }
}
