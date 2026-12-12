using UnityEngine;
using UnityEngine.InputSystem;

namespace KTC.Game.InGame
{

    [RequireComponent(typeof(InGameInput))]
    public class GameManager : MonoBehaviour
    {
        bool _isPouse = false;

        InGameInput _inGameInput = null;

        private void Start()
        {
            _inGameInput = GetComponent<InGameInput>();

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
