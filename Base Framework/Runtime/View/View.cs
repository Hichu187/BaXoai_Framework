using UnityEngine;
using DG.Tweening;
using UnityEngine.Events;
using Cysharp.Threading.Tasks;
using System.Threading;

namespace BaXoai
{
    [RequireComponent(typeof(CanvasGroup))]
    public class View : MonoCached
    {
        [Header("Config")]
        [Min(0f)]
        [SerializeField] private float _openDuration = 0.3f;

        [Min(0f)]
        [SerializeField] private float _closeDuration = 0.3f;

        [Header("Extra")]
        [SerializeReference, SubclassSelector] private ViewExtra[] _extras = new ViewExtra[0];

        [SerializeField] private bool _hideOnBlock = false;

        [Header("Transition")]
        [SerializeField] private ViewTransitionEntity[] _transitionEntities;

        [Header("Event")]
        [SerializeField] private UnityEvent _onOpenStart;
        [SerializeField] private UnityEvent _onOpenEnd;
        [SerializeField] private UnityEvent _onCloseStart;
        [SerializeField] private UnityEvent _onCloseEnd;
        [SerializeField] private UnityEvent _onShowStart;
        [SerializeField] private UnityEvent _onShowEnd;
        [SerializeField] private UnityEvent _onHideStart;
        [SerializeField] private UnityEvent _onHideEnd;

        private CancellationTokenSource _cancelToken;

        private Sequence _sequence;

        private CanvasGroup _canvasGroup;

        public Sequence sequence { get { return _sequence; } }

        public UnityEvent onOpenStart { get { return _onOpenStart; } }
        public UnityEvent onOpenEnd { get { return _onOpenEnd; } }
        public UnityEvent onCloseStart { get { return _onCloseStart; } }
        public UnityEvent onCloseEnd { get { return _onCloseEnd; } }
        public UnityEvent onShowStart { get { return _onShowStart; } }
        public UnityEvent onShowEnd { get { return _onShowEnd; } }
        public UnityEvent onHideStart { get { return _onHideStart; } }
        public UnityEvent onHideEnd { get { return _onHideEnd; } }

        public bool interactable { get { return _canvasGroup.interactable; } set { _canvasGroup.interactable = value; } }

        public bool hideOnBlock { get { return _hideOnBlock; } }

        #region MonoBehaviour

        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
        }

        public bool Interactable() => _canvasGroup.interactable;

        private void OnDestroy()
        {
            // Cancel token
            _cancelToken?.Cancel();
            _cancelToken?.Dispose();

            // Kill tweens
            _sequence?.Kill();
        }

        #endregion

        #region Function -> Private

        [ContextMenu("Get Transition Entities")]
        private void GetTransitionEntities()
        {
            _transitionEntities = GetComponentsInChildren<ViewTransitionEntity>(true);
        }

        private void ConstructSequence()
        {
            if (_sequence != null)
                return;

            _sequence = DOTween.Sequence();

            if (_extras.IsNullOrEmpty() && _transitionEntities.IsNullOrEmpty())
            {
                _sequence.AppendInterval(1.0f);
            }
            else
            {
                for (int i = 0; i < _extras.Length; i++)
                    _extras[i].Apply(this);

                for (int i = 0; i < _transitionEntities.Length; i++)
                    _transitionEntities[i].Apply(this);
            }

            _sequence.SetUpdate(true);
            _sequence.SetAutoKill(false);
        }

        private async UniTask ProcessOpen(bool isShow)
        {
            // Handle cancel token
            _cancelToken?.Cancel();
            _cancelToken = new CancellationTokenSource();

            ConstructSequence();

            // Open start callback
            if (isShow)
                _onShowStart?.Invoke();
            else
                _onOpenStart?.Invoke();

            // Active object when open (in case it hidden before)
            gameObjectCached.SetActive(true);

            _canvasGroup.interactable = false;

            if (_openDuration > 0.0f)
            {
                _sequence.timeScale = 1.0f / _openDuration;

                _sequence.Complete();
                _sequence.Restart();
                _sequence.Play();

                await UniTask.WaitForSeconds(_openDuration, true, cancellationToken: _cancelToken.Token);
            }
            else
            {
                _sequence.Complete();
            }

            // Open end callback
            if (isShow)
                _onShowEnd?.Invoke();
            else
                _onOpenEnd?.Invoke();

            _canvasGroup.interactable = true;
        }

        private async UniTask ProcessClose(bool isHiding)
        {
            // Handle cancel token
            _cancelToken?.Cancel();
            _cancelToken = new CancellationTokenSource();

            ConstructSequence();

            // Close start callback
            if (isHiding)
                _onHideStart?.Invoke();
            else
                _onCloseStart?.Invoke();

            _canvasGroup.interactable = false;

            if (_closeDuration > 0.0f)
            {
                _sequence.timeScale = 1.0f / _closeDuration;

                _sequence.Complete();
                _sequence.PlayBackwards();

                await UniTask.WaitForSeconds(_closeDuration, true, cancellationToken: _cancelToken.Token);
            }
            else
            {
                _sequence.Rewind();
            }

            if (isHiding)
            {
                _onHideEnd?.Invoke();

                gameObjectCached.SetActive(false);
            }
            else
            {
                _onCloseEnd?.Invoke();
            }
        }

        #endregion

        #region Function -> Public

        public void Open()
        {
            ProcessOpen(false).Forget();
        }

        public void Close()
        {
            ProcessClose(false).Forget();
        }

        public void Reveal()
        {
            _canvasGroup.interactable = true;

            if (_hideOnBlock)
                ProcessOpen(true).Forget();
        }

        public void Block()
        {
            _canvasGroup.interactable = false;

            if (_hideOnBlock)
                ProcessClose(true).Forget();
        }

        #endregion
    }
}