using UnityEngine;

namespace OreController
{
	public class OreEventManager : MonoBehaviour
	{
		#region Properties
		#endregion

		#region Fields
		[Header("Ore Script References")]
		[SerializeField] private OreSpawnController _spawnController;
		[SerializeField] private OreDamageController _damageController;
		[SerializeField] private OreProgressController _progressController;
		[SerializeField] private OreSoundController _soundController;

        [Header("Current Ore Related")]
        [SerializeField] private OreStats _currentOreStats;
        [SerializeField] private string _dropMaterialType; //Will match the Ore Type
        [SerializeField] private int  _baseDropMaterialAmount; //Will match the Ore Type
        #endregion

        #region Unity Callbacks
        private void Awake()
        {
            _spawnController = GetComponent<OreSpawnController>();
			_damageController = GetComponent<OreDamageController>();
			_progressController = GetComponent<OreProgressController>();
			_soundController	 = GetComponent<OreSoundController>();
        }

        void Start()
		{
			_spawnController.OreSpawn += OnOreSpawned;

			_damageController.OreDamage += OnOreDamage;

			_progressController.OreTierUpdate += OnOreTierUpdate;
			_progressController.PickaxeTierUpdate += OnPickaxeTierUpdate;
        }

		void Update()
		{

		}
		#endregion

		#region Public Methods
		#endregion

		#region Private Methods
		#region Ore Spawn Destroy
		private void OnOreDestroy()
		{
			_currentOreStats = null;
			_damageController.OreDestroyed();
            _spawnController.OreDestroyed();
			_progressController.OreDestroyed(_currentOreStats._oreValue, _currentOreStats._oreType);
        }
        private void OnOreSpawned()
        {
            NewOreStatCollection();
            _damageController.OreSpawned();
        }
        #endregion

        #region OreTier
		private void OnOreTierUpdate()
		{
			_spawnController.OreTierUpdate(_progressController._currentOreTier);
		}
		private void OnPickaxeTierUpdate()
		{
			_damageController._currentBaseDamage = _progressController._currentBaseDamage;
		}
        #endregion

        #region OreDamage
        private void OnOreDamage()
		{
			_currentOreStats.OreDamaged(_damageController._finalOnHitDamage);

        }
        #endregion

        private void NewOreStatCollection()
		{
            _currentOreStats = GetComponentInChildren<OreStats>();
			_dropMaterialType = _currentOreStats._dropMaterialType;
			_baseDropMaterialAmount = _currentOreStats._baseDropMaterialAmount;
			_currentOreStats.OreDestroyed += OnOreDestroy;
        }
        #endregion
    }
}