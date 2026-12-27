using HarmonyLib;
using UnityEngine;
using RoR2;
using System.Collections.Generic;
using System.Linq;
using EntityStates.FriendUnit;
using RoR2.SurvivorMannequins;
using UnityEngine.Networking;
using EntityStates.Mage.Weapon;
using System;
using EntityStates.Loader;
using EntityStates.Chef;
using EntityStates.Treebot.Weapon;
using RoR2.Projectile;
using RoR2.UI;
using static PlayableBuddy.MainCode;
using static UnityEngine.Object;
using System.CodeDom;

namespace PlayableBuddy.Scripts
{
    [HarmonyPatch]
    public static class Patches
    {
        [HarmonyPrefix]
        [HarmonyPatch(typeof(BodyCatalog), nameof(BodyCatalog.Init))]
        [HarmonyPatch(typeof(SkinCatalog), nameof(SkinCatalog.Init))]
        public static void Test()
        {
            Debug.Log("Setup Setup Setup Setup Setup Setup Setup Setup Setup Setup Setup Setup Setup Setup Setup Setup Setup Setup ");
        }
        [HarmonyPrefix]
        [HarmonyPatch(typeof(SurvivorCatalog), nameof(SurvivorCatalog.Init))]
        public static void SurvivorCatalogPatch()
        {

        }
        [HarmonyPrefix, HarmonyPatch(typeof(KineticAura), nameof(KineticAura.FixedUpdate))]
        public static bool KineticAuraPatch1(KineticAura __instance)
        {
            KineticAura s = __instance;
            if (!s.characterBody.isPlayerControlled) return true;
            s.fixedAge += s.GetDeltaTime();
            if (s.isAuthority)
            {
                if (!s.hasLaunched)
                {
                    if (s.fixedAge >= s.chargeBeforeLaunch)
                    {
                        EffectData effectData = new EffectData
                        {
                            origin = s.characterBody.corePosition,
                            scale = s.characterBody.radius,
                            rotation = Util.QuaternionSafeLookRotation(s.inputBank.aimDirection)
                        };
                        effectData.SetHurtBoxReference(s.characterBody.mainHurtBox);
                        Util.PlaySound(KineticAura.launchSoundString, s.gameObject);
                        EffectManager.SpawnEffect(s.launchEffectPrefab, effectData, true);
                        s.hasLaunched = true;
                        if (s.isAuthority && UnityEngine.Random.Range(0f, 100f) <= KineticAura.shriekSoundChance)
                        {
                            Util.PlaySound(KineticAura.shriekSoundName, s.outer.gameObject);
                        }
                    }
                    return false;
                }
                if (s.fixedAge >= s.chargeBeforeLaunch + s.minimumDuration && !s.IsKeyDownAuthority())
                {
                    s.outer.SetNextStateToMain();
                    return false;
                }
                s.resetTimer += Time.deltaTime;
                if (s.resetTimer >= KineticAura.refreshTime)
                {
                    s.victimsStruck = new List<HurtBox>();
                    s.resetTimer -= KineticAura.refreshTime;
                }
                if (s.characterBody)
                {
                    s.characterBody.isSprinting = true;
                }
                if (s.characterDirection)
                {
                    s.characterDirection.turnSpeed = s.baseTurnSpeed * s.characterBody.moveSpeed / s.characterBody.baseMoveSpeed;
                }
                s.UpdateDirection();
                /*if (s.isAuthority && HGPhysics.DoesOverlapSphere(s.characterBody.corePosition + s.idealDirection.normalized * s.characterBody.radius, s.characterBody.radius * 0.5f, LayerIndex.world.mask, 0))
                {
                    s.outer.SetNextState(new KineticAuraImpact
                    {
                        idealDirection = s.idealDirection,
                        damageBoostFromSpeed = s.GetDamageBoostFromSpeed(),
                        isCrit = s.attack.isCrit
                    });
                    return false;
                }*/
                if (!s.inHitPause)
                {
                    if (s.characterDirection)
                    {
                        s.characterDirection.moveVector = s.idealDirection;
                        if (s.characterMotor && !s.characterMotor.disableAirControlUntilCollision)
                        {
                            s.characterMotor.rootMotion += s.GetIdealVelocity() * s.GetDeltaTime();
                        }
                    }
                    s.attack.damage = s.damageStat * (KineticAura.chargeDamageCoefficient * s.GetDamageBoostFromSpeed());

                    if (s.attack.Fire(s.victimsStruck))
                    {
                        if (s.victimsStruck.Contains(s.currentTarget))
                        {
                            s.currentTarget = null;
                        }
                        Util.PlaySound(KineticAura.impactSoundString, s.gameObject);
                        s.inHitPause = true;
                        s.hitPauseTimer = KineticAura.hitPauseDuration;
                        s.AddRecoil(-0.5f * KineticAura.recoilAmplitude, -0.5f * KineticAura.recoilAmplitude, -0.5f * KineticAura.recoilAmplitude, 0.5f * KineticAura.recoilAmplitude);
                        for (int i = 0; i < s.victimsStruck.Count; i++)
                        {
                            float num = 0f;
                            HurtBox hurtBox = s.victimsStruck[i];
                            if (hurtBox.healthComponent)
                            {
                                CharacterMotor component = hurtBox.healthComponent.GetComponent<CharacterMotor>();
                                if (component)
                                {
                                    num = component.mass;
                                }
                                else
                                {
                                    Rigidbody component2 = hurtBox.healthComponent.GetComponent<Rigidbody>();
                                    if (component2)
                                    {
                                        num = component2.mass;
                                    }
                                }
                                if (num >= KineticAura.massThresholdForKnockback)
                                {
                                    s.outer.SetNextState(new KineticAuraImpactV2
                                    {
                                        victimHealthComponent = hurtBox.healthComponent,
                                        victimHurtBox = hurtBox,
                                        idealDirection = s.idealDirection,
                                        damageBoostFromSpeed = s.GetDamageBoostFromSpeed(),
                                        isCrit = s.RollCrit()
                                    });
                                    return false;
                                }
                            }
                        }
                        return false;
                    }
                }
                else
                {
                    s.characterMotor.velocity = Vector3.zero;
                    s.hitPauseTimer -= s.GetDeltaTime();
                    if (s.hitPauseTimer < 0f)
                    {
                        s.inHitPause = false;
                        return false;
                    }
                }
            }
            return false;
        }

