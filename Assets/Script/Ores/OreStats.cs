using System;
using UnityEngine;

public class OreStats : MonoBehaviour
{
    #region Events
    public Action OreDestroyed;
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
    #endregion

    #region Unity Callbacks
    void Start()
    {
        if (_isVariant) //Checks if its an Ore variant
        {
            if (_variantType == "Deepslate") //Checks if its a  Deepslate Variant
            {
                _starterHealth = _baseHealth * 1.75f;
                _baseDropMaterialAmount = 3;
            }
            else if (_variantType == "Dense")
            {
                _starterHealth = _baseHealth * 2.5f;
                _baseDropMaterialAmount = 9;
            }
        }
        else
        {
            _starterHealth = _baseHealth;
            _baseDropMaterialAmount = 1;
        }

        _currentHealth = _starterHealth;
    }
	#endregion
	
	#region Public Methods
    public void OreDamaged(float damage)
    {
        if(_currentHealth > 0)
        {
            _currentHealth -= damage;
        }

        if(_currentHealth <= 0)
        {
            OreDestroyed?.Invoke();
        }
    }
    #endregion

    #region Private Methods

    #endregion
}
