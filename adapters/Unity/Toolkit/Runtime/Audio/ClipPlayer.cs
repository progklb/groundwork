using System.Collections.Generic;
using Groundwork.Foundation;
using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>
    /// Plays clips from a bank. Other banks can be put on top for a while, such as gravel instead of grass, and the newest one wins.
    /// </summary>
    [AddComponentMenu("Groundwork/Audio/Clip Player"), RequireComponent(typeof(AudioSource))]
    public sealed class ClipPlayer : MonoBehaviour
    {
        [Tooltip("Played when no other bank is on top.")]
        public ClipBank Bank;
        public bool PlaysAtStart;

        private readonly List<ClipBank> _onTop = new List<ClipBank>();
        private readonly Dictionary<ClipBank, ShuffleBag<AudioClip>> _shuffled = new Dictionary<ClipBank, ShuffleBag<AudioClip>>();
        private AudioSource _source;
        private ClipBank _listed;
        private int _next;
        private float _wait;

        /// <summary>The bank that plays now.</summary>
        public ClipBank Current => _onTop.Count > 0 ? _onTop[_onTop.Count - 1] : Bank;

        /// <summary>Whether it goes on to the next clip by itself.</summary>
        public bool IsLooping { get; private set; }

        /// <summary>Uses this bank until it is removed.</summary>
        public void Push(ClipBank bank) { if (bank != null) _onTop.Add(bank); }

        /// <summary>Removes a bank, also when others are on top of it by now.</summary>
        public void Remove(ClipBank bank)
        {
            int at = _onTop.LastIndexOf(bank);
            if (at >= 0) _onTop.RemoveAt(at);
        }

        /// <summary>Plays the next clip of the current bank, and keeps going if the bank loops.</summary>
        public void Play()
        {
            var bank = Current;
            IsLooping = bank != null && bank.Loops && bank.Clips.Length > 0;
            if (bank == null || bank.Clips.Length == 0) return;

            var clip = Next(bank);
            _source.pitch = 1f + Random.Range(-bank.PitchVariation, bank.PitchVariation);
            _source.PlayOneShot(clip, bank.Volume);
            _wait = bank.Interval > 0f ? bank.Interval : clip.length / _source.pitch + bank.Pause;
        }

        /// <summary>Stops after the clip that plays now, or at once.</summary>
        public void Stop(bool atOnce = false)
        {
            IsLooping = false;
            if (atOnce) _source.Stop();
        }

        private void Awake() => _source = GetComponent<AudioSource>();
        private void Start() { if (PlaysAtStart) Play(); }
        private void OnDisable() => IsLooping = false;

        private void Update()
        {
            if (!IsLooping) return;
            _wait -= Time.deltaTime;
            if (_wait > 0f) return;
            float late = _wait;
            Play();
            _wait = Mathf.Max(0f, _wait + late); // keeps the rhythm steady on any frame rate
        }

        private AudioClip Next(ClipBank bank)
        {
            if (bank.Order == ClipBank.PlayOrder.AsListed)
            {
                if (bank != _listed) { _listed = bank; _next = 0; }
                return bank.Clips[_next++ % bank.Clips.Length];
            }
            // A new bag when the number of clips was changed in the Inspector.
            if (!_shuffled.TryGetValue(bank, out var bag) || bag.Count != bank.Clips.Length)
                _shuffled[bank] = bag = new ShuffleBag<AudioClip>(bank.Clips, new Rng(Random.Range(int.MinValue, int.MaxValue)));
            return bag.Next();
        }
    }
}
