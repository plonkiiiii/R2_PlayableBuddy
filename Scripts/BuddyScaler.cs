using RoR2;
using UnityEngine;

namespace PlayableBuddy.Scripts
{
    public class BuddyScaler : MonoBehaviour
    {
        public CharacterBody body;

        public void Start()
        {
            foreach (EntityStateMachine mach in this.body.GetComponents<EntityStateMachine>())
            {
                if (mach.customName == "Body")
                {
                    GetComponent<SkillLocator>().utility.stateMachine = smach;
                }
            }
            GetComponent<SpecialObjectAttributes>().behavioursToDisable.Clear();
        }

        public void FixedUpdate()
        {
            if (body.transform.localScale != Vector3.one * 0.5f) 
                body.transform.localScale = Vector3.one * 0.5f;
        }
    }
}
