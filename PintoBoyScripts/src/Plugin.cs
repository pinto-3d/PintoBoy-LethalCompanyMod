using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using Dawn;
using HarmonyLib;
using PintoBoy.Assets.Scripts;
using PintoBoy.Assets.Scripts.FacilityDash;
using PintoBoy.Assets.Scripts.LethalJumpany;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace PintoBoy
{
    [BepInPlugin(MODGUID, MODNAME, MODVERSION)]
    public class PintoBoyBase : BaseUnityPlugin
    {
        public const string MODGUID = "github.pinto.3d.PintoBoy";
        public const string MODNAME = "PintoBoy";
        public const string MODVERSION = "3.0.0";

        private readonly Harmony harmony = new Harmony(MODGUID);

        public ManualLogSource logger;

        public static ConfigEntry<float> config_PintoBoyLethalJumpanyRarity;
        public static ConfigEntry<float> config_PintoBoyFacilityDashRarity;
        public static ConfigEntry<float> config_PintoBoy;

        public static readonly Lazy<PintoBoyBase> Instance = new Lazy<PintoBoyBase>(() => new PintoBoyBase());

        public static AssetBundle pintoBundle;

        public static Item itemPintoBoyPrefab;
        public static Material matOffScreen;
        public static Material matOnScreen;

        public static Item itemPintoBoyLJ;
        public static Item itemLJCartridgePrefab;
        public static LethalJumpany gameLethalJumpanyPrefab;
        public static LJ_Enemy[] ljEnemies = new LJ_Enemy[]
        {

        };
        public static LJ_Enemy ljSpiderPrefab;
        public static LJ_Enemy ljSlimePrefab;
        public static LJ_Enemy ljLootbugPrefab;

        public static Item itemPintoBoyFD;
        public static Item itemFDCartridgePrefab;
        public static FacilityDash gameFacilityDashPrefab;
        public static FD_Bracken fdBrackenPrefab;
        public static FD_BunkerSpider fdBunkerSpiderPrefab;
        public static FD_LootBug fdLootBugPrefab;
        public static FD_Nutcracker fdNutcrackerPrefab;
        public static FD_SnareFlea fdSnareFleaPrefab;
        public static FD_Thumper fdThumperPrefab;

        public int currentId = 0;


        public static string basePath = "assets/pintoboyassets";
        public static string devicePath = $"{basePath}/device";
        public static string ljBasePath = $"{basePath}/lethal jumpany";
        public static string ljAudioPath = $"{ljBasePath}/audio";
        public static string ljSpritesPath = $"{ljBasePath}/2d";


        public static string fdBasePath = $"{basePath}/facility dash";
        public static string fdAudioPath = $"{fdBasePath}/audio";
        public static string fdSpritesPath = $"{fdBasePath}/sprites/monsters";

        private void Awake()
        {
            logger = BepInEx.Logging.Logger.CreateLogSource(MODGUID);
            
            ConfigSetup();
            LoadBundle();
            SetVariables();

            harmony.PatchAll(typeof(PintoBoyBase));

            // Unity Netcode Weaver
            var types = Assembly.GetExecutingAssembly().GetTypes();
            foreach (var type in types)
            {
                var methods = type.GetMethods(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
                foreach (var method in methods)
                {
                    var attributes = method.GetCustomAttributes(typeof(RuntimeInitializeOnLoadMethodAttribute), false);
                    if (attributes.Length > 0)
                    {
                        method.Invoke(null, null);
                    }
                }
            }

            Debug.Log("Pintoboy initialized");
        }

        private void ConfigSetup()
        {
            config_PintoBoyLethalJumpanyRarity = Config.Bind("Lethal Jumpany PintoBoy", "Value", 25f, "How rare is the PintoBoy with Lethal Jumpany");
            config_PintoBoyFacilityDashRarity = Config.Bind("Facility Dash PintoBoy", "Value", 12f, "How rare is the PintoBoy with Facility Dash");
        }

        private void SetVariables()
        {
            //LethalLib.Modules.NetworkPrefabs.RegisterNetworkPrefab(itemPintoBoyPrefab.spawnPrefab);
            DawnLib.RegisterNetworkPrefab(itemPintoBoyLJ.spawnPrefab);
            //LethalLib.Modules.NetworkPrefabs.RegisterNetworkPrefab(itemPintoBoyFD.spawnPrefab);

            //Items.RegisterScrap(itemPintoBoyLJ, (int)config_PintoBoyLethalJumpanyRarity.Value, Levels.LevelTypes.All);
            //Items.RegisterScrap(itemPintoBoyFD, (int)config_PintoBoyFacilityDashRarity.Value, Levels.LevelTypes.All);
        }

        private void LoadBundle()
        {
            //pintoBundle = AssetBundle.LoadFromFile(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets/pintoboyassets"));
            Debug.Log("All bundles:");
            List<AssetBundle> assetBundles = AssetBundle.GetAllLoadedAssetBundles().ToList();
            foreach (AssetBundle bundle in assetBundles)
            {
                if(bundle.name == "pintoboyassets")
                {
                    pintoBundle = bundle;
                    break;
                }
            }
            //if (pintoBundle == null) throw new Exception("Failed to load Pinto Bundle!");
            //else
            //{
            //    logger.Log(LogLevel.Info, pintoBundle.name + " " + pintoBundle.GetAllScenePaths());
            //}
            Debug.Log("PintoBoy bundle path: " + Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets\\pintoboyassets"));

            foreach(string assetName in pintoBundle.GetAllAssetNames())
            {
                Debug.Log("\t" + assetName);
            }

            // PintoBoy prefabs

            itemPintoBoyPrefab = pintoBundle.LoadAsset<Item>($"{basePath}/pintoboyitem.asset");
            if (itemPintoBoyPrefab == null) throw new Exception("Failed to load Pinto Item!");
            LethalJumpany pintoBoy = itemPintoBoyPrefab.spawnPrefab.AddComponent<LethalJumpany>();
            pintoBoy.grabbable = true;
            pintoBoy.grabbableToEnemies = true;
            pintoBoy.isInFactory = true;
            if (pintoBoy == null) throw new Exception("Failed to load Pinto Boy!");
            pintoBoy.itemProperties = itemPintoBoyPrefab;
            PintoBoyDisplay pintoBoyDisplay = pintoBoy.transform.Find("PintoBoyDisplay").gameObject.AddComponent<PintoBoyDisplay>();
            pintoBoyDisplay.camera = pintoBoyDisplay.transform.Find("Camera").GetComponent<Camera>();

            // Enemies

            ljSpiderPrefab = LoadPrefab<LJ_Enemy>($"{ljSpritesPath}/spider/lj spider.prefab");
            ljSpiderPrefab.speed = 2.5f;
            ljSpiderPrefab.movementSounds = new AudioClip[]
            {
                LoadAudioClip($"{ljAudioPath}/52_step1 (spider movement)"),
                LoadAudioClip($"{ljAudioPath}/53_step2 (spider movement)"),
                LoadAudioClip($"{ljAudioPath}/54_step3 (spider movement)"),
                LoadAudioClip($"{ljAudioPath}/55_step4 (spider movement)")
            };
            ljSlimePrefab = LoadPrefab<LJ_Enemy>($"{ljSpritesPath}/slime/lj slime.prefab");
            ljSlimePrefab.speed = 1f;
            ljSlimePrefab.movementSounds = new AudioClip[]
            {
                LoadAudioClip($"{ljAudioPath}/30_triangle (slime movement)")
            };
            ljLootbugPrefab = LoadPrefab<LJ_Enemy>($"{ljSpritesPath}/loot bug/lj loot bug.prefab");
            ljLootbugPrefab.speed = 3f;
            ljLootbugPrefab.movementSounds = new AudioClip[]
            {
                LoadAudioClip($"{ljAudioPath}/47_grass (lootbug movement)")
            };

            // Enemies
            AudioClip acDefaultAttack = PintoBoyBase.LoadAudioClip($"{PintoBoyBase.fdAudioPath}/67_knock (Player hit)");

            // Bracken
            fdBrackenPrefab = LoadPrefab<FD_Bracken>($"{fdSpritesPath}/bracken.prefab");
            fdBunkerSpiderPrefab = LoadPrefab<FD_BunkerSpider>($"{fdSpritesPath}/bunker spider.prefab");
            fdLootBugPrefab = LoadPrefab<FD_LootBug>($"{fdSpritesPath}/loot bug.prefab");
            fdSnareFleaPrefab = LoadPrefab<FD_SnareFlea>($"{fdSpritesPath}/snare flea.prefab");
            fdNutcrackerPrefab = LoadPrefab<FD_Nutcracker>($"{fdSpritesPath}/nutcracker.prefab");
            fdThumperPrefab = LoadPrefab<FD_Thumper>($"{fdSpritesPath}/thumper.prefab");

            fdThumperPrefab.acEntrance = PintoBoyBase.LoadAudioClip(PintoBoyBase.fdAudioPath + "/monster sounds/thumper yell");
            fdThumperPrefab.acDefaultAttack = acDefaultAttack;

            itemPintoBoyLJ = pintoBundle.LoadAsset<Item>($"{basePath}/pintoboyitem.asset");
            if (itemPintoBoyLJ == null) throw new Exception("Failed to load Pinto LJ Item!");
            //PintoBoyObject pintoBoyLJ = itemPintoBoyLJ.spawnPrefab.AddComponent<LethalJumpany>();
            //if (pintoBoyLJ == null) throw new Exception("Failed to load Pinto Boy!");
            //pintoBoyLJ.itemProperties = itemPintoBoyLJ;

            //TODO: REWRITE
            //itemPintoBoyFD = pintoBundle.LoadAsset<Item>($"{basePath}/pintoboy fd.asset");
            //if (itemPintoBoyFD == null) throw new Exception("Failed to load Pinto FD Item!");
            //FacilityDash pintoBoyFD = itemPintoBoyFD.spawnPrefab.AddComponent<FacilityDash>();
            //if (pintoBoyFD == null) throw new Exception("Failed to load Pinto Boy!");
            //pintoBoyFD.itemProperties = itemPintoBoyFD;
            //pintoBoyFD.prefabBracken = fdBrackenPrefab;
            //pintoBoyFD.prefabBunkerSpider = fdBunkerSpiderPrefab;
            //pintoBoyFD.prefabLootBug = fdLootBugPrefab;
            //pintoBoyFD.prefabNutcracker = fdNutcrackerPrefab;
            //pintoBoyFD.prefabSnareFlea = fdSnareFleaPrefab;
            //pintoBoyFD.prefabThumper = fdThumperPrefab;
        }

        T LoadPrefab<T>(string path)
        {
            Debug.Log($"PintoBoy: Loading {path}");
            GameObject gameObject = pintoBundle.LoadAsset<GameObject>(path);
            if (gameObject == null) throw new Exception("PintoBoy: Failed to load " + path);
            Debug.Log($"PintoBoy: Loaded {path}");
            T component = (T)(object)gameObject.AddComponent(typeof(T));
            return component;
        }

        public static AudioClip LoadAudioClip(string path)
        {
            AudioClip clip = pintoBundle.LoadAsset<AudioClip>(path + ".wav");
            if (clip == null)
            {
                clip = pintoBundle.LoadAsset<AudioClip>(path + ".mp3");
            }
            if (clip == null)
            {
                clip = pintoBundle.LoadAsset<AudioClip>(path + ".ogg");
            }
            if (clip == null)
            {
                throw new Exception($"Failed to load Audio Clip {path}");
            }

            return clip;
        }


        [HarmonyPrefix]
        [HarmonyPatch(typeof(RoundManager), nameof(RoundManager.CollectNewScrapForThisRound))]
        public static void PintoBoyAddedToShip(GrabbableObject scrapObject)
        {
            if (scrapObject is PintoBoyObject)
            {
                PintoBoyObject pinto = (PintoBoyObject)scrapObject;
                pinto.MakeScreenNOTSpawnable();
                Debug.Log("PintoBoy added to ship and screen not spawned");
            }
        }

        //[HarmonyPrefix]
        //[HarmonyPatch(typeof(RoundManager), nameof(RoundManager.DespawnPropsAtEndOfRound))]
        //public static void DespawnPintoBoyScreens(RoundManager __instance, ref bool despawnAllItems)
        //{
        //    if (!__instance.IsServer)
        //    {
        //        return;
        //    }
        //    PintoBoy[] pintoBoyArray = Object.FindObjectsOfType<PintoBoy>();
        //    for (int i = 0; i < pintoBoyArray.Length; i++)
        //    {
        //        if (despawnAllItems || (!pintoBoyArray[i].isHeld && !pintoBoyArray[i].isInShipRoom))
        //        {
        //            if (pintoBoyArray[i].isHeld && pintoBoyArray[i].playerHeldBy != null)
        //            {
        //                pintoBoyArray[i].playerHeldBy.DropAllHeldItemsAndSync();
        //            }
        //            NetworkObject component = pintoBoyArray[i].gameObject.GetComponent<NetworkObject>();
        //            if (component != null && component.IsSpawned)
        //            {
        //                Object.Destroy(pintoBoyArray[i].display.gameObject);
        //                pintoBoyArray[i].gameObject.GetComponent<NetworkObject>().Despawn(true);
        //            }
        //            else
        //            {
        //                Debug.Log("Error/warning: prop '" + pintoBoyArray[i].gameObject.name + "' was not spawned or did not have a NetworkObject component! Skipped despawning and destroyed it instead.");
        //                Object.Destroy(pintoBoyArray[i].display.gameObject);
        //                Object.Destroy(pintoBoyArray[i].gameObject);
        //            }
        //        }
        //        else
        //        {
        //            pintoBoyArray[i].scrapPersistedThroughRounds = true;
        //        }
        //        if (__instance.spawnedSyncedObjects.Contains(pintoBoyArray[i].gameObject))
        //        {
        //            __instance.spawnedSyncedObjects.Remove(pintoBoyArray[i].gameObject);
        //        }
        //    }
        //}
    }
}