        [HarmonyPrefix, HarmonyPatch(typeof(KineticAura), nameof(KineticAura.OnEnter))]
        public static bool KineticAuraPatch2(KineticAura __instance)
        {
            KineticAura s = __instance;
            if (!s.characterBody.isPlayerControlled) return true;
            if (s.characterBody)
            {
                s.attackSpeedStat = s.characterBody.attackSpeed;
                s.damageStat = s.characterBody.damage;
                s.critStat = s.characterBody.crit;
                s.moveSpeedStat = s.characterBody.moveSpeed;
            }
            if (s.isAuthority)
            {
                s.UpdateDirection();
            }
            if (s.startEffectPrefab && s.characterBody)
            {
                EffectData effectData = new EffectData();
                effectData.origin = s.characterBody.corePosition;
                effectData.SetHurtBoxReference(s.characterBody.mainHurtBox);
                EffectManager.SpawnEffect(s.startEffectPrefab, effectData, false);
            }
            if (s.characterDirection)
            {
                s.baseTurnSpeed = s.characterDirection.turnSpeed;
                float num = s.characterBody ? (s.characterBody.baseMoveSpeed * s.characterBody.sprintingSpeedMultiplier) : 17.4f;
                s.baseTurnSpeed *= Mathf.Max(1f, s.moveSpeedStat / num);
                s.characterDirection.forward = s.idealDirection;
            }
            if (s.characterMotor && s.characterMotor.isGrounded)
            {
                s.SmallHop(s.characterMotor, s.characterBody.moveSpeed * KineticAura.initialHopVelocity);
            }
            Transform transform = s.FindModelChild(KineticAura.EffectChildName);
            if (transform)
            {
                transform.gameObject.SetActive(true);
            }
            s.hasLaunched = false;
            s.soundID = Util.PlaySound(KineticAura.startSoundString, s.gameObject);
            if (NetworkServer.active)
            {
                //s.characterBody.AddBuff(RoR2Content.Buffs.ArmorBoost);
            }
            HitBoxGroup hitBoxGroup = null;
            Transform modelTransform = s.GetModelTransform();
            if (modelTransform)
            {
                hitBoxGroup = modelTransform.GetComponent<HitBoxGroup>();
            }
            s.attack = new OverlapAttack();
            s.attack.attacker = s.gameObject;
            s.attack.inflictor = s.gameObject;
            s.attack.teamIndex = s.GetTeam();
            s.attack.damage = KineticAura.chargeDamageCoefficient * s.damageStat;
            s.attack.damageColorIndex = DamageColorIndex.Default;
            s.attack.hitEffectPrefab = KineticAura.impactEffectPrefab;
            s.attack.forceVector = Vector3.up * KineticAura.upwardForceMagnitude;
            s.attack.pushAwayForce = KineticAura.awayForceMagnitude;
            s.attack.hitBoxGroup = hitBoxGroup;
            s.attack.retriggerTimeout = KineticAura.refreshTime;
            s.attack.damageType.damageSource = DamageSource.Secondary;
            s.attack.isCrit = false;// s.RollCrit();
            s.currentMult = 1f;
            s.attack.procCoefficient = 1.5f;
            return false;
        }

