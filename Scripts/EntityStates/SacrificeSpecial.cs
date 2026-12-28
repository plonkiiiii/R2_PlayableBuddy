using EntityStates;
using RoR2;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace PlayableBuddy.Scripts.EntityStates
{
    public class SacrificeSpecial : BaseSkillState
    {
        public float time = 10f;
        public float curtime = 0f;
        bool active;

        public override void OnEnter()
        {
            base.OnEnter();
            curtime = time;
            active = true;
            activatorSkillSlot.isCooldownBlocked = true;
        }

        public override void OnExit()
        {
            base.OnExit();
            active = false;
            activatorSkillSlot.isCooldownBlocked = false;
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            curtime -= Time.fixedDeltaTime;
            activatorSkillSlot.isCooldownBlocked = active;
            if (!active) return;
            skillLocator.DeductCooldownFromAllSkillsAuthority(Time.fixedDeltaTime*0.60f);
            skillLocator.special.rechargeStopwatch = 0f;
            if (curtime <= 0f)
            {
                DamageInfo damage = new();
                float amount = (healthComponent.fullHealth * 0.60f);
                float hp = healthComponent.health;
                damage.damage = (hp - amount) <= 1f ? (hp-1f) : amount;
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
                active = false;
                this.outer.SetNextStateToMain();
            }
        }
        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.PrioritySkill;
        }
    }
}
