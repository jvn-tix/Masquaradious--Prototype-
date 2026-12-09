using UnityEngine;

public class SceneExit : MonoBehaviour
{
    [SerializeField] private string targetScene;
    [SerializeField] private string targetSpawnName;
    [SerializeField] private Vector3 spawnOffset = Vector3.zero;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (SceneTransitionManager.Instance == null)
        {
            Debug.LogError("SceneTransitionManager tidak ada di scene ini.", this);
            return;
        }

        SceneTransitionManager.Instance.LoadSceneAtSpawn(targetScene, targetSpawnName, spawnOffset);
    }
}