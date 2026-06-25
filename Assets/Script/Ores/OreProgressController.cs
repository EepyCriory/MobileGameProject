using System;
using UnityEngine;

public class OreProgressController : MonoBehaviour
{
	#region Properties
	public Action OreTierUpdate;
	public Action PickaxeTierUpdate;
	#endregion

	#region Fields
	[Header("Ore Stats")]
	public  int _currentOreTier;
	[SerializeField] private int _totalOreDestroyedValue;

	[Header("Player Stats")]
	public int _currentBaseDamage;
	public  string _currentPickaxeTier;

	[Header("Pickaxe Upgrades")]
	[SerializeField]private bool _canCopperUpgrade;
	[SerializeField]private bool _canIronUpgrade;
	[SerializeField]private bool _canDiamondUpgrade;

	[SerializeField] private int _copperDestroyed;
	[SerializeField] private int _ironDestroyed;
	[SerializeField] private int _diamondDestroyed;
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
		OreTierUpdate?.Invoke();
		PickaxeTierUpdate?.Invoke();
    }
	#endregion
	
	#region Private Methods
	private void OreTierUpgrade()
	{
		switch (_totalOreDestroyedValue)
		{
			case 0:
				_currentOreTier = 0;
				break;
			case 10:
				_currentOreTier = 1;
				break;
			case 35:
				_currentOreTier = 2;
				break;
			case 85:
				_currentOreTier = 3;
				break;
			case 165:
				_currentOreTier = 4;
				break;
			case 315:
				_currentOreTier = 5;
				break;
			case 565:
				_currentOreTier = 6;
				break;
			case 965:
				_currentOreTier = 7;
				break;
		}
	}

	private void PickaxeTierUpgrade(string oreType)
	{
		if(oreType == "Copper" && _canCopperUpgrade)
		{
			_copperDestroyed++;
			if(_copperDestroyed == 5)
			{
				_currentPickaxeTier = "Copper";
				_currentBaseDamage = 2;
            }
        }

		if(oreType == "Iron" && _canIronUpgrade)
		{
            _ironDestroyed++;
            if (_ironDestroyed == 5)
            {
                _currentPickaxeTier = "Iron";
                _currentBaseDamage = 4;
            }
        }

		if(oreType == "Diamond" && _canDiamondUpgrade)
		{
            _diamondDestroyed++;
            if (_diamondDestroyed == 5)
            {
                _currentPickaxeTier = "Diamond";
                _currentBaseDamage = 8;
            }
        }
	}
    #endregion
}
