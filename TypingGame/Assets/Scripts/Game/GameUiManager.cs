using System.Globalization;
using TMPro;
using UnityEngine;

namespace KTC.Game.InGame
{
    public class GameUiManager : MonoBehaviour
    {

        /* ========== 変数 ========== */

        /// <summary>
        /// 入力文字出力
        /// </summary>
        [SerializeField] TextMeshProUGUI _onTextUI = null;

        /// <summary>
        /// リマインドテキスト出力
        /// </summary>
        [SerializeField] TextMeshProUGUI _remindTextUI = null;

        [SerializeField] TextMeshProUGUI _spellText = null;

        public Color32 befor_ = new Color32(0, 0, 0, 1);
        public Color32 aftore_ = new Color32(0, 0, 0, 1);

        /// <summary>
        /// リマインドテキストフォーマット
        /// </summary>
        private const string RemindFormat = "{0}{1}";

        /// <summary>
        /// リマインドテキストサイズ
        /// </summary>
        [SerializeField] int _remindTextLenght = 0;

        /// <summary>
        /// InGame入力クラス参照
        /// </summary>
        InGameInput _inGameInput = null;

        /// <summary>
        /// UI初期化クラス
        /// </summary>
        /// <param name="input">InGame入力クラス参照</param>
        public void InitializeUI(InGameInput input)
        {
            if(input == null)
            {
                return;
            }

            _inGameInput = input;
            _inGameInput.AddOnTextFunc(OnTextFunc);
           
        }

        /// <summary>
        /// 文字キー入力時関数
        /// </summary>
        /// <param name="character">入力された文字</param>
        void OnTextFunc(char character)
        {
            if(_onTextUI == null)
            {
                return;
            }

            //  テキストとして表示できる英数字なら許可
            if(char.IsLetterOrDigit(character))
            {
                _onTextUI.text = character.ToString();

                AddRemindText(character);
            }   
        }

        /// <summary>
        /// リマインドテキスト追加関数
        /// </summary>
        /// <param name="character">入力された文字</param>
        void AddRemindText(char character)
        {
            if(
                _remindTextUI == null ||
                _onTextUI == null
                )
            {
                return;
            }

            string beforeStr = _remindTextUI.text;
            string remind = string.Format(
                RemindFormat,
                beforeStr,
                character.ToString()
            );

            if (remind.Length > _remindTextLenght)
            {
                remind = remind.Substring(remind.Length - _remindTextLenght);
            }

            _remindTextUI.text = remind;
        }

        private void OnDestroy()
        {
            if (_inGameInput != null)
            {
                _inGameInput.RemoveOnTextFunc(OnTextFunc);
            }

            _onTextUI = null;
            _remindTextUI = null;
        }

        public void SetSpellText(string text)
        {
            if(
                _spellText == null ||
                text == null
                )
            {
                return;
            }

            _spellText.text = text;
            ResetSpellText();
        }

        public void ResetSpellText()
        {

            TMP_TextInfo textInfo = _spellText.textInfo;

            foreach(TMP_CharacterInfo charInfo in textInfo.characterInfo)
            {
                UpdateTextColor(textInfo, charInfo, befor_);
            }

            _spellText.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);

            _spellText.ForceMeshUpdate();
        }

        public void OnSuccess(uint value)
        {

            TMP_TextInfo textInfo = _spellText.textInfo;

            TMP_CharacterInfo charInfo = textInfo.characterInfo[(int)value];

            UpdateTextColor(textInfo, charInfo, aftore_);

            _spellText.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);

            _spellText.ForceMeshUpdate();
        }

        void UpdateTextColor(
            TMP_TextInfo TextInfo,
            TMP_CharacterInfo charInfo,
            Color32 updateColor
            )
        {
            if (!charInfo.isVisible)
            {
                return;
            }

            int materialIndex = charInfo.materialReferenceIndex;
            int vertexIndex = charInfo.vertexIndex;

            Color32[] colors = TextInfo.meshInfo[materialIndex].colors32;

            for (int j = 0; j < 4; j++)
            {
                colors[vertexIndex + j] = updateColor;
            }
        }
    }
}
