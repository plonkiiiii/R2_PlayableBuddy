using EntityStates.FriendUnit;
using EntityStates;
using RoR2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.Networking;
using UnityEngine;

namespace PlayableBuddy.Scripts
{
    public class KineticAuraImpactV2 : BaseState
    {
        // Token: 0x06001979 RID: 6521 RVA: 0x000725E8 File Offset: 0x000707E8
        public override void OnEnter()
        {
            base.OnEnter();
            if (NetworkServer.active)
            {
                if (this.victimHealthComponent)
                {
                    DamageInfo damageInfo = new DamageInfo
                    {
                        attacker = base.gameObject,
                        damage = this.damageStat * KineticAura.knockbackDamageCoefficient * this.damageBoostFromSpeed,
                        crit = this.isCrit,
                        procCoefficient = 1f,
                        damageColorIndex = DamageColorIndex.Item,
                        damageType = new DamageTypeCombo(DamageType.Generic, DamageTypeExtended.Generic, DamageSource.Primary),
                        position = base.characterBody.corePosition,
                        inflictedHurtbox = this.victimHurtBox
                    };
                    this.victimHealthComponent.TakeDamage(damageInfo);
                    GlobalEventManager.instance.OnHitEnemy(damageInfo, this.victimHealthComponent.gameObject);
                    GlobalEventManager.instance.OnHitAll(damageInfo, this.victimHealthComponent.gameObject);
                }
                PhysForceInfo physForceInfo = default(PhysForceInfo);
                physForceInfo.force = -this.idealDirection * KineticAura.knockbackForce * this.damageBoostFromSpeed;
                physForceInfo.resetVelocity = true;
                physForceInfo.disableAirControlUntilCollision = true;
                physForceInfo.ignoreGroundStick = true;
                base.characterMotor.ApplyForceImpulse(physForceInfo);
            }
            if (base.isAuthority)
            {
                base.AddRecoil(-0.5f * KineticAura.recoilAmplitude * 3f, -0.5f * KineticAura.recoilAmplitude * 3f, -0.5f * KineticAura.recoilAmplitude * 8f, 0.5f * KineticAura.recoilAmplitude * 3f);
                EffectManager.SimpleImpactEffect(KineticAura.knockbackEffectPrefab, base.characterBody.corePosition, base.characterDirection.forward, true);
                this.outer.SetNextStateToMain();
            }
        }

        // Token: 0x0600197A RID: 6522 RVA: 0x0007279C File Offset: 0x0007099C
        public override void OnSerialize(NetworkWriter writer)
        {
            base.OnSerialize(writer);
            writer.Write(this.victimHealthComponent ? this.victimHealthComponent.gameObject : null);
            writer.Write(this.idealDirection);
            writer.Write(this.damageBoostFromSpeed);
            writer.Write(this.isCrit);
        }

        // Token: 0x0600197B RID: 6523 RVA: 0x000727F8 File Offset: 0x000709F8
        public override void OnDeserialize(NetworkReader reader)
        {
            base.OnDeserialize(reader);
            GameObject gameObject = reader.ReadGameObject();
            this.victimHealthComponent = (gameObject ? gameObject.GetComponent<HealthComponent>() : null);
            this.idealDirection = reader.ReadVector3();
            this.damageBoostFromSpeed = reader.ReadSingle();
            this.isCrit = reader.ReadBoolean();
        }

        // Token: 0x0600197C RID: 6524 RVA: 0x000150C6 File Offset: 0x000132C6
        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Frozen;
        }

        // Token: 0x04001F64 RID: 8036
        public HealthComponent victimHealthComponent;

        // Token: 0x04001F65 RID: 8037
        public Vector3 idealDirection;

        // Token: 0x04001F66 RID: 8038
        public float damageBoostFromSpeed;

        // Token: 0x04001F67 RID: 8039
        public bool isCrit;

        // Token: 0x04001F68 RID: 8040
        public HurtBox victimHurtBox;
    }
}
