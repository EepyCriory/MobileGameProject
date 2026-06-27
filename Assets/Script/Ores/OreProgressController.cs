using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

namespace OreController
{
	public class OreProgressController : MonoBehaviour
	{
		#region Properties
		public Action OreTierUpdate;
		public Action PickaxeTierUpdate;
		#endregion

		#region Fields
		[Header("Ore Stats")]
		public int _currentOreTier;
		public int _currentThreshold;
        public int _totalOreDestroyedValue;

		[Header("Player Stats")]
		public int _currentBaseDamage;
		public string _currentPickaxeTier;

		[Header("Pickaxe Upgrades")]
		[SerializeField] private bool _canCopperUpgrade;
		[SerializeField] private bool _canIronUpgrade;
		[SerializeField] private bool _canDiamondUpgrade;

		[SerializeField] private int _copperDestroyed;
		[SerializeField] private int _ironDestroyed;
		[SerializeField] private int _diamondDestroyed;
		public int _destroyProgress;
		public string  _destroyOre;

		#endregion

		#region Unity Callbacks
		void Start()
		{
			_currentBaseDamage = 1;
			_currentOreTier = 0;
			_totalOreDestroyedValue = 0;
			_currentPickaxeTier = "Stone";
		}

		void Update()
		{

		}
		#endregion

		#region Public Methods
		public void OreDestroyed(int oreValue, string oreType)
		{
			_totalOreDestroyedValue += oreValue;
			OreTierUpgrade();
			PickaxeTierUpgrade(oreType);
			PickaxeProgress();
			OreTierUpdate?.Invoke();
            PickaxeTierUpdate?.Invoke();
		}
		#endregion

		#region Private Methods
		private void OreTierUpgrade()
		{
			if (_totalOreDestroyedValue <= 10)
			{
				_currentOreTier = 0;
				_currentThreshold = 10;
            }
            else if (_totalOreDestroyedValue <= 22)
            {
                _currentOreTier = 1;
                _currentThreshold = 22;
            }
            else if (_totalOreDestroyedValue <= 48)
            {
                _currentOreTier = 2;
                _currentThreshold = 48;
            }
            else if (_totalOreDestroyedValue <= 106)
            {
                _currentOreTier = 3;
                _currentThreshold = 106;
            }
            else if (_totalOreDestroyedValue <= 233)
            {
                _currentOreTier = 4;
                _currentThreshold = 233;
            }
            else if (_totalOreDestroyedValue <= 513)
            {
                _currentOreTier = 5;
                _currentThreshold = 513;
            }
            else if (_totalOreDestroyedValue <= 1129)
            {
                _currentOreTier = 6;
				_currentThreshold = 1129;
            }
            else if (_totalOreDestroyedValue <= 2484)
            {
                _currentOreTier = 7;
                _currentThreshold = 2484;
            }
        }

		private void PickaxeTierUpgrade(string oreType)
		{
			if (oreType == "Copper" && _canCopperUpgrade)
			{
				_copperDestroyed++;
				if (_copperDestroyed == 5)
				{
					_currentPickaxeTier = "Copper";
					_currentBaseDamage = 4;
				}
			}

			if (oreType == "Iron" && _canIronUpgrade)
			{
				_ironDestroyed++;
				if (_ironDestroyed == 5)
				{
					_currentPickaxeTier = "Iron";
					_currentBaseDamage = 8;
				}
			}

			if (oreType == "Diamond" && _canDiamondUpgrade)
			{
				_diamondDestroyed++;
				if (_diamondDestroyed == 5)
				{
					_currentPickaxeTier = "Diamond";
					_currentBaseDamage = 16;
				}
			}
        }

		private void PickaxeProgress()
		{
			if(_currentPickaxeTier== "Stone")
			{
				_destroyOre = "Copper";
				_destroyProgress = _copperDestroyed;
            }
			if(_currentPickaxeTier== "Copper")
			{
				_destroyOre = "Iron";
				_destroyProgress = _ironDestroyed;
            }
            if (_currentPickaxeTier== "Iron")
			{
				_destroyOre = "Diamond";
				_destroyProgress = _diamondDestroyed;
            }
        }
		#endregion
	}
}