using UnityEngine;
using KTC.Game.Resources;
using System;
using System.Collections.Generic;

namespace KTC.Game.InGame
{
    public class SpellChecker : MonoBehaviour
    {
        /* ========== 変数 ========== */

        /// <summary>
        /// InGame入力クラス参照
        /// </summary>
        InGameInput _inGameInput = null;

        SpellData _checkData = null;

        string _dataText = null;

        uint _spellCount = 0;

        List<Action<uint>> _onSuccessCheckFuncArray = null;
        List<Action> _onFailedCheckFuncArray = null;
        List<Action> _onCompleteCheckFuncArray = null;

        void Awake()
        {
            _onSuccessCheckFuncArray = new List<Action<uint>>();
            _onFailedCheckFuncArray = new List<Action>();
            _onCompleteCheckFuncArray = new List<Action>();
        }

        public void InitializeChecker(InGameInput input)
        {
            if (input == null)
            {
                return;
            }

            _inGameInput = input;
            _inGameInput.AddOnTextFunc(OnTextFunc);
        }

        void OnDestroy()
        {
            if (_inGameInput != null)
            {
                _inGameInput.RemoveOnTextFunc(OnTextFunc);
            }
            _onSuccessCheckFuncArray = null;
            _onFailedCheckFuncArray = null;
            _onCompleteCheckFuncArray = null;
        }

        public void SetCheckData(SpellData data)
        {
            if (data.SpellName == null)
            {
                return;
            }

            ResetCheckData();

            _checkData = data;
            _dataText = data.SpellName;
            _spellCount = 0;
        }

        void ResetCheckData()
        {
            _checkData = null;
            _dataText = null;
            _spellCount = 0;
        }

        public void AddSuccessCheck(Action<uint> func)
        {
            _onSuccessCheckFuncArray.Add(func);
        }

        public void RemoveSuccessCheck(Action<uint> func)
        {
            _onSuccessCheckFuncArray.Remove(func);
        }
        public void AddFailedCheck(Action func)
        {
            _onFailedCheckFuncArray.Add(func);
        }

        public void RemoveFailedCheck(Action func)
        {
            _onFailedCheckFuncArray.Remove(func);
        }

        public void AddCompleteCheck(Action func)
        {
            _onCompleteCheckFuncArray.Add(func);
        }

        public void RemoveCompleteCheck(Action func)
        {
            _onCompleteCheckFuncArray.Remove(func);
        }

        void OnTextFunc(char character)
        {
            if (_checkData == null)
            {
                return;
            }

            if(_dataText[(int)_spellCount] == character)
            {
                foreach (Action<uint> func in _onSuccessCheckFuncArray)
                {
                    func(_spellCount);
                }

                ++_spellCount;

               if (_dataText.Length <= _spellCount)
                {
                    ResetCheckData();
                    foreach (Action func in _onCompleteCheckFuncArray)
                    {
                        func();
                    }
                }
            }
            else
            {
                foreach (Action func in _onFailedCheckFuncArray)
                {
                    func();
                }
            }
        }
    }
}