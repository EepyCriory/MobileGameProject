using System;
using System.Collections;
using UnityEngine;

namespace OreController
{
    public class OreSpawnController : MonoBehaviour
    {
        #region Events
        public Action OreSpawn;
        #endregion

        #region Fields
        [Header("Current Ore Related")]
        [SerializeField] private bool _oreExists;

        [Header("Ore Spawn Related")]
        [SerializeField] private int _currentOreTier; //0 = Coal ; 1 = Copper ; 2 = Iron ; 3 = Lapis Lazuli ; 4 = Gold ; 5 = Emerald ; 6 = Diamond ; 7 = Ancient Debris
        [SerializeField] private GameObject _spawnPoint;
        [SerializeField] private GameObject _spawnedOre;

        [Header("Ore Prefabs")]
        [SerializeField] private GameObject _coalPrefab;
        [SerializeField] private GameObject _deepslateCoalPrefab;
        [SerializeField] private GameObject _copperPrefab;
        [SerializeField] private GameObject _deepsalteCopperPrefab;
        [SerializeField] private GameObject _denseCopperPrefab;
        [SerializeField] private GameObject _ironPrefab;
        [SerializeField] private GameObject _deepslateIronPrefab;
        [SerializeField] private GameObject _denseIronPrefab;
        [SerializeField] private GameObject _lapisLazuliPrefab;
        [SerializeField] private GameObject _deepslateLapisLazuliPrefab;
        [SerializeField] private GameObject _goldPrefab;
        [SerializeField] private GameObject _deepslateGoldPrefab;
        [SerializeField] private GameObject _denseGoldPrefab;
        [SerializeField] private GameObject _emeraldPrefab;
        [SerializeField] private GameObject _deepslateEmeraldPrefab;
        [SerializeField] private GameObject _diamondPrefab;
        [SerializeField] private GameObject _deepslateDiamondPrefab;
        [SerializeField] private GameObject _ancientDebrisPrefab;
        #endregion

        #region Unity Callbacks
        void Start()
        {
            _currentOreTier = 0;
            if (_oreExists == false)
            {
                StartCoroutine(OreSpawnCooldown(0.005f));
            }
        }

        void Update()
        {
            if (_oreExists == false)
            {
                StartCoroutine(OreSpawnCooldown(0.25f)); 
            }
        }
        #endregion

        #region Public Methods
        public void OreDestroyed()
        {
            _oreExists = false;
            Destroy(_spawnedOre);
        }

        public void OreTierUpdate(int newOreTier)
        {
            _currentOreTier = newOreTier;
        }
        #endregion

        #region Private Methods
        private void SpawnOre()
        {
            switch (_currentOreTier)
            {
                case 0:
                    Debug.Log("Spawning Ore from  Coal Tier");
                    CoalTier();
                    break;

                case 1:
                    Debug.Log("Spawning Ore from  Copper Tier");
                    CopperTier();
                    break;

                case 2:
                    Debug.Log("Spawning Ore from  Iron Tier");
                    IronTier();
                    break;

                case 3:
                    Debug.Log("Spawning Ore from  Lapis Lazuli Tier");
                    LapisLazuliTier();
                    break;

                case 4:
                    Debug.Log("Spawning Ore from  Gold Tier");
                    GoldTier();
                    break;

                case 5:
                    Debug.Log("Spawning Ore from  Emerald Tier");
                    EmeraldTier();
                    break;

                case 6:
                    Debug.Log("Spawning Ore from  Diamond Tier");
                    DiamondTier();
                    break;

                case 7:
                    Debug.Log("Spawning Ore from  Netherite Tier");
                    AncientDebrisTier();
                    break;
            }
        }

        #region Base Ore Spawn Odds
        private void CoalTier()
        {
            CoalVariant();  //100%
        }

        private void CopperTier()
        {
            int odds = UnityEngine.Random.Range(1, 6);

            if (odds <= 4)
            {
                CoalVariant(); //80%
            }
            else if (odds == 5)
            {
                CopperVariant(); //20%
            }
        }

