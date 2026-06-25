using System;
using UnityEngine;
using UnityEngine.UI;

namespace OreController
{
    public class OreDamageController : MonoBehaviour
    {
        #region Events
        public Action OreDamage;
        #endregion

        #region Fields
        [Header("Current Ore Related")]
        [SerializeField] private bool _oreExists;

        [Header("Ore Damage")]
        public float _currentBaseDamage;
        public float _currentDamageMultiplier;
        [SerializeField] private float _currentFinalDamage;

        [SerializeField] private int _basePlayerHits = 1;
        public int _totalPlayerExtraHits;
        [SerializeField] private int _finalPlayerHits;

        public float _finalOnHitDamage;
        #endregion

        #region Unity Callbacks
        #endregion

        #region Public Methods
        public void OreSpawned()
        {
            _oreExists = true;
        }

        public void OreDestroyed()
        {
            _oreExists = false;
        }

        public void DamageOre()
        {
            OnPlayerDamage();
            OreDamage?.Invoke();
        }
        #endregion

        #region Private Methods
        private void OnPlayerDamage()
        {
            _currentFinalDamage = _currentBaseDamage * _currentDamageMultiplier;
            _finalPlayerHits = _basePlayerHits + _totalPlayerExtraHits;

            _finalOnHitDamage = _currentFinalDamage * _finalPlayerHits;
        }
        #endregion
    }
}