using UnityEngine;
using UnityEngine.InputSystem;
using KTC.Game.Resources;

namespace KTC.Game.InGame
{

    [RequireComponent(typeof(InGameInput),typeof(SpellChecker))]
    public class GameManager : MonoBehaviour
    {

        /* ========== 変数 ========== */

        /// <summary>
        /// ポーズフラグ
        /// </summary>
        bool _isPouse = false;

        /// <summary>
        /// InGame入力取得クラス
        /// </summary>
        InGameInput _inGameInput = null;

        /// <summary>
        /// GameUIManager
        /// </summary>
        GameUiManager _uiManager = null;

        /// <summary>
        /// SpellChecker
        /// </summary>
        SpellChecker _spellChecker = null;

        public SpellDataContainer container_;

        /* ========== 関数 ========== */

        private void Start()
        {
            _inGameInput = GetComponent<InGameInput>();
            _uiManager = FindFirstObjectByType<GameUiManager>();
            _spellChecker = GetComponent<SpellChecker>();

            if (_uiManager == null)
            {
                Debug.LogError("GameManager Start() Error : _uiManager Not Found");
                return;
            }

            _uiManager.InitializeUI(_inGameInput);
            _spellChecker.InitializeChecker(_inGameInput);
            _inGameInput.AddOnPouseFunc(OnPouse);

            _spellChecker.SetCheckData(container_.SpellDataArray[0]);
            _uiManager.SetSpellText(container_.SpellDataArray[0].SpellName);

            _spellChecker.AddSuccessCheck(test);
            _spellChecker.AddFailedCheck(testf);
            _spellChecker.AddCompleteCheck(testc);

        }

        void test(uint a)
        {
            Debug.Log("S");
            _uiManager.OnSuccess(a);
        }
        void testf()
        {
            Debug.Log("F");
        }

        void testc()
        {
            Debug.Log("Complete");

            _spellChecker.SetCheckData(container_.SpellDataArray[0]);
            _uiManager.SetSpellText(container_.SpellDataArray[0].SpellName);
        }

        private void OnDestroy()
        {
            _inGameInput.RemoveOnPouseFunc(OnPouse);
            _spellChecker.RemoveSuccessCheck(test);
            _spellChecker.RemoveFailedCheck(testf);
            _spellChecker.RemoveCompleteCheck(testc);

            _inGameInput = null;
        }

        public InGameInput GetInGameInput()
        {
            return _inGameInput;
        }

        private void OnPouse(InputAction.CallbackContext context)
        {
            _isPouse = !_isPouse;
        }
    }
}
