using UnityEngine;

namespace KTC.Game.Resources
{ 
    [CreateAssetMenu(fileName = "SpellData", menuName = "Scriptable Objects/SpellData")]
    public class SpellData : ScriptableObject
    {
        [SerializeField] string _spellName = null;
        public string SpellName => _spellName.ToLowerInvariant();

    }
}
