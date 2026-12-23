using System;
using System.Reflection;
using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>How a <see cref="Singleton{T}"/> comes and goes. Without this, it lives and dies with its scene.</summary>
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class SingletonOptionsAttribute : Attribute
    {
        /// <summary>Makes a new object when something asks for it and no scene has one.</summary>
        public bool CreatesItself;

        /// <summary>Stays when another scene is loaded. It moves to the top of the hierarchy, because Unity only keeps objects there.</summary>
        public bool SurvivesScenes;
    }

    /// <summary>
    /// A component that there is one of, such as a music player, and that everything can reach through <see cref="Instance"/>.
    /// Use <see cref="Setup"/> and <see cref="Teardown"/> instead of Awake and OnDestroy. A second one removes its whole game object.
    /// </summary>
    public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
    {
        private static readonly SingletonOptionsAttribute Options = typeof(T).GetCustomAttribute<SingletonOptionsAttribute>() ?? new SingletonOptionsAttribute();
        private static T _instance;

        /// <summary>
        /// The one there is, and ready to use, even if its Awake is still to come. It is null when there is none, and once the
        /// game is closing.
        /// </summary>
        public static T Instance
        {
            get
            {
                if (_instance != null) return _instance;
                if (!Application.isPlaying) return FindAnyObjectByType<T>(); // for editor tools, so nothing is set up
                if (PlaySession.IsEnding) return null;

                var found = FindAnyObjectByType<T>();
                if (found != null) found.Claim();
                else if (Options.CreatesItself) new GameObject(typeof(T).Name).AddComponent<T>(); // which wakes up and claims its place
                return _instance;
            }
        }

        /// <summary>Whether there is one now. Unlike <see cref="Instance"/> it never makes one, so ask this in OnDisable and OnDestroy.</summary>
        public static bool Exists => _instance != null;

        /// <summary>Called once, before anything else can use it.</summary>
        protected virtual void Setup() { }

        /// <summary>Called when it is destroyed. A second one that was removed never gets this, or <see cref="Setup"/>.</summary>
        protected virtual void Teardown() { }

        protected virtual void Awake()
        {
            if (_instance == this) return; // something asked for it before it woke up
            if (_instance == null) { Claim(); return; }

            // Coming back to a scene that has one is normal when the first one stayed.
            if (!Options.SurvivesScenes) Debug.LogWarning($"There already is a {typeof(T).Name}, so the one on {name} is removed.", _instance);
            gameObject.SetActive(false); // so that its other components don't run until it is gone
            Destroy(gameObject);
        }

        protected virtual void OnDestroy()
        {
            if (!ReferenceEquals(_instance, this)) return;
            Teardown();
            _instance = null;
        }

        private void Claim()
        {
            _instance = (T)this;
            if (Options.SurvivesScenes)
            {
                transform.SetParent(null);
                DontDestroyOnLoad(gameObject);
            }
            Setup();
        }
    }
}
