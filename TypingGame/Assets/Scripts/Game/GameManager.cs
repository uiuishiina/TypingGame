using UnityEngine;
using UnityEngine.InputSystem;

namespace KTC.Game.InGame
{

    [RequireComponent(typeof(InGameInput))]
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

        /* ========== 関数 ========== */

        private void Start()
        {
            _inGameInput = GetComponent<InGameInput>();
            _uiManager = FindFirstObjectByType<GameUiManager>();

            if(_uiManager == null)
            {
                Debug.LogError("GameManager Start() Error : _uiManager Not Found");
                return;
            }


            _uiManager.InitializeUI(_inGameInput);
            _inGameInput.AddOnPouseFunc(OnPouse);
        }

        private void OnDestroy()
        {
            _inGameInput.RemoveOnPouseFunc(OnPouse);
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
