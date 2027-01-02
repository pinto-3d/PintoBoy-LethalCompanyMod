using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;


namespace PintoBoy.Assets.Scripts.FacilityDash
{


    public class FD_BunkerSpider : FD_Enemy
    {
        void Awake()
        {
            Initialize();
            acEntrance = PintoBoyBase.LoadAudioClip(PintoBoyBase.fdAudioPath + "monster sounds/spider sound");
        }

        public override void Initialize()
        {
            base.Initialize();
            EnemyName = "BunkerSpider";
            Health = 5;
            AttackSpeeed = 6;
        }

        void Update()
        {
            base.GameUpdate();

        }

    }
}
