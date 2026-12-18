using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Tự dựng game khi bấm Play ở bất kỳ scene nào: máy quay trực giao, App, renderer, giao diện.
    /// Không cần kéo thả gì trong scene.
    /// </summary>
    public static class Bootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (Object.FindAnyObjectByType<App>() != null) return;
            var go = new GameObject("LacKiem");
            Object.DontDestroyOnLoad(go);
            go.AddComponent<App>();
        }
    }
}