        private void IronTier()
        {
            int odds = UnityEngine.Random.Range(1, 7);

            if (odds <= 3)
            {
                CoalVariant(); //50%
            }
            else if (odds >= 4 && odds <= 5)
            {
                CopperVariant(); ; //33.3%
            }
            else if (odds == 6)
            {
                IronVariant(); //16.7%
            }
        }

        private void LapisLazuliTier()
        {
            int odds = UnityEngine.Random.Range(1, 9);

            if (odds <= 3)
            {
                CoalVariant(); //37.5%
            }
            else if (odds >= 4 && odds <= 5)
            {
                CopperVariant(); //25%
            }
            else if (odds >= 6 && odds <= 7)
            {
                IronVariant(); //25%
            }
            else if (odds == 8)
            {
                LapisLaluziVariant(); //12.5%
            }
        }

        private void GoldTier()
        {
            int odds = UnityEngine.Random.Range(1, 10);

            if (odds <= 2)
            {
                CoalVariant(); //22.2%
            }
            else if (odds >= 3 && odds <= 4)
            {
                CopperVariant(); //22.2%
            }
            else if (odds >= 5 && odds <= 6)
            {
                IronVariant(); //22.2%
            }
            else if (odds >= 7 && odds <= 8)
            {
                LapisLaluziVariant(); //22.2%
            }
            else if (odds == 9)
            {
                GoldVariant(); //11.2%
            }
        }

        private void EmeraldTier()
        {
            int odds = UnityEngine.Random.Range(1, 21);

            if (odds <= 2)
            {
                CoalVariant(); //10%
            }
            else if (odds >= 3 && odds <= 5)
            {
                CopperVariant(); //15%
            }
            else if (odds >= 6 && odds <= 9)
            {
                IronVariant(); //20%
            }
            else if (odds >= 10 && odds <= 14)
            {
                LapisLaluziVariant(); //25%
            }
            else if (odds >= 15 && odds <= 18)
            {
                GoldVariant(); //20%
            }
            else if (odds >= 19)
            {
                EmeraldVariant(); //10%
            }
        }

        private void DiamondTier()
        {
            int odds = UnityEngine.Random.Range(1, 26);

            if (odds <= 2)
            {
                CoalVariant(); //8%
            }
            else if (odds >= 3 && odds <= 4)
            {
                CopperVariant(); //8%
            }
            else if (odds >= 5 && odds <= 7)
            {
                IronVariant(); //12%
            }
            else if (odds >= 8 && odds <= 12)
            {
                LapisLaluziVariant(); //20%
            }
            else if (odds >= 13 && odds <= 18)
            {
                GoldVariant(); //24%
            }
            else if (odds >= 19 && odds <= 22)
            {
                EmeraldVariant(); //16%
            }
            else if (odds >= 23)
            {
                DiamondVariant(); //12%
            }
        }

        private void AncientDebrisTier()
        {
            int odds = UnityEngine.Random.Range(1, 51);

            if (odds <= 7)
            {
                CoalVariant();  //14.28%
            }
            else if (odds >= 8 && odds <= 14)
            {
                CopperVariant(); //14.28%
            }
            else if (odds >= 15 && odds <= 21)
            {
                IronVariant(); //14.28%
            }
            else if (odds >= 22 && odds <= 28)
            {
                LapisLaluziVariant(); //14.28%
            }
            else if (odds >= 29 && odds <= 35)
            {
                GoldVariant(); //14.28%
            }
            else if (odds >= 36 && odds <= 42)
            {
                EmeraldVariant(); //14.28%
            }
            else if (odds >= 43 && odds <= 49)
            {
                DiamondVariant();  //14.28%
            }
            else if (odds == 50)
            {
                _spawnedOre = Instantiate(_ancientDebrisPrefab, _spawnPoint.transform.position, Quaternion.identity); //2%
            }
        }
        #endregion

