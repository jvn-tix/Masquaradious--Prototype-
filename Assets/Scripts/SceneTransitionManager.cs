using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance { get; private set; }

    [SerializeField] private float transitionDelay = 0f;

    private string nextSpawnName = "";
    private Vector3 nextSpawnOffset = Vector3.zero;
    private bool isLoading = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void LoadSceneAtSpawn(string sceneName, string spawnObjectName, Vector3 spawnOffset)
    {
        if (isLoading) return;

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError("Scene '" + sceneName + "' tidak ditemukan. Cek ejaan dan Build Profiles.");
            return;
        }

        isLoading = true;
        nextSpawnName = spawnObjectName;
        nextSpawnOffset = spawnOffset;

        if (transitionDelay > 0f)
        {
            StartCoroutine(LoadAfterDelay(sceneName));
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    private IEnumerator LoadAfterDelay(string sceneName)
    {
        yield return new WaitForSeconds(transitionDelay);
        SceneManager.LoadScene(sceneName);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isLoading = false;

        if (string.IsNullOrEmpty(nextSpawnName)) return;

        GameObject spawnObj = GameObject.Find(nextSpawnName);
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (spawnObj != null && player != null)
        {
            player.transform.position = spawnObj.transform.position + nextSpawnOffset;

            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb != null) rb.linearVelocity = Vector3.zero;

            Physics.SyncTransforms();

            CameraFollow cam = FindFirstObjectByType<CameraFollow>();
            if (cam != null) cam.SnapToTarget();
        }
        else
        {
            Debug.LogWarning("Spawn '" + nextSpawnName + "' atau Player tidak ditemukan di scene ini.");
        }

        nextSpawnName = "";
        nextSpawnOffset = Vector3.zero;
    }
}