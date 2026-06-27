using System;
using UnityEngine;

public class OreStats : MonoBehaviour
{
    #region Events
    public Action OreDestroyed;
    public Action OreHealthSplitUpdated;
    #endregion

    #region Properties
    [Header("Ore Type Related")]
    public string _oreType;
    public string _dropMaterialType; //Will match the Ore Type
    public bool _isVariant; //False = Default ; True = Variant
    public string _variantType; //Deepslate or Dense
    public int _baseDropMaterialAmount; //No variant = 1 ; Deepslate = 3 ; Dense = 9
    public int _oreValue;
    
    [Header("Health Points Related")]
	[SerializeField] private float _baseHealth;
	[SerializeField] private float _starterHealth;
	[SerializeField] private float _currentHealth;
    public int _currentHealthSplit;
    #endregion

    #region Unity Callbacks
    void Start()
    {
        if (_isVariant) //Checks if its an Ore variant
        {
            if (_variantType == "Deepslate") //Checks if its a  Deepslate Variant
            {
                _starterHealth = _baseHealth; //*1.75f
                _baseDropMaterialAmount = 3;
            }
            else if (_variantType == "Dense")
            {
                _starterHealth = _baseHealth; // * 2.5f
                _baseDropMaterialAmount = 9;
            }
        }
        else
        {
            _starterHealth = _baseHealth;
            _baseDropMaterialAmount = 1;
        }
        _currentHealth = _starterHealth;
        _currentHealthSplit = 100;
        BreakingOreHp();
    }
	#endregion
	
	#region Public Methods
    public void OreDamaged(float damage)
    {
        if(_currentHealth > 0)
        {
            _currentHealth -= damage;
        }

        BreakingOreHp();

        if (_currentHealth <= 0)
        {
            OreDestroyed?.Invoke();
        }
    }
    #endregion

    #region Private Methods
    private void BreakingOreHp()
    {
        var hp25 = _starterHealth / 4 * 1;
        var hp50 = _starterHealth / 2;
        var hp75 = _starterHealth / 4 * 3;

        if (_currentHealth == _starterHealth)
        {
            _currentHealthSplit = 100;
        }

        if(_currentHealth <= hp75)
        {
            _currentHealthSplit = 75;
        }

        if(_currentHealth <= hp50)
        {
            _currentHealthSplit = 50;
        }

        if(_currentHealth <= hp25)
        {
            _currentHealthSplit = 25;
        }

        OreHealthSplitUpdated?.Invoke();
    }
    #endregion
}
