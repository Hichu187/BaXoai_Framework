using DG.Tweening;
using UnityEngine;

namespace BaXoai
{
    public abstract class AnimationSequenceStepAction<T> : AnimationSequenceStep where T : class
    {
        [SerializeField] private AddType _addType = AddType.Append;

        [Min(0)]
        [SerializeField] private float _insertTime = 0.0f;

        [SerializeField] protected bool _isSelf = true;

        [SerializeField] protected T _owner;

        [SerializeField] protected bool _isSpeedBased = false;

        [Min(0.01f)]
        [SerializeField] protected float _duration = 1.0f;

        [SerializeField] protected Ease _ease = Ease.Linear;

        [SerializeField] protected UpdateType _updateType = UpdateType.Normal;

        [SerializeField] protected bool _isIndependentUpdate = false;

        [Min(0)]
        [SerializeField] private int _loopTime = 0;

        [SerializeField] private LoopType _loopType = LoopType.Restart;

        [SerializeField] protected bool _relative = true;

        [SerializeField] protected bool _changeStartValue = false;
        
        public override void AddToSequence(AnimationSequence animationSequence)
        {
            if (!Application.isPlaying)
            {
                switch (_addType)
                {
                    case AddType.Append:
                        animationSequence.sequence.Append(GetResetTween(animationSequence));
                        break;
                    case AddType.Join:
                        animationSequence.sequence.Join(GetResetTween(animationSequence));
                        break;
                    case AddType.Insert:
                        animationSequence.sequence.Insert(_insertTime, GetResetTween(animationSequence));
                        break;
                }
            }

            Tween tween = GetTween(animationSequence);

            tween.SetEase(_ease);
            tween.SetUpdate(_updateType, _isIndependentUpdate);
            tween.SetLoops(_loopTime, _loopType);

            switch (_addType)
            {
                case AddType.Append:
                    animationSequence.sequence.Append(tween);
                    break;
                case AddType.Join:
                    animationSequence.sequence.Join(tween);
                    break;
                case AddType.Insert:
                    animationSequence.sequence.Insert(_insertTime, tween);
                    break;
            }
        }

        protected virtual Tween GetTween(AnimationSequence animationSequence)
        {
            return null;
        }

        protected virtual Tween GetResetTween(AnimationSequence animationSequence)
        {
            return null;
        }
    }
}