        [HarmonyPrefix, HarmonyPatch(typeof(KineticAura), nameof(KineticAura.OnExit))]
        public static bool KineticAuraPatch3(KineticAura __instance)
        {
            KineticAura s = __instance;
            if (!s.characterBody.isPlayerControlled) return true;
            //s.OnExit();
            Transform transform = s.FindModelChild(KineticAura.EffectChildName);
            if (transform)
            {
                transform.gameObject.SetActive(false);
            }
            AkSoundEngine.StopPlayingID(s.soundID);
            Util.PlaySound(KineticAura.endSoundString, s.gameObject);
            if (s.characterDirection)
            {
                s.characterDirection.turnSpeed = s.baseTurnSpeed;
            }
            if (!s.outer.destroying && s.characterBody)
            {
                if (s.endEffectPrefab)
                {
                    EffectManager.SpawnEffect(s.endEffectPrefab, new EffectData
                    {
                        origin = s.characterBody.corePosition
                    }, false);
                }
                s.characterBody.isSprinting = false;
                if (NetworkServer.active)
                {
                    //s.characterBody.RemoveBuff(RoR2Content.Buffs.ArmorBoost);
                }
            }
            if (s.characterMotor && !s.characterMotor.disableAirControlUntilCollision)
            {
                s.characterMotor.velocity += s.GetIdealVelocity();
            }
            return false;
        }

        [HarmonyPrefix, HarmonyPatch(typeof(KineticAura), nameof(KineticAura.UpdateDirection))]
        public static bool KineticAuraPatch4(KineticAura __instance)
        {
            KineticAura s = __instance;
            if (!s.characterBody.isPlayerControlled) return true;
            s.idealDirection = Vector3.MoveTowards(s.idealDirection, s.inputBank.aimDirection.normalized, s.GetDeltaTime() * 5);
            return false;
        }
        /*[HarmonyPrefix, HarmonyPatch(typeof(EntityStateMachine), nameof(EntityStateMachine.Awake))]
        public static void ESMPatch1(EntityStateMachine __instance)
        {
            if (__instance.TryGetComponent<CharacterBody>(out CharacterBody body))
            {
                if (body.isPlayerControlled)
                {
                    if (__instance.initialStateType.typeName == "EntityStates.DefectiveUnit.SpawnState")
                    {
                        __instance.initialStateType.typeName = "EntityStates.SpawnTeleporterState";
                    }
                }
            }
        }*/

        [HarmonyPrefix, HarmonyPatch(typeof(BaseThrowBombState), nameof(BaseThrowBombState.Fire))]
        public static void BtbsPatch1(BaseThrowBombState __instance)
        {
            Debug.Log(__instance.maxDamageCoefficient);
            Debug.Log(__instance.gameObject);
        }

