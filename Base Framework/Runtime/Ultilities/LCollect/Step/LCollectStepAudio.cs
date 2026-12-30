using DG.Tweening;
using UnityEngine;

namespace BaXoai
{
    public class LCollectStepAudio : LCollectStep
    {
        [SerializeField]
        private bool _isInserted;

        [SerializeField, Min(0f)]
        private float _insertTime;

        [SerializeField]
        private AudioConfig _audio;

        public override string displayName { get { return "Audio"; } }

        public override void Apply(LCollectItem item)
        {
            if (_isInserted)
                item.sequence.InsertCallback(_insertTime, () => { AudioManager.Play(_audio); });
            else
                item.sequence.AppendCallback(() => { AudioManager.Play(_audio); });
        }
    }
}
