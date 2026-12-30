using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace BaXoai
{
    public class AnimationSequence : MonoCached
    {
        [Serializable, Flags]
        public enum Callback
        {
            OnStart = 1 << 1,
            OnPlay = 1 << 2,
            OnUpdate = 1 << 3,
            OnStep = 1 << 4,
            OnComplete = 1 << 5,
            OnRewind = 1 << 6,
        }

        [Serializable, Flags]
        public enum ActionOnEnable
        {
            Restart = 1 << 1,
            Complete = 1 << 2,
            PlayFoward = 1 << 3,
            PlayBackwards = 1 << 4,
        }

        [Serializable, Flags]
        public enum ActionOnDisable
        {
            Kill = 1 << 1,
            Pause = 1 << 2,
        }

        [Header("Steps")]
        [SerializeReference, SubclassSelector] AnimationSequenceStep[] _steps = new AnimationSequenceStep[0];

        [Header("Settings")]
        [SerializeField] private bool _isAutoKill = true;

        [SerializeField] private ActionOnEnable _actionOnEnable;

        [SerializeField] private ActionOnDisable _actionOnDisable;

        [Min(-1)]
        [SerializeField] private int _loopCount;

        [SerializeField] private LoopType _loopType;

        [SerializeField] protected UpdateType _updateType = UpdateType.Normal;

        [SerializeField] protected bool _isIndependentUpdate = false;

        [SerializeField] private float _delay;

        private Sequence _sequence;

        private RectTransform _rectTransform;

        private Graphic _graphic;

        public RectTransform rectTransform
        {
            get
            {
                if (_rectTransform == null)
                    _rectTransform = GetComponent<RectTransform>();

                return _rectTransform;
            }
        }

        public Graphic graphic
        {
            get
            {
                if (_graphic == null)
                    _graphic = GetComponent<Graphic>();

                return _graphic;
            }
        }

        public Sequence sequence
        {
            get
            {
                InitSequence();

                return _sequence;
            }
        }

        private void OnDestroy()
        {
            _sequence?.Kill();
        }

        private void OnEnable()
        {
            // If no action flagged on enable, we shouldn't init sequence
            if(_actionOnEnable != 0)
                InitSequence();

            if (_actionOnEnable.HasFlag(ActionOnEnable.Complete))
                _sequence?.Complete();

            if (_actionOnEnable.HasFlag(ActionOnEnable.Restart))
                _sequence?.Restart();

            if (_actionOnEnable.HasFlag(ActionOnEnable.PlayFoward))
                _sequence?.PlayForward();

            if (_actionOnEnable.HasFlag(ActionOnEnable.PlayBackwards))
                _sequence?.PlayBackwards();
        }

        private void OnDisable()
        {
            if (_actionOnDisable.HasFlag(ActionOnDisable.Pause))
                _sequence?.Pause();

            if (_actionOnDisable.HasFlag(ActionOnDisable.Kill))
                _sequence?.Kill();
        }

        private void InitSequence()
        {
            if (_sequence.IsActive())
                return;

            _sequence?.Kill();
            _sequence = DOTween.Sequence();

            for (int i = 0; i < _steps.Length; i++)
            {
                _steps[i].AddToSequence(this);
            }

            _sequence.SetAutoKill(_isAutoKill);

            _sequence.SetLoops(_loopCount, _loopType);

            _sequence.SetDelay(_delay);

            _sequence.SetUpdate(_updateType, _isIndependentUpdate);
        }

        [ContextMenu("Play")]
        public void Play()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                _sequence?.Restart();

                InitSequence();

                DG.DOTweenEditor.DOTweenEditorPreview.PrepareTweenForPreview(_sequence);
                DG.DOTweenEditor.DOTweenEditorPreview.Start();

                return;
            }
#endif
            _sequence?.Play();
        }

        public void Restart()
        {
            _sequence?.Restart();
        }

#if UNITY_EDITOR

        [ContextMenu("Play Backward")]
        internal void PlayBackward()
        {
            _sequence?.PlayBackwards();
        }

        [ContextMenu("Play Foward")]
        internal void PlayFoward()
        {
            _sequence?.PlayForward();
        }

        [ContextMenu("Stop")]
        internal void Stop()
        {
            DG.DOTweenEditor.DOTweenEditorPreview.Stop(true);

            _sequence?.Kill();
            _sequence = null;
        }

        [ContextMenu("Rewind")]
        internal void Rewind()
        {
            _sequence?.Rewind();
        }

        [ContextMenu("Complete")]
        internal void Complete()
        {
            _sequence?.Complete();
        }

#endif
    }
}