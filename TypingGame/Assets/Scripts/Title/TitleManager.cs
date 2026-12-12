using Assets.Scripts.Utility.StaticObjects;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace KTC.Title
{
    public class TitleManager : MonoBehaviour
    {

        /* == 外部参照変数 == */

        StaticSceneManager _staticSceneManager = null;

        [Header("StartPanel参照")]

        [SerializeField] TitleModal _startModel = null;
        [SerializeField] Button     _startButton = null;
        [SerializeField] Button     _settingButton = null;
        [SerializeField] Button     _quitButton = null;

        const float MAX_START_SEQUENCE_INTERVAL = 5.0f;
        [SerializeField, Range(0f, MAX_START_SEQUENCE_INTERVAL)] float _startSequenceInterval = 0.0f;

        [Header("SettingPanel参照")]

        [SerializeField] TitleModal _settingModel = null;
        [SerializeField] Button     _closeSettingButton = null;

        [Header("QuitPanel参照")]

        [SerializeField] TitleModal _quitModel = null;
        [SerializeField] Button     _yesButton = null;
        [SerializeField] Button     _noButton = null;

        /* == 内部変数 == */

        private void Start()
        {
            InitPanelSetting();
            InitButtonSetting();

            _staticSceneManager = StaticSceneManager.Instance_;
        }

        /// <summary>
        /// ボタン設定初期化
        /// </summary>
        void InitButtonSetting()
        {
            //  Start
            _startButton.onClick.AddListener(() => {
                _startModel.CloseAnimation(() => 
                {
                    _staticSceneManager.LoadScene("FeatureScene");
                });
            });
            
            _settingButton.onClick.AddListener(() => {
                _settingModel.OpenAnimation();
            });

            _quitButton.onClick.AddListener(() => {
                _quitModel.OpenAnimation();
            });

            //  Setting
            _closeSettingButton.onClick.AddListener(() => {
                _settingModel.CloseAnimation();
            });

            //  Quit
            _yesButton.onClick.AddListener(() => {

                /*ゲーム終了処理*/
                #if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
                #else
                    Application.Quit();
                #endif

            });
            _noButton.onClick.AddListener(() => {
                _quitModel.CloseAnimation();
            });
        }

        /// <summary>
        /// Panel設定初期化
        /// </summary>
        void InitPanelSetting()
        {
            Sequence startSequence = DOTween.Sequence();
            startSequence.AppendInterval(_startSequenceInterval);
            startSequence.AppendCallback(
                    () => {
                        _startModel.OpenAnimation();
                    }
                );
            startSequence.Play();
        }
    }
}