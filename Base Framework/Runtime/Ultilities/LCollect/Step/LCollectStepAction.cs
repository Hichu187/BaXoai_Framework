using DG.Tweening;
using UnityEngine;

namespace BaXoai
{
    public class LCollectStepAction : LCollectStep
    {
        [SerializeField]
        private AddType _addType = AddType.Append;

        [SerializeField]
        [Min(0)]
        private float _insertTime = 0.0f;

        [SerializeField]
        protected float _duration = 1.0f;

        [SerializeField]
        protected Ease _ease = Ease.Linear;

        [SerializeField]
        protected UpdateType _updateType = UpdateType.Normal;

        [SerializeField]
        protected bool _isIndependentUpdate = false;

        [SerializeField]
        [Min(0)]
        private int _loopTime = 0;

        [SerializeField]
        private LoopType _loopType = LoopType.Restart;

        public override string displayName { get { return this.ToString(); } }

        public override void Apply(LCollectItem item)
        {
            Tween tween = GetTween(item);

            tween.SetEase(_ease);
            tween.SetUpdate(_updateType, _isIndependentUpdate);
            tween.SetLoops(_loopTime, _loopType);

            switch (_addType)
            {
                case AddType.Append:
                    item.sequence.Append(tween);
                    break;
                case AddType.Join:
                    item.sequence.Join(tween);
                    break;
                case AddType.Insert:
                    item.sequence.Insert(_insertTime, tween);
                    break;
            }
        }

        protected virtual Tween GetTween(LCollectItem item)
        {
            return null;
        }
    }
}
