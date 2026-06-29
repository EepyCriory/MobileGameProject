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
		public Action AdvanceSound;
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

		[Header("Tier Upgrades")]
		private bool _1 = true;
		private bool _2 = true;
		private bool _3 = true;
		private bool _4 = true;
		private bool _5 = true;
		private bool _6 = true;
		private bool _7 = true;
		

		#endregion

		#region Unity Callbacks
		void Start()
        {
			_1 = true;
			_2 = true;
			_3 = true;
			_4 = true;
			_5 = true;
			_6 = true;
			_7 = true;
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
				if(_1)
				{
                    AdvanceSound?.Invoke();
					_1 = false;
                }
                _currentOreTier = 1;
                _currentThreshold = 22;
            }
            else if (_totalOreDestroyedValue <= 48)
            {
                if (_2)
                {
                    AdvanceSound?.Invoke();
                    _2 = false;
                }
                _currentOreTier = 2;
                _currentThreshold = 48;
            }
            else if (_totalOreDestroyedValue <= 106)
            {
				if (_3)
				{
                    AdvanceSound?.Invoke();
					_3 = false;
                }
                _currentOreTier = 3;
                _currentThreshold = 106;
            }
            else if (_totalOreDestroyedValue <= 233)
            {
				if (_4)
                {
                    AdvanceSound?.Invoke();
                    _4 = false;
                }
                _currentOreTier = 4;
                _currentThreshold = 233;
            }
            else if (_totalOreDestroyedValue <= 513)
            {
				if(_5)
                {
                    AdvanceSound?.Invoke();
                    _5 = false;
                }
                _currentOreTier = 5;
                _currentThreshold = 513;
            }
            else if (_totalOreDestroyedValue <= 1129)
            {
                if (_6)
                {
                    AdvanceSound?.Invoke();
                    _6 = false;
                }
                _currentOreTier = 6;
				_currentThreshold = 1129;
            }
            else if (_totalOreDestroyedValue <= 2484)
            {
                if (_7)
                {
                    AdvanceSound?.Invoke();
                    _7 = false;
                }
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
					AdvanceSound ?. Invoke();
                }
			}

			if (oreType == "Iron" && _canIronUpgrade)
			{
				_ironDestroyed++;
				if (_ironDestroyed == 5)
				{
					_currentPickaxeTier = "Iron";
					_currentBaseDamage = 8;
					AdvanceSound ?. Invoke();
                }
            }

			if (oreType == "Diamond" && _canDiamondUpgrade)
			{
				_diamondDestroyed++;
				if (_diamondDestroyed == 5)
				{
					_currentPickaxeTier = "Diamond";
					_currentBaseDamage = 16;
					AdvanceSound ?. Invoke();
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