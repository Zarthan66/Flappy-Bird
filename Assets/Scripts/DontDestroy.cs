using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public class DontDestroy : MonoBehaviour
{
    public enum DontDestroyType { All, RestartOnly }
    [SerializeField] DontDestroyType dontDestroyType = DontDestroyType.All;

    static readonly Dictionary<string, DontDestroy> saved = new Dictionary<string, DontDestroy>();
    string key;
    string homeScene;

    void Awake()
    {
        if (saved.TryGetValue(gameObject.name, out DontDestroy old))
        {
            if (!old.ShouldLeave(gameObject.scene.path))
            {
                gameObject.SetActive(false);
                Destroy(gameObject);      // keep the old, remove the new
                return;
            }

            old.gameObject.SetActive(false);
            Destroy(old.gameObject);      // different scene: remove the old
        }

        key = gameObject.name;
        homeScene = gameObject.scene.path; // read before moving it
        saved[key] = this;

        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    bool ShouldLeave(string scenePath)
    {
        return dontDestroyType == DontDestroyType.RestartOnly && scenePath != homeScene;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Single && ShouldLeave(scene.path))
            Destroy(gameObject);
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (key != null && saved[key] == this) saved.Remove(key);
    }
}