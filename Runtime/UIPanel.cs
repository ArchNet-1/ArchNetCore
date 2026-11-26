// ArchNet · Core — UI panel
// Put it on a screen of your Canvas (menu, popup, options page): Show() and Hide() fade it in
// and out, and open panels are stacked so UIPanel.CloseTop() closes the last one opened
// (the "back" action). Fades use unscaled time, so they work while the game is paused.
// Docs: https://archnet-plateform.fr/#ArchNetCore

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace ArchNet.Core
{
    [RequireComponent(typeof(CanvasGroup))]
    public class UIPanel : MonoBehaviour
    {
        static readonly List<UIPanel> _open = new List<UIPanel>();

        [SerializeField, Min(0f)] float _fadeDuration = 0.15f;
        [SerializeField] bool _startVisible;
        [SerializeField] bool _closableByBack = true;

        public UnityEvent Shown = new UnityEvent();
        public UnityEvent Hidden = new UnityEvent();

        CanvasGroup _group;
        Coroutine _fade;
        bool _initialised;

        public bool IsVisible { get; private set; }

        /// <summary>The last panel opened that the back action may close, or null.</summary>
        public static UIPanel Top
        {
            get
            {
                for (int i = _open.Count - 1; i >= 0; i--)
                    if (_open[i] != null && _open[i].isActiveAndEnabled && _open[i]._closableByBack) return _open[i];
                return null;
            }
        }

        CanvasGroup Group => _group != null ? _group : _group = GetComponent<CanvasGroup>();

        protected virtual void Awake()
        {
            if (_initialised) return; // Show() or Hide() already ran before Awake
            if (_startVisible) _open.Add(this);
            Apply(_startVisible, instant: true);
        }

        // A fade stopped by deactivation is finished at once when the panel comes back.
        protected virtual void OnEnable()
        {
            Group.alpha = IsVisible ? 1f : 0f;
            if (IsVisible && !_open.Contains(this)) _open.Add(this);
        }

        protected virtual void OnDisable() => _open.Remove(this);

        protected virtual void OnDestroy() => _open.Remove(this);

        public void Show()
        {
            _open.Remove(this);
            _open.Add(this);
            if (IsVisible) return;
            Apply(true, instant: false);
            Shown.Invoke();
        }

        public void Hide()
        {
            _open.Remove(this);
            if (!IsVisible) return;
            Apply(false, instant: false);
            Hidden.Invoke();
        }

        public void Toggle()
        {
            if (IsVisible) Hide();
            else Show();
        }

        /// <summary>Closes the last panel opened. Returns false when none is open.</summary>
        public static bool CloseTop()
        {
            UIPanel top = Top;
            if (top == null) return false;
            top.Hide();
            return true;
        }

        void Apply(bool visible, bool instant)
        {
            _initialised = true;
            IsVisible = visible;
            Group.interactable = visible;
            Group.blocksRaycasts = visible;
            if (_fade != null) StopCoroutine(_fade);
            _fade = null;
            float target = visible ? 1f : 0f;
            if (instant || _fadeDuration <= 0f || !isActiveAndEnabled || !Application.isPlaying) Group.alpha = target;
            else _fade = StartCoroutine(Fade(target));
        }

        IEnumerator Fade(float target)
        {
            float start = Group.alpha;
            for (float time = 0f; time < _fadeDuration; time += Time.unscaledDeltaTime)
            {
                Group.alpha = Mathf.Lerp(start, target, time / _fadeDuration);
                yield return null;
            }
            Group.alpha = target;
            _fade = null;
        }

        // Not named Reset: Unity sends a Reset() message to components added in the Editor.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ClearStatics() => _open.Clear();
    }
}
