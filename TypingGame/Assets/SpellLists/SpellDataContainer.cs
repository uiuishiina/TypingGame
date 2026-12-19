using System.Collections.Generic;
using UnityEngine;


namespace KTC.Game.Resources
{
    [CreateAssetMenu(fileName = "SpellDataContainer", menuName = "Scriptable Objects/SpellDataContainer")]
    public class SpellDataContainer : ScriptableObject
    {
        [SerializeField] List<SpellData> _spellDataArray = null;

        public List<SpellData> SpellDataArray => _spellDataArray;
    }
}