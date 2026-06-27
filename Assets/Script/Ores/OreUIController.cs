using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class OreUIController : MonoBehaviour
{
	#region Fields
	[Header("Ore")]
	[SerializeField] private TextMeshProUGUI _oreProgress;
	[SerializeField] private TextMeshProUGUI _oreTier;

	[Header("Pickaxe")]
	[SerializeField] private TextMeshProUGUI _pickaxeProgress;
	[SerializeField] private TextMeshProUGUI _currentDamage;
	[SerializeField] private TextMeshProUGUI _currentPickaxe;
	[SerializeField] private string _currentPickaxeName;
	#endregion

	#region Public Methods
	#region Ore
	public void OreProgress(int progress, int threshold) //
	{
		_oreProgress.SetText(progress + "/" + threshold);
		if(progress >= threshold)
		{
            _pickaxeProgress.SetText("Maxed");
        }
    }

	public void OreTierUpdate(int tier)
	{
		switch(tier)
		{
			case 0:
				_oreTier.SetText("Coal");
				break;
			case 1:
				_oreTier.SetText("Copper");
				break;
			case 2:
				_oreTier.SetText("Iron");
				break;
			case 3:
				_oreTier.SetText("Lapis Lazuli");
				break;
			case 4:
				_oreTier.SetText("Gold");
				break;
			case 5:
				_oreTier.SetText("Diamond");
				break;
			case 6:
				_oreTier.SetText("Emerald");
				break;
			case 7:
				_oreTier.SetText("Ancient Debris");
				break;
		}
	} //
    #endregion

    #region Pickaxe
	public void PickaxeProgress(int progress, string ore) //
	{
		_pickaxeProgress.SetText(progress + "/5 " + ore);

		if(_currentPickaxeName == "Diamond")
		{
            _pickaxeProgress.SetText("Maxed");
        }
    }

	public void PickaxeDamage(int damage) //
	{
		_currentDamage.SetText(damage.ToString());
	}

	public void PickaxeName(string name) //
	{
		_currentPickaxe.SetText(name);
        _currentPickaxeName = name;
    }
    #endregion
    #endregion
}
