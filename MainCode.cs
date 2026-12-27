using BepInEx;
using HarmonyLib;
using UnityEngine; 
using UnityEngine.SceneManagement;
using RoR2;
using UnityEngine.AddressableAssets;
using System.Collections.Generic;
using RoR2.ExpansionManagement;
using RoR2.Skills;
using UnityEngine.Networking;
using static PlayableBuddy.SMPluginInfo;
using R2API.Utils;
using System.Reflection;
using PlayableBuddy.Scripts;
using R2API;

namespace PlayableBuddy
{
    public static class SMPluginInfo
    {
        public const string guid = "plonk.playableBuddy", modName = "Playable BestBuddy", ver = "0.0.2";
    }

    [BepInDependency("com.bepis.r2api", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("com.bepis.r2api.skins", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("com.bepis.r2api.content_management", BepInDependency.DependencyFlags.HardDependency)]
    [BepInPlugin(guid, modName, ver)]
    [NetworkCompatibility(CompatibilityLevel.EveryoneMustHaveMod, VersionStrictness.EveryoneNeedSameModVersion)]
    public class MainCode : BaseUnityPlugin
    {

        public static SurvivorDef def;
        public static CharacterCameraParams ccp;
        public static GameObject itemDisplayPrefab;

        public static AssetBundle bundle;

        public static SkinDef[] sdefs_dbg;

        public static MainCode instance;

        public static T Fetch<T>(string path) where T : UnityEngine.Object
        {
            return Addressables.LoadAssetAsync<T>(path).WaitForCompletion();
        }

        public static T FetchFromBundle<T>(string path) where T : UnityEngine.Object
        {
            return bundle.LoadAsset<T>("Assets/plybud/" + path);
        }

        public void Awake()
        {
            instance = this;

            SceneManager.sceneLoaded += OnSceneChange;

            bundle = AssetBundle.LoadFromStream(Assembly.GetExecutingAssembly().GetManifestResourceStream("PlayableBuddy.Bundle.plybud"));

            Setup();
        }

        public void OnSceneChange(Scene scene, LoadSceneMode mode)
        {
            //Setup();
        }

        public void Start()
        {
            Harmony harmony = new Harmony("plonk.playableBuddy");
            harmony.PatchAll();
        }
        static bool candoshit = false;
        public static List<SkillFamily> defaultFamilies = new List<SkillFamily>();
        public static List<SkillFamily> newFamilies = new List<SkillFamily>();

        public Material newMat;

        public static SurvivorDef getdef()
        {
            if (def == null) Setup();
            return def;
        }

        public static GameObject mageLightingProj
        {
            get
            {
                if (!_mageLightingProj)
                {
                    _mageLightingProj = ProjectileCatalog.GetProjectilePrefab(ProjectileCatalog.FindProjectileIndex("LunarExploderShardProjectile"));
                }
                return _mageLightingProj;
            }
        }

        private static GameObject _mageLightingProj;

        public static GameObject prefabHolder;
        public static void Setup()
        {
            if (def == null)
            {
                prefabHolder = new("DO NOT ENABLE - PlayableBuddy Assets");
                prefabHolder.transform.parent = instance.transform;
                prefabHolder.SetActive(false);

                //BodyIndex bindex = BodyCatalog.FindBodyIndex("FriendUnitBody");
                GameObject body = Fetch<GameObject>("RoR2/DLC3/FriendUnit/FriendUnitBody.prefab");//BodyCatalog.GetBodyPrefab(bindex);

                defaultFamilies = new List<SkillFamily>()
                    {
                         body.GetComponent<SkillLocator>().secondary.skillFamily,
                         body.GetComponent<SkillLocator>().utility.skillFamily,
                    };

                SkillLocator sloc = body.GetComponent<SkillLocator>();

                EntityStateMachine smach = null;

                foreach (EntityStateMachine mach in body.GetComponents<EntityStateMachine>())
                {
                    if (mach.customName == "Body")
                    {
                        smach = mach;
                    }
                }

                SkillLocator loaderSloc = Fetch<GameObject>("RoR2/Base/Loader/LoaderBody.prefab").GetComponent<SkillLocator>();//BodyCatalog.GetBodyPrefab(BodyCatalog.FindBodyIndex("LoaderBody")).GetComponent<SkillLocator>();
                SkillLocator mageSloc = Fetch<GameObject>("RoR2/Base/Mage/MageBody.prefab").GetComponent<SkillLocator>();//BodyCatalog.GetBodyPrefab(BodyCatalog.FindBodyIndex("MageBody")).GetComponent<SkillLocator>();
                SkillLocator chefSloc = Fetch<GameObject>("RoR2/DLC2/Chef/ChefBody.prefab").GetComponent<SkillLocator>();//BodyCatalog.GetBodyPrefab(BodyCatalog.FindBodyIndex("ChefBody")).GetComponent<SkillLocator>();
                SkillLocator rexSloc = Fetch<GameObject>("RoR2/Base/Treebot/TreebotBody.prefab").GetComponent<SkillLocator>();//BodyCatalog.GetBodyPrefab(BodyCatalog.FindBodyIndex("TreebotBody")).GetComponent<SkillLocator>();

                SkillDef sdef2 = ScriptableObject.Instantiate(mageSloc.secondary.skillFamily.variants[0].skillDef);
                SkillFamily sfam2 = ScriptableObject.Instantiate(mageSloc.secondary.skillFamily);
                SkillFamily.Variant svar2 = new SkillFamily.Variant(); svar2.skillDef = sdef2;

                SkillDef sdef2a = ScriptableObject.Instantiate(chefSloc.special.skillFamily.variants[0].skillDef);
                SkillFamily sfam2a = ScriptableObject.Instantiate(chefSloc.special.skillFamily);
                SkillFamily.Variant svar2a = new SkillFamily.Variant(); svar2a.skillDef = sdef2a;
                //svar2a.unlockableDef = Unlockables.altSkill2UDef;

                sfam2.variants = new SkillFamily.Variant[] { svar2, svar2a };
                sdef2.baseRechargeInterval = 6f;
                sdef2a.baseRechargeInterval = 6f;
                ((UnityEngine.Object)sfam2).name = "FriendUnit_Secondary_Family"; //"FriendUnit_Utility_Family";
                sdef2.icon = FetchFromBundle<Sprite>("2.png");
                sdef2a.icon = FetchFromBundle<Sprite>("2a.png");

                SkillDef sdef = ScriptableObject.Instantiate(loaderSloc.special.skillFamily.variants[0].skillDef);
                SkillFamily sfam = ScriptableObject.Instantiate(loaderSloc.special.skillFamily);
                SkillFamily.Variant svar = new SkillFamily.Variant(); svar.skillDef = sdef;

                SkillDef sdefa = ScriptableObject.Instantiate(rexSloc.utility.skillFamily.variants[0].skillDef);
                SkillFamily sfama = ScriptableObject.Instantiate(rexSloc.utility.skillFamily);
                SkillFamily.Variant svara = new SkillFamily.Variant(); svara.skillDef = sdefa;
                //svara.unlockableDef = Unlockables.altSkill3UDef;

                sfam.variants = new SkillFamily.Variant[] { svar, svara };
                sfam.defaultVariantIndex = 0;
                ((UnityEngine.Object)sfam).name = "FriendUnit_Utility_Family";
                sdef.icon = FetchFromBundle<Sprite>("3.png");
                sdefa.icon = FetchFromBundle<Sprite>("3a.png");

                GenericSkill skillspec = body.AddComponent<GenericSkill>();

                SkillDef sdef3 = ScriptableObject.Instantiate(loaderSloc.special.skillFamily.variants[1].skillDef);
                SkillFamily sfam3 = ScriptableObject.Instantiate(loaderSloc.special.skillFamily);
                SkillFamily.Variant svar3 = new SkillFamily.Variant(); svar3.skillDef = sdef3;
                sfam3.variants = new SkillFamily.Variant[] { svar3 };
                sfam3.defaultVariantIndex = 0;
                ((UnityEngine.Object)sfam3).name = "FriendUnit_Special_Family";
                sdef3.icon = FetchFromBundle<Sprite>("4.png");

                sloc.special = skillspec;

                newFamilies = new List<SkillFamily>()
                {
                     sfam2,
                     sfam,
                     sfam3,
                };

                sloc.primary._skillFamily.variants[0].skillDef.icon = FetchFromBundle<Sprite>("1.png");

                sloc.secondary._skillFamily = newFamilies[0];
                sloc.secondary.skillName = newFamilies[0].variants[0].skillDef.skillName;

                sloc.utility._skillFamily = newFamilies[1];
                sloc.utility.skillName = newFamilies[1].variants[0].skillDef.skillName;

                sloc.special._skillFamily = newFamilies[2];
                sloc.special.skillName = newFamilies[2].variants[0].skillDef.skillName;

                ContentAddition.AddSkillDef(sdef);
                ContentAddition.AddSkillDef(sdefa);
                ContentAddition.AddSkillDef(sdef2);
                ContentAddition.AddSkillDef(sdef2a);
                ContentAddition.AddSkillDef(sdef3);

                ContentAddition.AddSkillFamily(sfam2);
                ContentAddition.AddSkillFamily(sfam);
                ContentAddition.AddSkillFamily(sfam3);

                ContentAddition.AddEntityState(typeof(KineticAuraImpactV2), out bool wasAdded);

                //Make SurvivorDef

                def = new SurvivorDef();
                def.bodyPrefab = body;
                def.displayNameToken = "FRIENDUNIT_BODY_NAME";
                def.cachedName = "FRIENDUNIT_BODY_NAME";
                def.descriptionToken = "Agile melee survivor that rams itself into enemies.";
                def.outroFlavorToken = "...and so he left, in search of a friend.";
                def.mainEndingEscapeFailureFlavorToken = "...and so he vanished, having never found a buddy.";
                def.desiredSortPosition = 22;

                def.displayPrefab = Fetch<GameObject>("RoR2/Base/Commando/CommandoDisplay.prefab");

                ccp = new CharacterCameraParams();
                ccp.data.minPitch.value = -70;
                ccp.data.minPitch.alpha = 0;

                ccp.data.maxPitch.value = 70;
                ccp.data.maxPitch.alpha = 0;

                ccp.data.wallCushion.value = 0.1f;
                ccp.data.wallCushion.alpha = 0;

                ccp.data.pivotVerticalOffset.value = 1.37f;
                ccp.data.pivotVerticalOffset.alpha = 1;

                ccp.data.idealLocalCameraPos.value = new Vector3(0,0,-10f);
                ccp.data.idealLocalCameraPos.alpha = 1;

                ccp.data.fov.value = 0;
                ccp.data.fov.alpha = 0;

                ccp.data.isFirstPerson.value = false;
                ccp.data.isFirstPerson.alpha = 0;

                ccp.minPitch = -70f;
                ccp.maxPitch = 70f;
                ccp.wallCushion = 0.1f;
                ccp.pivotVerticalOffset = 1.37f;
                ccp.standardLocalCameraPos = new Vector3(0, 0, -10f);
                def.bodyPrefab.GetComponent<CharacterBody>().preferredPodPrefab = Fetch<GameObject>("RoR2/Base/Toolbot/RoboCratePod.prefab");//BodyCatalog.GetBodyPrefab(BodyCatalog.FindBodyIndex("ToolbotBody")).GetComponent<CharacterBody>().preferredPodPrefab;
                def.bodyPrefab.GetComponent<NetworkIdentity>().localPlayerAuthority = true;
                def.bodyPrefab.AddComponent<BuddyPatcher>();
                def.bodyPrefab.GetComponent<CameraTargetParams>().cameraParams = ccp;
                def.bodyPrefab.GetComponent<CharacterBody>().subtitleNameToken = "Lost Companion";//"FRIENDUNIT_BODY_SUBTITLE";
                def.bodyPrefab.GetComponent<ExpansionRequirementComponent>().requireEntitlementIfPlayerControlled = true;
                foreach (GenericSkill skill in def.bodyPrefab.GetComponents<GenericSkill>())
                {
                    if (skill.skillFamily != null)
                        foreach (SkillFamily.Variant var in skill.skillFamily.variants)
                        {
                            switch (var.skillDef.skillNameToken)
                            {
                                case "":
                                    var.skillDef.skillNameToken = "Charge";
                                    var.skillDef.keywordTokens = new string[] { "KEYWORD_HEAVY", "KEYWORD_AGILE" };
                                    var.skillDef.skillDescriptionToken = "<style=cIsUtility>Heavy</style>. <style=cIsUtility>Agile</style>. Charge forward for <style=cIsDamage>400% damage</style>. <style=cIsDamage>Hold</style> to use.";
                                    break;
                                case "MAGE_SECONDARY_LIGHTNING_NAME":
                                    var.skillDef.skillNameToken = "Invalidate";
                                    var.skillDef.keywordTokens = new string[] { "KEYWORD_STUNNING" };
                                    var.skillDef.skillDescriptionToken = "<style=cIsDamage>Stunning</style>. Charge up and fire an <style=cIsDamage>exploding</style> ball of energy for <style=cIsDamage>400%-2000% damage</style>.";
                                    break;
                                case "LOADER_SPECIAL_NAME":
                                    var.skillDef.skillNameToken = "Electrified Probe";
                                    var.skillDef.skillDescriptionToken = "Deploy a floating probe that <style=cIsDamage>zaps</style> up to <style=cIsDamage>6</style> nearby enemies for <style=cIsDamage>100% damage</style>.";
                                    break;
                                case "LOADER_SPECIAL_ALT_NAME":
                                    var.skillDef.skillNameToken = "Slam";
                                    var.skillDef.keywordTokens = new string[] { "KEYWORD_STUNNING" };
                                    var.skillDef.skillDescriptionToken = "<style=cIsDamage>Stunning</style>. Slam onto the ground for <style=cIsDamage>1000% damage</style>.";
                                    break;
                                case "TREEBOT_UTILITY_NAME":
                                    var.skillDef.skillNameToken = "Sonic Boom";
                                    var.skillDef.keywordTokens = new string[] { "KEYWORD_WEAK" };
                                    var.skillDef.skillDescriptionToken = "<style=cIsDamage>Weaken</style>. Fire a <style=cIsUtility>Sonic Boom</style> that pushes you forwards.";
                                    break;
                                case "CHEF_SPECIAL_NAME":
                                    var.skillDef.skillNameToken = "Shock";
                                    var.skillDef.keywordTokens = new string[] { "KEYWORD_WEAK" };
                                    var.skillDef.skillDescriptionToken = "<style=cIsDamage>Weaken</style>. Fire shocking orbs in quick succession, dealing <style=cIsDamage>7x250% damage</style>.";
                                    break;
                            }
                        }
                }

                //Skin

                SkinDef skdef = Fetch<SkinDef>("RoR2/DLC3/FriendUnit/skinFriendUnitBodyDefault.asset");// SkinCatalog.GetBodySkinDef(BodyCatalog.FindBodyIndex("FriendUnitBody"), 0);

                SkinDefParams sdp = skdef.skinDefParamsAddress.LoadAssetAsync().WaitForCompletion();

                SkinDef skdef2 = ScriptableObject.Instantiate(skdef);

                SkinDefParams sdp2 = ScriptableObject.Instantiate(skdef2.skinDefParamsAddress.LoadAssetAsync().WaitForCompletion());


                SkinDefParams.GameObjectActivation act1 = new SkinDefParams.GameObjectActivation();
                act1.gameObject = body.transform.Find("ModelBase/mdlDefectiveUnit (1)/root/base/eye01/eye02/eye03/eye04/deadHeart").gameObject;
                act1.shouldActivate = true;
                SkinDefParams.GameObjectActivation act2 = new SkinDefParams.GameObjectActivation();
                act2.gameObject = body.transform.Find("ModelBase/mdlDefectiveUnit (1)/root/base/eye01/eye02/eye03/eye04/Crack").gameObject;
                act2.shouldActivate = true;

                sdp.gameObjectActivations = new SkinDefParams.GameObjectActivation[] { act1, act2 };    

                skdef2.skinDefParams = sdp2;
                skdef2.skinDefParamsAddress = new AssetReferenceT<SkinDefParams>("");

                SkinDefParams dusp = Fetch<SkinDef>("RoR2/DLC3/DefectiveUnit/skinDefectiveUnitBodyDefault.asset").skinDefParamsAddress.LoadAssetAsync().WaitForCompletion();// SkinCatalog.GetBodySkinDef(BodyCatalog.FindBodyIndex("DefectiveUnitBody"), 0).skinDefParamsAddress.LoadAssetAsync().WaitForCompletion();
                sdp2.lightReplacements[0].defaultColor = dusp.lightReplacements[0].defaultColor;
                for (int i = 0; i < sdp2.rendererInfos.Length; i++)
                {
                    sdp2.rendererInfos[i].defaultMaterialAddress = new AssetReferenceT<Material>("ae60c16e6c956da4dbac240156e4772c");
                }

                SkinDefParams.GameObjectActivation act3 = new SkinDefParams.GameObjectActivation();
                act3.gameObject = body.transform.Find("ModelBase/mdlDefectiveUnit (1)/root/base/eye01/eye02/eye03/eye04/deadHeart").gameObject;
                act3.shouldActivate = false;
                SkinDefParams.GameObjectActivation act4 = new SkinDefParams.GameObjectActivation();
                act4.gameObject = body.transform.Find("ModelBase/mdlDefectiveUnit (1)/root/base/eye01/eye02/eye03/eye04/Crack").gameObject;
                act4.shouldActivate = false;

                sdp2.gameObjectActivations = new SkinDefParams.GameObjectActivation[] {act3, act4};

                //other stuff
                SkinDef[] list = new SkinDef[] { skdef, skdef2 };

                skdef.nameToken = "Default";
                skdef.name = "Default";
                skdef2.nameToken = "Invalidator";
                skdef2.name = "Invalidator";

                skdef.icon = FetchFromBundle<Sprite>("swatch1.png");
                skdef2.icon = FetchFromBundle<Sprite>("swatch2.png");

                R2API.Skins.AddSkinToCharacter(body, skdef2);

                ContentAddition.AddSurvivorDef(getdef());
            }
            candoshit = true;
        }
    }
}
