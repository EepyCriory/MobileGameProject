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
		[SerializeField] private OreUIController _uiController;
		[SerializeField] private OreSoundController _soundController;

        [Header("Current Ore Related")]
        [SerializeField] private OreStats _currentOreStats;
        [SerializeField] private OreBreaking _currentOreBreaking;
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
			_progressController.AdvanceSound += OnAdvanceSound;
        }
		#endregion

		#region Public Methods
		#endregion

		#region Private Methods
		#region Ore Spawn Destroy
		private void OnOreDestroy()
		{
			_soundController.Destroy();
			_progressController.OreDestroyed(_currentOreStats._oreValue, _currentOreStats._oreType);
			_currentOreStats = null;
            _currentOreBreaking = null;
            _spawnController.OreDestroyed();
			_uiController.OreProgress(_progressController._totalOreDestroyedValue, _progressController._currentThreshold);
        }
        private void OnOreSpawned()
        {
            NewOreStatCollection();
        }
        #endregion

        #region OreTier
		private void OnOreTierUpdate()
		{
			_spawnController.OreTierUpdate(_progressController._currentOreTier);
			_uiController.OreTierUpdate(_progressController._currentOreTier);
		}
		private void OnPickaxeTierUpdate()
		{
			_damageController._currentBaseDamage = _progressController._currentBaseDamage;
            _uiController.PickaxeDamage(_progressController._currentBaseDamage);
			_uiController.PickaxeProgress(_progressController._destroyProgress, _progressController._destroyOre);
			_uiController.PickaxeName(_progressController._currentPickaxeTier);
		}
        #endregion

        #region OreDamage
        private void OnOreDamage()
		{
			_soundController.Break();
            _currentOreStats.OreDamaged(_damageController._finalOnHitDamage);
        }

		private void OnOreHealthSplitUpdate()
		{
            _currentOreBreaking.OreDamaged(_currentOreStats._currentHealthSplit);

		}
        #endregion

		private void OnAdvanceSound()
		{
			_soundController.Advance();
		}

        private void NewOreStatCollection()
		{
            _currentOreStats = GetComponentInChildren<OreStats>();
            _currentOreBreaking = GetComponentInChildren<OreBreaking>();
			_currentOreStats.OreDestroyed += OnOreDestroy;
			_currentOreStats.OreHealthSplitUpdated += OnOreHealthSplitUpdate;
        }
        #endregion
    }
}