#if UNITY_EDITOR

using DG.DOTweenEditor;
using UnityEditor;
using UnityEngine;

namespace BaXoai
{
    [CustomEditor(typeof(AnimationSequence))]
    public class AnimationSequenceInspector : UnityEditor.Editor
    {
        private void OnEnable()
        {
            EditorApplication.playModeStateChanged += EditorApplication_PlayModeStateChanged;
            UnityEditor.SceneManagement.PrefabStage.prefabSaving += PrefabStage_PrefabSaving;
        }

        private void OnDisable()
        {
            EditorApplication.playModeStateChanged -= EditorApplication_PlayModeStateChanged;
            UnityEditor.SceneManagement.PrefabStage.prefabSaving -= PrefabStage_PrefabSaving;

            DOTweenEditorPreview.Stop(true);
        }

        public override void OnInspectorGUI()
        {
            var sequence = (AnimationSequence)target;

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(EditorGUIUtility.IconContent("PlayButton"), GUILayout.Height(25))) sequence.Play();
                if (GUILayout.Button(EditorGUIUtility.IconContent("Animation.PrevKey"), GUILayout.Height(25))) sequence.PlayBackward();
                if (GUILayout.Button(EditorGUIUtility.IconContent("Animation.NextKey"), GUILayout.Height(25))) sequence.PlayFoward();
                if (GUILayout.Button(EditorGUIUtility.IconContent("PreMatQuad"), GUILayout.Height(25))) sequence.Stop();
                if (GUILayout.Button(EditorGUIUtility.IconContent("Animation.FirstKey"), GUILayout.Height(25))) sequence.Rewind();
                if (GUILayout.Button(EditorGUIUtility.IconContent("Animation.LastKey"), GUILayout.Height(25))) sequence.Complete();
            }

            EditorGUILayout.Space();

            DrawDefaultInspector();
        }

        private void EditorApplication_PlayModeStateChanged(PlayModeStateChange stateChanged)
        {
            DOTweenEditorPreview.Stop(true);
        }

        private void PrefabStage_PrefabSaving(GameObject prefab)
        {
            DOTweenEditorPreview.Stop(true);
        }
    }
}

#endif
