using UnityEngine;

namespace BaXoai
{
    public abstract class AnimationSequenceStepRectTransform : AnimationSequenceStepAction<RectTransform>
    {
        [SerializeField] protected Vector3 _valueStart;

        [SerializeField] protected Vector3 _value;

        [SerializeField] protected bool _snapping = false;
    }
}