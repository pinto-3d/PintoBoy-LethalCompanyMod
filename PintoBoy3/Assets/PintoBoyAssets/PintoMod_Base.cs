using UnityEngine;

namespace PintoMod.Assets.Scripts
{
    public class Pinto_ModBase
    {
        public static Pinto_ModBase _instance;
        public static Pinto_ModBase i
        {
            get
            {
                if(_instance == null)
                {
                    _instance = new Pinto_ModBase();
                }
                return _instance;
            }
        }

        public Material matOnScreen;
        public Material matOffScreen;

        public string fdAudioPath;
        public GameObject fdBrackenPrefab;
        public GameObject fdBunkerSpiderPrefab;
        public GameObject fdLootBugPrefab;
        public GameObject fdNutcrackerPrefab;
        public GameObject fdSnareFleaPrefab;
        public GameObject fdThumperPrefab;

        public string ljAudioPath;
        public LJEnemy ljSpiderPrefab;
        public LJEnemy ljLootbugPrefab;
        public LJEnemy ljSlimePrefab;

        public LJEnemy[] lJEnemies;

        public GameObject itemPintoBoyPrefab;
        public GameObject itemLJCartridgePrefab;

        public Pinto_ModBase()
        {
            if (_instance != null)
            {
                return;
            }
            _instance = this;

            lJEnemies = new LJEnemy[]
            {
                ljSpiderPrefab,
                ljLootbugPrefab,
                ljSlimePrefab
            };
        }


        public static AudioClip GetAudioClip(string path)
        {
            return null;
        }
    }
}