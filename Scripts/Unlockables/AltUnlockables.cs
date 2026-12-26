using RoR2;
using System.Collections.Generic;
using static PlayableBuddy.MainCode;
using UnityEngine;
using RoR2.Achievements;
using RoR2.ExpansionManagement;
using EntityStates.Vehicles;
using System;
using R2API;

namespace PlayableBuddy.Scripts
{
    public static class Unlockables
    {
    /*    public static UnlockableDef altSkill2UDef
        {
            get
            {
                if (_altSkill2UDef != null) return _altSkill2UDef;
                _altSkill2UDef = new UnlockableDef();
                _altSkill2UDef.achievementIcon = FetchFromBundle<Sprite>("2a");
                _altSkill2UDef.nameToken = "Fratricide";
                ContentAddition.AddUnlockableDef(_altSkill2UDef);
                return _altSkill2UDef;
            }
        }
        static UnlockableDef _altSkill2UDef;

        public static UnlockableDef altSkill3UDef
        {
            get
            {
                if (_altSkill3UDef != null) return _altSkill3UDef;
                return _altSkill3UDef;
            }
        }
        static UnlockableDef _altSkill3UDef;

        public static AchievementDef altSkill2Def
        {
            get
            {
                if(_altSkill2Def != null) return _altSkill2Def;
                _altSkill2Def = new AchievementDef();
                _altSkill2Def.nameToken = "Fratricide";
                _altSkill2Def.descriptionToken = "Reject the offering of the Collective.";
                _altSkill2Def.achievedIcon = FetchFromBundle<Sprite>("2a.png");
                altSkill2Achivement.achievementDef = _altSkill2Def;
                altSkill2Achivement.requiredBodyIndex = BodyCatalog.FindBodyIndex("FriendUnitBody");
                return _altSkill2Def;
            }
        }
        static AchievementDef _altSkill2Def;

        [RegisterAchievementAttribute("Fratricide", "Fratricide", null, 10u)]
        public static BaseAchievement altSkill2Achivement;*/
    }
}
