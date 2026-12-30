using UnityEngine;

namespace BaXoai
{
    public class LFactory : ScriptableObjectSingleton<LFactory>
    {
        [Header("Scene Loader")]
        [SerializeField] GameObject _sceneLoaderPrefab;

        public static GameObject sceneLoaderPrefab => instance._sceneLoaderPrefab;
    }
}