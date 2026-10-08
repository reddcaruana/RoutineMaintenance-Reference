using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Game.Core
{
    // The type parameter T lets each manager inherit its own shared Instance.
    // Pick a singleton only when one instance should serve the whole game.
    public partial class Singleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        // Static fields belong to the type, so all callers asking for
        // the same T see the same instance.
        [AutoStaticsCleanup]
        private static T instance;

        [AutoStaticsCleanup]
        private static bool isQuitting;

        public static T Instance
        {
            get
            {
                if (isQuitting)
                    return null;

                if (!instance)
                {
                    // A fallback starts with default fields. Place configured managers in the
                    // scene before other scripts need them.
                    var go = new GameObject(typeof(T).Name);
                    instance = go.AddComponent<T>();
                }

                return instance;
            }
        }

        private void Awake()
        {
            // A new scene may already contain another Singleton instance
            if (instance && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this as T;
            DontDestroyOnLoad(gameObject);
        }

        // A subclass may override a virtual method.
        // This optional hook is not called by Awake in this example.
        protected virtual void OnAwake() { }

        private void OnApplicationQuit()
        {
            isQuitting = true;
        }

        private void OnDestroy()
        {
            if (instance != this)
                return;

            instance = null;
        }

        // This is also a custom hook. Unity calls OnDestroy,
        // which currently only clears the shared instance.
        protected virtual void OnBeforeDestroy() { }
    }
}
