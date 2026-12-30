using DG.Tweening;
using System;
using UnityEngine;

namespace BaXoai
{
    [Serializable]
    public class PopupAnimation
    {
        public virtual string displayName { get; }

        [MinMaxRange(0.0f, 1.0f)]
        [SerializeField] Vector2 _durationRange = new Vector2(0.0f, 1.0f);

        public void Apply(Popup popup, Sequence sequence)
        {
            float animDuration = popup.openDuration * (_durationRange.y - _durationRange.x);
            float animDelay = popup.openDuration * _durationRange.x;

            Tween tween = GetTween(popup, Mathf.Max(animDuration, 0.01f));

            if (animDelay > 0.0f)
                sequence.Insert(animDelay, tween);
            else
                sequence.Join(tween);
        }

        protected virtual Tween GetTween(Popup popup, float duration)
        {
            return null;
        }
    }
}