        [HarmonyPrefix, HarmonyPatch(typeof(Glaze), nameof(Glaze.OnEnter))]
        public static bool GlazePatch1(Glaze __instance)
        {
            Glaze s = __instance;
            if (!__instance.characterBody) return true;
            if (!__instance.characterBody.isPlayerControlled) return true;
            if (__instance.characterBody.baseNameToken != "FRIENDUNIT_BODY_NAME") return true;
            if (s.characterBody)
            {
                s.attackSpeedStat = s.characterBody.attackSpeed;
                s.damageStat = s.characterBody.damage;
                s.critStat = s.characterBody.crit;
                s.moveSpeedStat = s.characterBody.moveSpeed;
            }
            s.duration = Glaze.baseDuration / s.attackSpeedStat;
            s.modelTransform = s.GetModelTransform();
            s.StartAimMode(2f, false);
            return false;
        }
        [HarmonyPrefix, HarmonyPatch(typeof(Glaze), nameof(Glaze.FixedUpdate))]
        public static bool GlazePatch2(Glaze __instance)
        {
            if (!__instance.characterBody) return true;
            if (!__instance.characterBody.isPlayerControlled) return true;
            if (__instance.characterBody.baseNameToken != "FRIENDUNIT_BODY_NAME") return true;
            __instance.duration = 0;
            return true;
        }
        [HarmonyPrefix, HarmonyPatch(typeof(Glaze), nameof(Glaze.FireGrenade))]
        public static bool GlazePatch3(Glaze __instance, ref string targetMuzzle)
        {
            Glaze s = __instance;
            if (!__instance.characterBody) return true;
            if (!__instance.characterBody.isPlayerControlled) return true;
            if (__instance.characterBody.baseNameToken != "FRIENDUNIT_BODY_NAME") return true;
            Ray projectileRay = s.GetAimRay();
            if (s.modelTransform)
            {
                ChildLocator component = s.modelTransform.GetComponent<ChildLocator>();
                if (component)
                {
                    Transform transform = component.FindChild(targetMuzzle);
                    if (transform)
                    {
                        projectileRay.origin = transform.position;
                    }
                }
            }
            s.AddRecoil(-1f * Glaze.recoilAmplitude, -2f * Glaze.recoilAmplitude, -1f * Glaze.recoilAmplitude, 1f * Glaze.recoilAmplitude);
            if (Glaze.effectPrefab)
            {
                EffectManager.SimpleMuzzleFlash(Glaze.effectPrefab, s.gameObject, targetMuzzle, false);
            }
            if (s.isAuthority)
            {
                float num;
                float num2;
                if (s.grenadeCount < 3)
                {
                    num = 0f;
                    num2 = 0f;
                }
                else
                {
                    num = UnityEngine.Random.Range(0f, s.characterBody.spreadBloomAngle + Glaze.xDeviationSpread) * 0.5f;
                    num2 = UnityEngine.Random.Range(0f, 360f);
                }
                Vector3 up = Vector3.up;
                Vector3 vector = Vector3.Cross(up, projectileRay.direction);
                Vector3 vector2 = Quaternion.Euler(0f, 0f, num2) * (Quaternion.Euler(num, 0f, 0f) * Vector3.forward);
                float y = vector2.y;
                vector2.y = 0f;
                float num3 = Mathf.Atan2(vector2.z, vector2.x) * 57.29578f - 90f;
                float num4 = Mathf.Atan2(y, vector2.magnitude) * 57.29578f;// + Glaze.arcAngle*0.5f;
                Vector3 forward = Quaternion.AngleAxis(num3, up) * (Quaternion.AngleAxis(num4, vector) * projectileRay.direction);
                Util.PlaySound("Play_lunar_exploder_m1_fire", s.characterBody.gameObject);
                bool flag = UnityEngine.Random.Range(0f, 100f) < 50f / 7f * (7f - s.grenadeCount);
                if(s.characterBody?.master?.luck > 0)
                    for (int i = 0; i < s.characterBody.master.luck; i++)
                    {
                        if (!flag)
                        {
                            flag = UnityEngine.Random.Range(0f, 100f) < 50f / 7f * (7f - s.grenadeCount);
                        }
                        if (flag) break;
                    }
                if(s.characterBody?.master?.luck < 0)
                    for (int i = 0; i < -s.characterBody.master.luck; i++)
                    {
                        if (flag)
                        {
                            flag = UnityEngine.Random.Range(0f, 100f) < 50f / 7f * (7f - s.grenadeCount);
                        }
                        if (!flag) break;
                    }
                FireProjectileInfo fireProjectileInfo = new FireProjectileInfo
                {
                    projectilePrefab = mageLightingProj,
                    position = s.GetAimRay().origin,
                    rotation = Util.QuaternionSafeLookRotation(forward),
                    owner = s.gameObject,
                    damage = s.damageStat * Buddy.damageCoefficient,
                    force = 0f,
                    crit = s.RollCrit(),
                    damageTypeOverride = new DamageTypeCombo?(new DamageTypeCombo(flag?DamageType.WeakOnHit:DamageType.Generic, DamageTypeExtended.Electrical, DamageSource.Secondary)),
                };
                //s.ModifyProjectileInfo(ref fireProjectileInfo);
                ProjectileManager.instance.FireProjectile(fireProjectileInfo);
            }
            s.characterBody.AddSpreadBloom(Glaze.spreadBloomValue);
            return false;
        }

