using KinematicCharacterController;
using R2API.Utils;
using RoR2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static PlayableBuddy.MainCode;

namespace PlayableBuddy.Scripts
{
    public class BuddyPatcher : MonoBehaviour
    {
        public static List<BuddyPatcher> buddys = new List<BuddyPatcher>();
        CharacterBody body;

        public void OnEnable() { if (buddys.Contains(this)) buddys.Add(this); }
        public void OnDisable() { if (buddys.Contains(this)) buddys.Remove(this); }
        public void OnDestroy() { if (buddys.Contains(this)) buddys.Remove(this); }

        List<Collider> cols = new List<Collider>();

        public void Start()
        {
            if (TryGetComponent<CharacterBody>(out CharacterBody cb))
            {
                body = cb;
                if (!cb.isPlayerControlled)
                {
                    body.GetComponent<SkillLocator>().secondary._skillFamily = defaultFamilies[0];
                    body.GetComponent<SkillLocator>().secondary.AssignSkill(body.GetComponent<SkillLocator>().secondary._skillFamily.variants[0].skillDef);
                    body.GetComponent<SkillLocator>().utility._skillFamily = defaultFamilies[1];
                    body.GetComponent<SkillLocator>().utility.AssignSkill(body.GetComponent<SkillLocator>().utility._skillFamily.variants[0].skillDef);
                    body.GetComponent<SkillLocator>().ResetSkills();
                    Destroy(this); return;
                }
            }
            else
            {
                Destroy(this); return;
            }
            //cols = body.GetComponentsInChildren<Collider>().ToList();
            cols = body.modelLocator.modelTransform.GetComponentsInChildren<Collider>().ToList();
            GetComponent<KinematicCharacterMotor>().playerCharacter = true;
            Destroy(GetComponent<GenericInteraction>());
            Destroy(GetComponent<Highlight>());
            Destroy(body.GetComponent<FriendUnitController>());
            transform.localScale = Vector3.one * 0.5f;
            ModelLocator locator = GetComponent<ModelLocator>();
            locator.modelTransform.localScale = Vector3.one;
            locator.modelTransform.Find("root/base/VFX/Damage Field").localScale = Vector3.one * 0.5f;
            locator.modelTransform.Find("root/base/VFX/Zappies").localScale = Vector3.one * 0.5f;
            locator.modelTransform.Find("root/base/VFX/Particles").localScale = Vector3.one * 0.5f;
            locator.modelTransform.Find("root/base/VFX/Trail").localScale = Vector3.one * 0.5f;
            locator.modelTransform.Find("root/base/VFX/Aura").localScale = Vector3.one * 0.5f;
            locator.modelTransform.GetComponent<HitBoxGroup>().hitBoxes[0].transform.localScale *= 3;
            locator.modelTransform.GetComponent<HitBoxGroup>().hitBoxes[0].transform.localPosition = Vector3.down;
            body.baseMoveSpeed = 8;
            body.baseMaxHealth = 150;
            body.levelMaxHealth = 40;
            body.baseAcceleration = 24;
            body.baseJumpPower = 20;
            body.baseRegen = 2.5f;
            body.levelRegen = 0.5f;
            body.baseDamage = 10;
            body.levelDamage = 2f;
            body.bodyFlags = CharacterBody.BodyFlags.SprintAnyDirection | CharacterBody.BodyFlags.ImmuneToExecutes;
            if (body.hasAuthority)
                locator.modelTransform.Find("root/base/InteractableCollider").gameObject.SetActive(false);

            GetComponent<CharacterMotor>().airControl = 0.25f;
            GetComponent<CharacterMotor>().disableAirControlUntilCollision = false;

            EntityStateMachine smach = null;
            foreach (EntityStateMachine mach in body.GetComponents<EntityStateMachine>())
            {
                if (mach.customName == "Body")
                {
                    smach = mach;
                }
            }
            GetComponent<SkillLocator>().utility.stateMachine = smach;

            GetComponent<SpecialObjectAttributes>().behavioursToDisable.Clear();
        }
    }
}
