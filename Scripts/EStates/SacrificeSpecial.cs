using EntityStates;
using EntityStates.DefectiveUnit;
using RoR2;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace PlayableBuddy.Scripts.EStates
{
    public class SacrificeSpecial : BaseSkillState
    {
        public float time = 6f;
        public float curtime = 0f;
        public float effecttime = 0f;
        bool active;

        public static float damageCoeff = 30f, blastForce = 10f, blastRadius = 15f, 
            procCoeff = 1f;

        public static float miniBlastDamage = 3f, miniBlastForce = 3f, miniBlastPC = 0.5f;

        public static float healthLoss = 0.4f;

        public static CharacterMotor.WalkSpeedPenaltyModifier modifier = new()
        {
            penalty = -0.5f
        };

        void DoChargeEffect()
        {
            if (effecttime > 0f) return;
            if (NetworkServer.active && characterBody)
            {
                BlastAttack blastAttack = new BlastAttack();
                blastAttack.attacker = characterBody.gameObject;
                blastAttack.baseDamage = characterBody.damage * SacrificeSpecial.miniBlastDamage;
                blastAttack.baseForce = SacrificeSpecial.miniBlastForce;
                blastAttack.bonusForce = Vector3.zero;
                blastAttack.attackerFiltering = AttackerFiltering.NeverHitSelf;
                blastAttack.crit = characterBody.RollCrit();
                blastAttack.damageColorIndex = DamageColorIndex.Item;
                blastAttack.damageType = DamageType.Generic;
                blastAttack.damageType.damageTypeExtended = DamageTypeExtended.Electrical;
                blastAttack.falloffModel = BlastAttack.FalloffModel.None;
                blastAttack.inflictor = base.gameObject;
                blastAttack.position = characterBody.corePosition;
                blastAttack.procChainMask = default(ProcChainMask);
                blastAttack.procCoefficient = SacrificeSpecial.miniBlastPC;
                blastAttack.radius = SacrificeSpecial.blastRadius;
                blastAttack.losType = BlastAttack.LoSType.NearestHit;
                blastAttack.teamIndex = characterBody.teamComponent.teamIndex;
                blastAttack.Fire();
            }
            if (Detonate.chargeEffectPrefab)
            {
                EffectData effectData = new EffectData();
                effectData.origin = base.GetModelTransform().transform.position + Vector3.down * characterMotor.capsuleCollider.height * 0.5f;
                effectData.rootObject = base.GetModelTransform().gameObject;
                effectData.scale = 0.5f;
                EffectManager.SpawnEffect(Detonate.chargeEffectPrefab, effectData, false);
            }
            Util.PlaySound("Play_defectiveUnit_jump", base.gameObject);
            effecttime = 1f;
        }



        void Explode()
        {
            if (NetworkServer.active && characterBody)
            {
                BlastAttack blastAttack = new BlastAttack();
                blastAttack.attacker = characterBody.gameObject;
                blastAttack.baseDamage = characterBody.damage * SacrificeSpecial.damageCoeff;
                blastAttack.baseForce = SacrificeSpecial.blastForce;
                blastAttack.bonusForce = Vector3.zero;
                blastAttack.attackerFiltering = AttackerFiltering.NeverHitSelf;
                blastAttack.crit = characterBody.RollCrit();
                blastAttack.damageColorIndex = DamageColorIndex.Item;
                blastAttack.damageType = DamageType.Generic | DamageType.Stun1s;
                blastAttack.damageType.damageTypeExtended = DamageTypeExtended.Electrical;
                blastAttack.falloffModel = BlastAttack.FalloffModel.None;
                blastAttack.inflictor = base.gameObject;
                blastAttack.position = characterBody.corePosition;
                blastAttack.procChainMask = default(ProcChainMask);
                blastAttack.procCoefficient = SacrificeSpecial.procCoeff;
                blastAttack.radius = SacrificeSpecial.blastRadius;
                blastAttack.losType = BlastAttack.LoSType.NearestHit;
                blastAttack.teamIndex = characterBody.teamComponent.teamIndex;
                blastAttack.Fire();
            }
            Util.PlaySound(EntityStates.VagrantNovaItem.DetonateState.explosionSound, base.gameObject);
        }

        public override void OnEnter()
        {
            base.OnEnter();
            curtime = time;
            active = true;
            activatorSkillSlot.isCooldownBlocked = true;
            DoChargeEffect();
            if (isAuthority)
            {
                healthComponent.AddBarrier(healthComponent.fullBarrier * 0.5f);
            }
            characterMotor.AddWalkSpeedPenalty(modifier);
            if (isAuthority)
            {
                skillLocator.primary.ResetStock();
                skillLocator.secondary.ResetStock();
                skillLocator.utility.ResetStock();
                skillLocator.special.rechargeStopwatch = 0f;
            }
        }

        public override void OnExit()
        {
            base.OnExit();
            active = false;
            activatorSkillSlot.isCooldownBlocked = false;
            characterMotor.RemoveWalkSpeedPenalty(modifier);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            curtime -= Time.fixedDeltaTime;
            effecttime -= Time.fixedDeltaTime;
            activatorSkillSlot.isCooldownBlocked = active;
            if (!active) return;
            DoChargeEffect();
            if (curtime <= 0f)
            {
                if (NetworkServer.active && characterBody)
                {
                    DamageInfo damage = new();
                    float amount = (healthComponent.fullHealth * SacrificeSpecial.healthLoss) + (healthComponent.fullShield * SacrificeSpecial.healthLoss);
                    float hp = healthComponent.health + healthComponent.shield;
                    damage.damage = (hp - amount) <= 1f ? (hp - 1f) : amount;
                    damage.damageType = new();
                    damage.damageType.damageTypeExtended |= DamageTypeExtended.BypassDamageCalculations;
                    damage.damageType |= DamageType.NonLethal;
                    damage.position = characterBody.corePosition - Vector3.down;
                    damage.force = Vector3.up * rigidbody.mass;
                    damage.damageColorIndex = DamageColorIndex.Default;
                    damage.crit = false;
                    damage.attacker = characterBody.gameObject;
                    damage.inflictor = characterBody.gameObject;
                    damage.procCoefficient = 0f;
                    damage.procChainMask = default(ProcChainMask);
                    healthComponent.TakeDamage(damage);
                }
                active = false;
                if (Detonate.detonateVFX)
                {
                    EffectData effectData = new EffectData();
                    effectData.origin = base.GetModelTransform().transform.position + Vector3.down * characterMotor.capsuleCollider.height * 0.5f;
                    effectData.rootObject = base.GetModelTransform().gameObject;
                    effectData.scale = 0.5f;
                    EffectManager.SpawnEffect(Detonate.detonateVFX, effectData, false);
                }
                if (DeathState.deathEffect)
                {
                    EffectData effectData = new EffectData();
                    effectData.origin = base.GetModelTransform().transform.position;
                    effectData.scale = DeathState.deathVFXScale;
                    EffectManager.SpawnEffect(DeathState.deathEffect, effectData, false);
                    Explode();
                }
                this.characterMotor.velocity = Vector3.up * 10;
                this.outer.SetNextStateToMain();
            }
        }
        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.PrioritySkill;
        }
    }
}
