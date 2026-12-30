using System.Collections.Generic;
using UnityEngine;

namespace BaXoai
{
    [System.Serializable]
    public class LCollectConfig : ScriptableObject
    {
        [Header("Spawn")]
        [SerializeField] GameObject _spawnPrefab;
        [SerializeField] float _spawnDuration = 0.5f;

        [Header("Spawn Sample (in pixel unit)")]
        [SerializeField] List<Vector3> _spawnSamplePositions;

        [SerializeField] int _spawnSampleCount = 10;

        [SerializeField] float _spawnSampleRadius = 100.0f;

        [Header("Spawn Count")]
        [SerializeField] int[] _spawnCountInput;
        [SerializeField] int[] _spawnCountOutput;

        [Header("Step")]
        [SerializeReference, SubclassSelector] LCollectStep[] _steps;

        public GameObject spawnPrefab { get { return _spawnPrefab; } }
        public float spawnDuration { get { return _spawnDuration; } }
        public List<Vector3> spawnPositions { get { return _spawnSamplePositions; } }
        public float spawnSampleRadius { get { return _spawnSampleRadius; } }
        public int[] spawnCountInput { get { return _spawnCountInput; } }
        public int[] spawnCountOutput { get { return _spawnCountOutput; } }
        public LCollectStep[] steps { get { return _steps; } }

#if UNITY_EDITOR

        [ContextMenu("Pure Random")]
        private void RandomSpawnSamplePosition()
        {
            _spawnSamplePositions = new List<Vector3>();

            for (int i = 0; i < _spawnSampleCount; i++)
            {
                _spawnSamplePositions.Add(Random.insideUnitCircle * _spawnSampleRadius);
            }
        }

        [ContextMenu("Halton Random")]
        private void RandomSpawnSamplePositionHalton()
        {
            _spawnSamplePositions = new List<Vector3>();

            LUtilsHaltonSequence.Reset();

            while (_spawnSamplePositions.Count < _spawnSampleCount)
            {
                LUtilsHaltonSequence.Increment(true, true, false);

                Vector3 position = new Vector3(-_spawnSampleRadius, -_spawnSampleRadius) + (LUtilsHaltonSequence.currentPosition * _spawnSampleRadius * 2.0f);

                if (Vector3.Distance(Vector3.zero, position) > _spawnSampleRadius)
                    continue;

                _spawnSamplePositions.Add(position);
            }
        }

        [ContextMenu("Validate Spawn Count")]
        private void ValidateSpawnCount()
        {
            Validate(_spawnCountInput);
            Validate(_spawnCountOutput);

            void Validate(int[] arr)
            {
                int last = 0;

                for (int i = 0; i < arr.Length; i++)
                {
                    arr[i] = Mathf.Max(arr[i], 1);

                    if (last >= arr[i])
                        arr[i] = last + 1;

                    last = arr[i];
                }
            }
        }

#endif

        public int GetSpawnCount(int inputCount)
        {
            // Input count must greater than one
            if (inputCount <= 0)
                return 0;

            // Spawn count config must be valid
            if (_spawnCountInput.IsNullOrEmpty() || _spawnCountOutput.IsNullOrEmpty())
            {
                LDebug.Log<LCollectConfig>("Spawn count config is invalid!");
                return 0;
            }

            int countIndex = _spawnCountOutput.Length - 1;

            for (int i = 0; i < _spawnCountInput.Length; i++)
            {
                if (inputCount <= _spawnCountInput[i])
                {
                    countIndex = i;
                    break;
                }
            }

            int inputMin = _spawnCountInput.GetClamp(countIndex - 1);
            int inputMax = _spawnCountInput.GetClamp(countIndex);

            int outputMin = _spawnCountOutput.GetClamp(countIndex - 1);
            int outputMax = _spawnCountOutput.GetClamp(countIndex);

            if (inputMin >= inputMax)
                return outputMax;
            else
                return Mathf.RoundToInt(Mathf.Lerp(outputMin, outputMax, Mathf.InverseLerp(inputMin, inputMax, inputCount)));
        }
    }
}