        #region Variant Spawn Odds
        private void CoalVariant()
        {
            int variantOdds = UnityEngine.Random.Range(1, 21);
            if (variantOdds == 20)
            {
                 _spawnedOre = Instantiate(_deepslateCoalPrefab, _spawnPoint.transform.position, Quaternion.identity); //5%
            }
            else
            {
                 _spawnedOre = Instantiate(_coalPrefab, _spawnPoint.transform.position, Quaternion.identity); //95%
            }
        }

        private void CopperVariant()
        {
            int variantOdds = UnityEngine.Random.Range(1, 101);
            if (variantOdds == 100)
            {
                 _spawnedOre = Instantiate(_denseCopperPrefab, _spawnPoint.transform.position, Quaternion.identity); //1%
            }
            else if (variantOdds >= 1 && variantOdds <= 5)
            {
                 _spawnedOre = Instantiate(_deepsalteCopperPrefab, _spawnPoint.transform.position, Quaternion.identity); //5%
            }
            else
            {
                 _spawnedOre = Instantiate(_copperPrefab, _spawnPoint.transform.position, Quaternion.identity); //94%
            }
        }

        private void IronVariant()
        {
            int variantOdds = UnityEngine.Random.Range(1, 101);
            if (variantOdds == 100)
            {
                 _spawnedOre = Instantiate(_denseIronPrefab, _spawnPoint.transform.position, Quaternion.identity); //1%
            }
            else if (variantOdds >= 1 && variantOdds <= 5)
            {
                 _spawnedOre = Instantiate(_deepslateIronPrefab, _spawnPoint.transform.position, Quaternion.identity); //5%
            }
            else
            {
                 _spawnedOre = Instantiate(_ironPrefab, _spawnPoint.transform.position, Quaternion.identity); //94%
            }
        }

        private void LapisLaluziVariant()
        {
            int variantOdds = UnityEngine.Random.Range(1, 21);
            if (variantOdds == 20)
            {
                 _spawnedOre = Instantiate(_deepslateLapisLazuliPrefab, _spawnPoint.transform.position, Quaternion.identity); //5%
            }
            else
            {
                 _spawnedOre = Instantiate(_lapisLazuliPrefab, _spawnPoint.transform.position, Quaternion.identity); //95%
            }
        }

        private void GoldVariant()
        {
            int variantOdds = UnityEngine.Random.Range(1, 101);
            if (variantOdds == 100)
            {
                 _spawnedOre = Instantiate(_denseGoldPrefab, _spawnPoint.transform.position, Quaternion.identity); //1%
            }
            else if (variantOdds >= 1 && variantOdds <= 5)
            {
                 _spawnedOre = Instantiate(_deepslateGoldPrefab, _spawnPoint.transform.position, Quaternion.identity); //5%
            }
            else
            {
                 _spawnedOre = Instantiate(_goldPrefab, _spawnPoint.transform.position, Quaternion.identity); //94%
            }
        }

        private void EmeraldVariant()
        {
            int variantOdds = UnityEngine.Random.Range(1, 21);
            if (variantOdds == 20)
            {
                _spawnedOre = Instantiate(_deepslateEmeraldPrefab, _spawnPoint.transform.position, Quaternion.identity); //5%
            }
            else
            {
                _spawnedOre = Instantiate(_emeraldPrefab, _spawnPoint.transform.position, Quaternion.identity); //95%
            }
        }

        private void DiamondVariant()
        {
            int variantOdds = UnityEngine.Random.Range(1, 21);
            if (variantOdds == 20)
            {
                _spawnedOre = Instantiate(_deepslateDiamondPrefab, _spawnPoint.transform.position, Quaternion.identity); //5%
            }
            else
            {
                _spawnedOre = Instantiate(_diamondPrefab, _spawnPoint.transform.position, Quaternion.identity); //95%
            }
        }
        #endregion

        private IEnumerator OreSpawnCooldown(float spawnTime)
        {
            _oreExists = true;
            yield return new WaitForSeconds(spawnTime);
            SpawnOre();
            _spawnedOre.transform.parent = _spawnPoint.transform;
            OreSpawn?.Invoke();
        }
        #endregion
    }
}