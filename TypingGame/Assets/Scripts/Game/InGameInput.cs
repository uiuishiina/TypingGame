using Assets.Scripts.Utility.StaticObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace KTC.Game.InGame
{
    /// <summary>
    /// ゲーム中入力取得クラス
    /// </summary>
    /// <details>ゲームにかかわる入力を全て扱う</details>
    public class InGameInput : MonoBehaviour
    {
        /* ========== 変数 ========== */

        /// <summary>
        /// ImputManager参照
        /// </summary>
        StaticInputManager _staticInput = null;

        /// <summary>
        /// キーボード参照
        /// </summary>
        Keyboard _keyboard = null;

        /// <summary>
        /// キーボードNullチェックメソッド
        /// </summary>
        bool HasKeyboard => _keyboard != null;

        /// <summary>
        /// 文字キー入力時関数配列
        /// </summary>
        List<Action<char>> _onTextFuncArray = null;
        
        /// <summary>
        /// ポーズアクション参照
        /// </summary>
        InputAction _onPouse = null;

        /// <summary>
        /// ポーズアクション時関数配列
        /// </summary>
        List<Action<InputAction.CallbackContext>> _onPouseFuncArray = null;

        /* ========== 関数 ========== */

        private void Awake()
        {
            _onTextFuncArray = new List<Action<char>>();
            _onPouseFuncArray = new List<Action<InputAction.CallbackContext>>();
        }

        private void Start()
        {
            _staticInput = StaticInputManager.Instance_;
            if (_staticInput == null)
            {
                Debug.LogError("InGameInput Start() Error : StaticInput Not Found");
                return;
            }

            _onPouse = _staticInput.GetInputAction(MapName.Player, "Pouse");
            if (_onPouse == null)
            {
                Debug.LogError("InGameInput Start() Error : Pouse Action Not Found");
                return;
            }
            _onPouse.performed += OnPouse;

            _keyboard = _staticInput.GetKeyboard();
            if (!HasKeyboard)
            {
                Debug.LogError("InGameInput Start() Error : Keyboard Not Found");
                return;
            }

            _keyboard.onTextInput += OnTextInput;

        }

        private void OnDestroy()
        {
            if (HasKeyboard)
            {
                _keyboard.onTextInput -= OnTextInput;
            }
            _onTextFuncArray = null;
            _onPouseFuncArray = null;
        }

        public StaticInputManager GetStaticInputManager()
        {
            return _staticInput;
        }

        /// <summary>
        /// 文字キー入力取得関数
        /// </summary>
        /// <param name="character">キーボードで入力された文字</param>
        /// <details>` Enter `などは文字として認識されないが呼ばれはする</details>
        private void OnTextInput(char character)
        {
            foreach (var func in _onTextFuncArray)
            {
                func(character);
            }
        }

        /// <summary>
        /// ポーズアクション取得関数
        /// </summary>
        /// <param name="context">InputAction詳細情報</param>
        private void OnPouse(InputAction.CallbackContext context)
        {
            foreach (var func in _onPouseFuncArray)
            {
                func(context);
            }
        }

        /// <summary>
        /// 文字キー入力時関数追加
        /// </summary>
        /// <param name="func">追加する関数</param>
        public void AddOnTextFunc(Action<char> func)
        {
            if (_onTextFuncArray == null)
            {
                return;
            }
            _onTextFuncArray.Add(func);
        }

        /// <summary>
        /// 文字キー入力時関数削除
        /// </summary>
        /// <param name="func">削除する関数</param>
        public void RemoveOnTextFunc(Action<char> func)
        {
            if(_onTextFuncArray == null)
            {
                return;
            }
            _onTextFuncArray.Remove(func);
        }


        /// <summary>
        /// ポーズアクション時関数追加
        /// </summary>
        /// <param name="func">追加する関数</param>
        public void AddOnPouseFunc(Action<InputAction.CallbackContext> func)
        {
            if (_onPouseFuncArray == null)
            {
                return;
            }
            _onPouseFuncArray.Add(func);
        }

        /// <summary>
        /// ポーズアクション時関数削除
        /// </summary>
        /// <param name="func">削除する関数</param>
        public void RemoveOnPouseFunc(Action<InputAction.CallbackContext> func)
        {
            if (_onPouseFuncArray == null)
            {
                return;
            }
            _onPouseFuncArray.Remove(func);
        }

    }

}