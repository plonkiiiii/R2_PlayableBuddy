using BepInEx;
using HarmonyLib;
using HG;
using KinematicCharacterController;
using PlayableBuddy.Scripts;
using R2API;
using R2API.Utils;
using RoR2;
using RoR2.ExpansionManagement;
using RoR2.Skills;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine; 
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using static PlayableBuddy.SMPluginInfo;
using static PlayableBuddy.Scripts.Localization;
using PlayableBuddy.Scripts.EStates;
using System.Linq;
using RoR2.WwiseUtils;

namespace PlayableBuddy
{
    public static class SMPluginInfo
    {
        public const string guid = "plonk.playableBuddy", modName = "Playable BestBuddy", ver = "0.0.99";
    }

    [BepInDependency("com.bepis.r2api", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("com.bepis.r2api.skins", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("com.bepis.r2api.content_management", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("com.bepis.r2api.language", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("com.bepis.r2api.prefab", BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency("com.bepis.r2api.sound", BepInDependency.DependencyFlags.HardDependency)]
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
                GameObject body = R2API.PrefabAPI.InstantiateClone(Fetch<GameObject>("RoR2/DLC3/FriendUnit/FriendUnitBody.prefab"), "PlayableFriendUnitBody");
                body.name = "PlayableFriendUnitBody";

                body.GetComponent<EntityStateMachine>().initialStateType.typeName = "EntityStates.SpawnTeleporterState";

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
                SkillDef sdef4 = new();
                sdef4.skillNameToken = "EVED_PLAYABLE_FRIENDUNIT_BODY_SPECIAL_ALT";
                sdef4.skillDescriptionToken = "EVED_PLAYABLE_FRIENDUNIT_BODY_SPECIAL_ALT_DESC";
                sdef4.activationState._typeName = typeof(SacrificeSpecial).FullName;
                sdef4.activationState._stateType = typeof(SacrificeSpecial);
                sdef4.activationStateMachineName = "Special";
                sdef4.attackSpeedBuffsRestockSpeed = false;
                sdef4.autoHandleLuminousShot = true;
                sdef4.baseMaxStock = 1;
                sdef4.baseRechargeInterval = 15;
                sdef4.beginSkillCooldownOnSkillEnd = true;
                sdef4.canceledFromSprinting = false;
                sdef4.cancelSprintingOnActivation = false;
                sdef4.dontAllowPastMaxStocks = true;
                sdef4.forceSprintDuringState = true;
                sdef4.fullRestockOnAssign = false;
                sdef4.hideCooldown = false;
                sdef4.hideStockCount = false;
                sdef4.interruptPriority = EntityStates.InterruptPriority.PrioritySkill;
                sdef4.isCombatSkill = true;
                sdef4.isCooldownBlockedUntilManuallyReset = false;
                sdef4.keywordTokens = new[] { "KEYWORD_STUNNING", "KEYWORD_PERCENT_HP" };
                sdef4.mustKeyPress = true;
                sdef4.rechargeStock = 1;
                sdef4.requiredStock = 1;
                sdef4.resetCooldownTimerOnUse = false;
                sdef4.stockToConsume = 1;
                sdef4.suppressSkillActivation = false;
                sdef4.triggeredByPressRelease = false;

                EntityStateMachine sesm = body.AddComponent<EntityStateMachine>();
                sesm.customName = "Special";
                sesm.mainStateType._stateType = typeof(EntityStates.Idle);
                sesm.mainStateType._typeName = typeof(EntityStates.Idle).FullName;
                sesm.initialStateType._stateType = typeof(EntityStates.Idle);
                sesm.initialStateType._typeName = typeof(EntityStates.Idle).FullName;
                NetworkStateMachine nsm = body.GetComponent<NetworkStateMachine>();
                List<EntityStateMachine> sms = nsm.stateMachines.ToList();
                sms.Add(sesm);
                nsm.stateMachines = sms.ToArray();

                SkillFamily sfam3 = ScriptableObject.Instantiate(loaderSloc.special.skillFamily);
                SkillFamily.Variant svar3 = new SkillFamily.Variant(); svar3.skillDef = sdef3;
                SkillFamily.Variant svar4 = new SkillFamily.Variant(); svar4.skillDef = sdef4;
                sfam3.variants = new SkillFamily.Variant[] { svar3, svar4 };
                sfam3.defaultVariantIndex = 0;
                ((UnityEngine.Object)sfam3).name = "FriendUnit_Special_Family";
                sdef3.icon = FetchFromBundle<Sprite>("4.png");
                sdef4.icon = FetchFromBundle<Sprite>("4a.png");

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

                ContentAddition.AddSkillDef(sdef); // utility 
                ContentAddition.AddSkillDef(sdefa); // utility alt
                ContentAddition.AddSkillDef(sdef2); // secondary
                ContentAddition.AddSkillDef(sdef2a); // secondary alt
                ContentAddition.AddSkillDef(sdef3); // special
                ContentAddition.AddSkillDef(sdef4); // special alt

                ContentAddition.AddSkillFamily(sfam2); // secondary
                ContentAddition.AddSkillFamily(sfam); // utility
                ContentAddition.AddSkillFamily(sfam3); // special

                ContentAddition.AddEntityState(typeof(KineticAuraImpactV2), out bool wasAdded); // primary
                ContentAddition.AddEntityState(typeof(SacrificeSpecial), out bool wasAdded1); // spec alt

                if (body.TryGetComponent<CharacterBody>(out CharacterBody cb))
                {
                    body.GetComponent<KinematicCharacterMotor>().playerCharacter = true;
                    Destroy(body.GetComponent<GenericInteraction>());
                    Destroy(body.GetComponent<Highlight>());
                    Destroy(body.GetComponent<FriendUnitController>());
                    ModelLocator locator = body.GetComponent<ModelLocator>();
                    body.AddComponent<BuddyScaler>().body = cb;
                    locator.modelTransform.localScale = Vector3.one * 0.5f;
                    locator.modelTransform.Find("root/base/VFX/Damage Field").localScale = Vector3.one * 0.5f;
                    locator.modelTransform.Find("root/base/VFX/Zappies").localScale = Vector3.one * 0.5f;
                    locator.modelTransform.Find("root/base/VFX/Particles").localScale = Vector3.one * 0.5f;
                    locator.modelTransform.Find("root/base/VFX/Trail").localScale = Vector3.one * 0.5f;
                    locator.modelTransform.Find("root/base/VFX/Aura").localScale = Vector3.one * 0.5f;
                    locator.modelTransform.Find("root/base/InteractableCollider").gameObject.SetActive(false);
                    locator.modelTransform.GetComponent<HitBoxGroup>().hitBoxes[0].transform.localScale *= 3;
                    locator.modelTransform.GetComponent<HitBoxGroup>().hitBoxes[0].transform.localPosition = Vector3.down;
                    cb.baseMoveSpeed = 7;
                    cb.baseMaxHealth = 150;
                    cb.levelMaxHealth = 40;
                    cb.baseAcceleration = 24;
                    cb.baseJumpPower = 20;
                    cb.baseRegen = 2.5f;
                    cb.levelRegen = 0.5f;
                    cb.baseDamage = 10;
                    cb.levelDamage = 2f;
                    cb.bodyFlags = CharacterBody.BodyFlags.SprintAnyDirection | CharacterBody.BodyFlags.ImmuneToExecutes;
                    body.GetComponent<SpecialObjectAttributes>().behavioursToDisable.Clear();
                    CharacterMotor motor = body.GetComponent<CharacterMotor>();
                    motor.airControl = 0.25f;
                    motor.disableAirControlUntilCollision = false;
                }
                body.EnsureComponent<KeyItemSlot>();
                foreach (EntityStateMachine mach in body.GetComponents<EntityStateMachine>())
                {
                    if (mach.customName == "Body")
                    {
                        body.GetComponent<SkillLocator>().utility.stateMachine = mach;
                    }
                }

                //Make SurvivorDef

                def = new SurvivorDef();
                def.bodyPrefab = body;
                def.displayNameToken = "EVED_PLAYABLE_FRIENDUNIT_BODY_NAME";
                def.cachedName = "EVED_PLAYABLE_FRIENDUNIT_BODY_NAME";
                def.descriptionToken = "EVED_PLAYABLE_FRIENDUNIT_BODY_DESCRIPTION";
                def.outroFlavorToken = "EVED_PLAYABLE_FRIENDUNIT_BODY_OUTRO_FLAVOUR";
                def.mainEndingEscapeFailureFlavorToken = "EVED_PLAYABLE_FRIENDUNIT_BODY_OUTRO_FAIL";
                def.desiredSortPosition = 22;

                def.displayPrefab = Fetch<GameObject>("RoR2/Base/Commando/CommandoDisplay.prefab");

                ccp = new CharacterCameraParams();
                ccp.data.minPitch.value = -70;
                ccp.data.minPitch.alpha = 0;

                ccp.data.maxPitch.value = 70;
                ccp.data.maxPitch.alpha = 0;

                ccp.data.wallCushion.value = 0.1f;
                ccp.data.wallCushion.alpha = 0;

                ccp.data.pivotVerticalOffset.value = 1.5f;
                ccp.data.pivotVerticalOffset.alpha = 1;

                ccp.data.idealLocalCameraPos.value = new Vector3(0,0,-7f);
                ccp.data.idealLocalCameraPos.alpha = 1;

                ccp.data.fov.value = 0;
                ccp.data.fov.alpha = 0;

                ccp.data.isFirstPerson.value = false;
                ccp.data.isFirstPerson.alpha = 0;

                body.GetComponent<CharacterBody>().preferredPodPrefab = Fetch<GameObject>("RoR2/Base/Toolbot/RoboCratePod.prefab");//BodyCatalog.GetBodyPrefab(BodyCatalog.FindBodyIndex("ToolbotBody")).GetComponent<CharacterBody>().preferredPodPrefab;
                body.GetComponent<NetworkIdentity>().localPlayerAuthority = true;
                body.GetComponent<CameraTargetParams>().cameraParams = ccp;
                body.GetComponent<CharacterBody>().subtitleNameToken = "EVED_PLAYABLE_FRIENDUNIT_BODY_BOSS_SUB";//"FRIENDUNIT_BODY_SUBTITLE";
                body.GetComponent<ExpansionRequirementComponent>().requireEntitlementIfPlayerControlled = true;
                foreach (GenericSkill skill in body.GetComponents<GenericSkill>())
                {
                    if (skill.skillFamily != null)
                        foreach (SkillFamily.Variant var in skill.skillFamily.variants)
                        {
                            switch (var.skillDef.skillNameToken)
                            {
                                case "":
                                    var.skillDef.skillNameToken = "EVED_PLAYABLE_FRIENDUNIT_BODY_PRIMARY";
                                    var.skillDef.keywordTokens = new string[] { "KEYWORD_HEAVY", "KEYWORD_AGILE" };
                                    
                                    var.skillDef.skillDescriptionToken = "EVED_PLAYABLE_FRIENDUNIT_BODY_PRIMARY_DESC";
                                    break;
                                case "MAGE_SECONDARY_LIGHTNING_NAME":
                                    var.skillDef.skillNameToken = "EVED_PLAYABLE_FRIENDUNIT_BODY_SECONDARY";
                                    var.skillDef.keywordTokens = new string[] { "KEYWORD_STUNNING" };
                                    var.skillDef.skillDescriptionToken = "EVED_PLAYABLE_FRIENDUNIT_BODY_SECONDARY_DESC";
                                    break;
                                case "LOADER_SPECIAL_NAME":
                                    var.skillDef.skillNameToken = "EVED_PLAYABLE_FRIENDUNIT_BODY_UTILITY";
                                    var.skillDef.skillDescriptionToken = "EVED_PLAYABLE_FRIENDUNIT_BODY_UTILITY_DESC";
                                    break;
                                case "LOADER_SPECIAL_ALT_NAME":
                                    var.skillDef.skillNameToken = "EVED_PLAYABLE_FRIENDUNIT_BODY_SPECIAL";
                                    var.skillDef.keywordTokens = new string[] { "KEYWORD_STUNNING" };
                                    var.skillDef.skillDescriptionToken = "EVED_PLAYABLE_FRIENDUNIT_BODY_SPECIAL_DESC";
                                    break;
                                case "TREEBOT_UTILITY_NAME":
                                    var.skillDef.skillNameToken = "EVED_PLAYABLE_FRIENDUNIT_BODY_UTILITY_ALT";
                                    var.skillDef.keywordTokens = new string[] { "KEYWORD_WEAK" };
                                    var.skillDef.skillDescriptionToken = "EVED_PLAYABLE_FRIENDUNIT_BODY_UTILITY_ALT_DESC";
                                    break;
                                case "CHEF_SPECIAL_NAME":
                                    var.skillDef.skillNameToken = "EVED_PLAYABLE_FRIENDUNIT_BODY_SECONDARY_ALT";
                                    var.skillDef.keywordTokens = new string[] { "KEYWORD_WEAK" };
                                    var.skillDef.skillDescriptionToken = "EVED_PLAYABLE_FRIENDUNIT_BODY_SECONDARY_ALT_DESC";
                                    break;
                            }
                        }
                }

                //Skin

                SkinDef skdef = Instantiate(Fetch<SkinDef>("RoR2/DLC3/FriendUnit/skinFriendUnitBodyDefault.asset"));// SkinCatalog.GetBodySkinDef(BodyCatalog.FindBodyIndex("FriendUnitBody"), 0);

                SkinDefParams sdp = Instantiate(skdef.skinDefParamsAddress.LoadAssetAsync().WaitForCompletion());

                SkinDef skdef2 = Instantiate(skdef);

                SkinDefParams sdp2 = Instantiate(skdef2.skinDefParamsAddress.LoadAssetAsync().WaitForCompletion());

                skdef.rootObject = body.transform.Find("ModelBase/mdlDefectiveUnit (1)").gameObject;
                skdef2.rootObject = body.transform.Find("ModelBase/mdlDefectiveUnit (1)").gameObject;

                skdef.skinDefParams = sdp;
                skdef.skinDefParamsAddress = new AssetReferenceT<SkinDefParams>("");
                skdef2.skinDefParams = sdp2;
                skdef2.skinDefParamsAddress = new AssetReferenceT<SkinDefParams>("");

                Transform modelBase = body.transform.Find("ModelBase/mdlDefectiveUnit (1)");

                sdp.meshReplacements[0].renderer = modelBase.Find("mesh_Body").GetComponent<Renderer>();
                sdp.meshReplacements[1].renderer = modelBase.Find("mesh_Eye").GetComponent<Renderer>();
                sdp.meshReplacements[2].renderer = modelBase.Find("root/base/eye01/eye02/eye03/eye04/Crack").GetComponent<Renderer>();
                sdp2.meshReplacements = sdp.meshReplacements;

                sdp.lightReplacements[0].light = modelBase.Find("root/base/eye01/eye02/eye03/eye04/Point Light (6)").GetComponent<Light>();
                sdp2.lightReplacements[0].light = sdp.lightReplacements[0].light;

                sdp.rendererInfos[0].renderer = modelBase.Find("mesh_Body").GetComponent<Renderer>();
                sdp.rendererInfos[1].renderer = modelBase.Find("mesh_Eye").GetComponent<Renderer>();
                sdp.rendererInfos[2].renderer = modelBase.Find("root/base/eye01/eye02/eye03/eye04/Crack").GetComponent<Renderer>();
                
                sdp2.rendererInfos[0].renderer = modelBase.Find("mesh_Body").GetComponent<Renderer>();
                sdp2.rendererInfos[1].renderer = modelBase.Find("mesh_Eye").GetComponent<Renderer>();
                sdp2.rendererInfos[2].renderer = modelBase.Find("root/base/eye01/eye02/eye03/eye04/Crack").GetComponent<Renderer>();

                SkinDefParams.GameObjectActivation act1 = new SkinDefParams.GameObjectActivation();
                act1.gameObject = modelBase.Find("root/base/eye01/eye02/eye03/eye04/deadHeart").gameObject;
                act1.shouldActivate = true;
                SkinDefParams.GameObjectActivation act2 = new SkinDefParams.GameObjectActivation();
                act2.gameObject = modelBase.Find("root/base/eye01/eye02/eye03/eye04/Crack").gameObject;
                act2.shouldActivate = true;

                sdp.gameObjectActivations = new SkinDefParams.GameObjectActivation[] { act1, act2 };    

                SkinDefParams dusp = Fetch<SkinDef>("RoR2/DLC3/DefectiveUnit/skinDefectiveUnitBodyDefault.asset").skinDefParamsAddress.LoadAssetAsync().WaitForCompletion();// SkinCatalog.GetBodySkinDef(BodyCatalog.FindBodyIndex("DefectiveUnitBody"), 0).skinDefParamsAddress.LoadAssetAsync().WaitForCompletion();
                sdp2.lightReplacements[0].defaultColor = dusp.lightReplacements[0].defaultColor;
                for (int i = 0; i < sdp2.rendererInfos.Length; i++)
                {
                    sdp2.rendererInfos[i].defaultMaterialAddress = new AssetReferenceT<Material>("ae60c16e6c956da4dbac240156e4772c");
                }

                SkinDefParams.GameObjectActivation act3 = new SkinDefParams.GameObjectActivation();
                act3.gameObject = modelBase.Find("root/base/eye01/eye02/eye03/eye04/deadHeart").gameObject;
                act3.shouldActivate = false;
                SkinDefParams.GameObjectActivation act4 = new SkinDefParams.GameObjectActivation();
                act4.gameObject = modelBase.Find("root/base/eye01/eye02/eye03/eye04/Crack").gameObject;
                act4.shouldActivate = false;

                sdp2.gameObjectActivations = new SkinDefParams.GameObjectActivation[] {act3, act4};

                //other stuff
                SkinDef[] list = new SkinDef[] { skdef, skdef2 };
                sdefs_dbg = list;
                body.GetComponentInChildren<ModelSkinController>().skins = new SkinDef[0];

                skdef.nameToken = "Default";
                skdef.name = "Default";
                skdef2.nameToken = "Invalidator";
                skdef2.name = "Invalidator";

                skdef.icon = FetchFromBundle<Sprite>("swatch1.png");
                skdef2.icon = FetchFromBundle<Sprite>("swatch2.png");

                R2API.Skins.AddSkinToCharacter(body, skdef);
                R2API.Skins.AddSkinToCharacter(body, skdef2);

                // Sounds

                

                // Body and Def

                ContentAddition.AddBody(body);

                ContentAddition.AddSurvivorDef(def);

                foreach (KeyValuePair<string, string> token in localization)
                {
                    R2API.LanguageAPI.Add(token.Key, token.Value);
                }
            }
            candoshit = true;
        }
    }
}