        [HarmonyPrefix, HarmonyPatch(typeof(GroundSlam), nameof(GroundSlam.OnEnter))]
        public static void SlamPatch1(GroundSlam __instance)
        {
            if (!__instance.characterBody) return;
            if (!__instance.characterBody.isPlayerControlled) return;
            if (__instance.characterBody.baseNameToken != "FRIENDUNIT_BODY_NAME") return;
            __instance.characterBody.bodyFlags = CharacterBody.BodyFlags.SprintAnyDirection | CharacterBody.BodyFlags.ImmuneToExecutes | CharacterBody.BodyFlags.IgnoreFallDamage;
        }

        [HarmonyPrefix, HarmonyPatch(typeof(GroundSlam), nameof(GroundSlam.OnExit))]
        public static void SlamPatch2(GroundSlam __instance)
        {
            if (!__instance.characterBody) return;
            if (!__instance.characterBody.isPlayerControlled) return;
            if (__instance.characterBody.baseNameToken != "FRIENDUNIT_BODY_NAME") return;
            __instance.characterBody.bodyFlags = CharacterBody.BodyFlags.SprintAnyDirection | CharacterBody.BodyFlags.ImmuneToExecutes;
        }
        [HarmonyPrefix, HarmonyPatch(typeof(FireSonicBoom), nameof(FireSonicBoom.OnEnter))]
        public static bool FsbPatch1(FireSonicBoom __instance)
        {
            FireSonicBoom s = __instance;
            if (!__instance.characterBody) return true;
            if (!__instance.characterBody.isPlayerControlled) return true;
            if (__instance.characterBody.baseNameToken != "FRIENDUNIT_BODY_NAME") return true;
            s.duration = s.baseDuration / s.attackSpeedStat;
            s.PlayAnimation("Gesture, Additive", FireSonicBoom.FireSonicBoomStateHash);
            Util.PlaySound(s.sound, s.gameObject);
            Ray aimRay = s.GetAimRay();

            if (!string.IsNullOrEmpty(s.muzzle))
            {
                EffectManager.SimpleMuzzleFlash(s.fireEffectPrefab, s.gameObject, s.muzzle, false);
            }
            else
            {
                EffectManager.SpawnEffect(s.fireEffectPrefab, new EffectData
                {
                    origin = aimRay.origin,
                    rotation = Quaternion.LookRotation(-aimRay.direction)
                }, false);
            }
            aimRay.origin -= aimRay.direction * s.backupDistance;
            if (NetworkServer.active)
            {
                BullseyeSearch bullseyeSearch = new BullseyeSearch();
                bullseyeSearch.teamMaskFilter = TeamMask.all;
                bullseyeSearch.maxAngleFilter = s.fieldOfView * 0.5f;
                bullseyeSearch.maxDistanceFilter = s.maxDistance;
                bullseyeSearch.searchOrigin = aimRay.origin;
                bullseyeSearch.searchDirection = -aimRay.direction;
                bullseyeSearch.sortMode = BullseyeSearch.SortMode.Distance;
                bullseyeSearch.filterByLoS = false;
                bullseyeSearch.RefreshCandidates();
                bullseyeSearch.FilterOutGameObject(s.gameObject);
                IEnumerable<HurtBox> enumerable = Enumerable.Distinct<HurtBox>(Enumerable.Where<HurtBox>(bullseyeSearch.GetResults(), new Func<HurtBox, bool>(Util.IsValid)), default(HurtBox.EntityEqualityComparer));
                TeamIndex team = s.GetTeam();
                foreach (HurtBox hurtBox in enumerable)
                {
                    if (FriendlyFireManager.ShouldSplashHitProceed(hurtBox.healthComponent, team))
                    {
                        Vector3 vector = hurtBox.transform.position - aimRay.origin;
                        float magnitude = vector.magnitude;
                        float magnitude2 = new Vector2(vector.x, vector.z).magnitude;
                        Vector3 vector2 = vector / magnitude;
                        float num = 1f;
                        CharacterBody body = hurtBox.healthComponent.body;
                        if (body.characterMotor)
                        {
                            num = body.characterMotor.mass;
                        }
                        else if (hurtBox.healthComponent.GetComponent<Rigidbody>())
                        {
                            num = s.rigidbody.mass;
                        }
                        float num2 = FireSonicBoom.shoveSuitabilityCurve.Evaluate(num);
                        s.AddDebuff(body);
                        body.RecalculateStats();
                        float acceleration = body.acceleration;
                        Vector3 vector3 = vector2;
                        float num3 = Trajectory.CalculateInitialYSpeedForHeight(Mathf.Abs(s.idealDistanceToPlaceTargets - magnitude), -acceleration) * Mathf.Sign(s.idealDistanceToPlaceTargets - magnitude);
                        vector3 *= num3;
                        vector3.y = s.liftVelocity;
                        DamageInfo damageInfo = new DamageInfo
                        {
                            attacker = s.gameObject,
                            damage = s.CalculateDamage(),
                            position = hurtBox.transform.position,
                            procCoefficient = s.CalculateProcCoefficient(),
                            damageType = s.damageType
                        };
                        hurtBox.healthComponent.TakeDamageForce(vector3 * (num * num2), true, true);
                        hurtBox.healthComponent.TakeDamage(new DamageInfo
                        {
                            attacker = s.gameObject,
                            damage = s.CalculateDamage(),
                            position = hurtBox.transform.position,
                            procCoefficient = s.CalculateProcCoefficient(),
                            damageType = s.damageType,
                            inflictedHurtbox = hurtBox
                        });
                        GlobalEventManager.instance.OnHitEnemy(damageInfo, hurtBox.healthComponent.gameObject);
                    }
                }
            }
            if (s.isAuthority && s.characterBody && s.characterBody.characterMotor)
            {
                float height = s.airKnockbackDistance;// s.characterBody.characterMotor.isGrounded ? s.groundKnockbackDistance : s.airKnockbackDistance;
                float num4 = s.characterBody.characterMotor ? s.characterBody.characterMotor.mass : 1f;
                float acceleration2 = s.characterBody.acceleration;
                float num5 = Trajectory.CalculateInitialYSpeedForHeight(height, -acceleration2);
                s.characterBody.characterMotor.ApplyForce(-num5 * num4 * -aimRay.direction * 1.25f, false, false);
            }
            return false;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(SurvivorMannequinSlotController), "RebuildMannequinInstance")]
        public static void FixMannequin(SurvivorMannequinSlotController __instance)
        {
            if (__instance.currentSurvivorDef && def != null && __instance.currentSurvivorDef.displayNameToken == def.displayNameToken)
            {
                if (itemDisplayPrefab != null)
                {
                    Destroy(itemDisplayPrefab);
                }
                GameObject displaybod = Instantiate<GameObject>(def.bodyPrefab.transform.Find("ModelBase/mdlDefectiveUnit (1)").gameObject);
                displaybod.hideFlags = HideFlags.DontSave;
                Destroy(displaybod.GetComponent<TemporaryOverlay>());
                Destroy(displaybod.GetComponent<ChildLocator>());
                Destroy(displaybod.GetComponent<HurtBoxGroup>());
                Destroy(displaybod.GetComponent<AimAnimator>());
                Destroy(displaybod.GetComponent<HitBoxGroup>());
                Destroy(displaybod.GetComponent<ModelSkinController>());
                Destroy(displaybod.GetComponentInChildren<DynamicRoll>());
                displaybod.GetComponent<Animator>().applyRootMotion = false;
                displaybod.transform.localScale = Vector3.one * 0.9f;
                displaybod.transform.position = Vector3.zero;
                displaybod.transform.rotation = Quaternion.identity;
                displaybod.transform.parent = new GameObject("BuddyDisplay").transform;
                displaybod.transform.localPosition = new Vector3(0f, 2f, -1f);
                def.displayPrefab = displaybod.transform.parent.gameObject;
                itemDisplayPrefab = displaybod.transform.parent.gameObject;
                displaybod.transform.parent.parent = prefabHolder.transform;
            }
        }

    }
}
