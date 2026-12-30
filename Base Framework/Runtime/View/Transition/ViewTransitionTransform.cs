using DG.Tweening;
using UnityEngine;

namespace BaXoai
{
    public abstract class ViewTransitionTransform : ViewTransition
    {
        [SerializeField] protected Ease _ease = Ease.Linear;

        [SerializeField] protected bool _keepEnd = true;

        [SerializeField] protected Vector3 _valueEnd;

        [SerializeField] protected bool _keepStart = false;

        [SerializeField] protected Vector3 _valueStart;
    }
}
