using UnityEngine;

namespace BaXoai
{
    public class UIButtonLoadScene : UIButtonBase
    {
        [Header("Config")]
        [SerializeField] private int _sceneIndex;

        public override void Button_OnClick()
        {
            base.Button_OnClick();

            //SceneLoaderHelper.Load(_sceneIndex);
        }
    }
}