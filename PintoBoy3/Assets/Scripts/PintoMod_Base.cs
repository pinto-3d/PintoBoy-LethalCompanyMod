using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace PintoMod.Assets.Scripts
{
    public class Pinto_ModBase
    {
        public static Pinto_ModBase Instance;

        public static string fdAudioPath;
        public static GameObject fdBrackenPrefab;
        public static GameObject fdBunkerSpiderPrefab;
        public static GameObject fdLootBugPrefab;
        public static GameObject fdNutcrackerPrefab;
        public static GameObject fdSnareFleaPrefab;
        public static GameObject fdThumperPrefab;

        public static string ljAudioPath;
        public static GameObject ljSpiderPrefab;
        public static GameObject ljLootbugPrefab;
        public static GameObject ljSlimePrefab;

        public static GameObject itemPintoBoyPrefab;
        public static GameObject itemLJCartridgePrefab;



        public static AudioClip GetAudioClip(string path)
        {
            return null;
        }
    }
}