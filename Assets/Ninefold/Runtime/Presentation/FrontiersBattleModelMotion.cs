using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ninefold.Presentation
{
    /// <summary>
    /// Visual-only animation bridge for approved combat prefabs. Combat Core is
    /// authoritative: animation events/root motion never apply damage, move a
    /// unit, finish a turn or award rewards.
    ///
    /// Optional Animator parameters:
    ///   bool Moving
    ///   trigger Attack, Hit, Heal, Defeat
    /// A prefab can implement any subset. Missing parameters are safe.
    /// </summary>
    internal sealed class FrontiersBattleModelMotion
    {
        private readonly Driver[] drivers;
        // The existing normalization node contains art only. Procedural
        // motion on this pivot is a fallback for prefabs without authored
        // Animator clips; the authoritative unit root never moves here.
        private readonly Transform visualPivot;
        private readonly Vector3 restPosition;
        private readonly Quaternion restRotation;
        private readonly float rhythmOffset;
        private static readonly int Moving=Animator.StringToHash("Moving");
        private static readonly int Attack = Animator.StringToHash("Attack");
        private static readonly int Hit = Animator.StringToHash("Hit");
        private static readonly int Heal = Animator.StringToHash("Heal");
        private static readonly int Defeat = Animator.StringToHash("Defeat");
        private static readonly int[] TransientTriggers = { Attack, Hit, Heal, Defeat };

        private sealed class Driver
        {
            internal Animator Animator;
            internal readonly HashSet<int> Bools = new HashSet<int>();
            internal readonly HashSet<int> Triggers = new HashSet<int>();
        }

        internal int ActiveAnimatorCount => drivers.Length;

        public FrontiersBattleModelMotion(GameObject modelRoot)
        {
            visualPivot=modelRoot==null?null:
                modelRoot.transform.Find("Tactical model normalization");
            restPosition=visualPivot==null?Vector3.zero:visualPivot.localPosition;
            restRotation=visualPivot==null?Quaternion.identity:visualPivot.localRotation;
            rhythmOffset=modelRoot==null?0f:(modelRoot.name.Length%7)*.51f;
            var found = new List<Driver>();
            if (modelRoot != null)
            {
                foreach (var animator in modelRoot.GetComponentsInChildren<Animator>(true))
                {
                    if (animator == null || animator.runtimeAnimatorController == null)
                        continue;
                    // Every approved model must remain at its Core-owned token
                    // position regardless of authoring settings on the rig.
                    animator.applyRootMotion = false;
                    var driver = new Driver { Animator = animator };
                    foreach (var parameter in animator.parameters)
                    {
                        if (parameter.type == AnimatorControllerParameterType.Bool)
                            driver.Bools.Add(parameter.nameHash);
                        else if (parameter.type == AnimatorControllerParameterType.Trigger)
                            driver.Triggers.Add(parameter.nameHash);
                    }
                    found.Add(driver);
                }
            }
            drivers = found.ToArray();
        }

        public void BeginMovement() => SetMoving(true);
        public void EndMovement() => SetMoving(false);
        public void AttackTarget() => FireExclusive(Attack);
        public void ReceiveHit() => FireExclusive(Hit);
        public void ReceiveHeal() => FireExclusive(Heal);
        public void Fall() => FireExclusive(Defeat);

        // Subtle silhouette response for ALL approved models, including those
        // that do not yet ship with a full Mecanim controller. These motions
        // never create new limbs or replace the approved source geometry.
        public void Tick(float unscaledTime)
        {
            if(visualPivot==null)return;
            float phase=unscaledTime*(1.07f+rhythmOffset*.06f)+rhythmOffset;
            float breath=Mathf.Sin(phase);
            visualPivot.localPosition=restPosition+Vector3.up*(.019f*breath);
            visualPivot.localRotation=restRotation*Quaternion.Euler(
                1.2f*Mathf.Sin(phase*.74f),
                1.4f*Mathf.Sin(phase*.46f),
                .75f*Mathf.Sin(phase*.64f));
        }

        public void PosePlayback(float movementTime,float strike,
            bool moving,bool acting,bool target,bool healing,bool defeated)
        {
            if(visualPivot==null)return;
            float step=moving?Mathf.Sin(movementTime*Mathf.PI*5f):0f;
            float windup=acting?Mathf.Sin(Mathf.Clamp01(movementTime)*Mathf.PI):0f;
            float recoil=target?Mathf.Sin(Mathf.Clamp01(strike)*Mathf.PI):0f;
            float defeat=defeated?Mathf.Clamp01(strike):0f;
            float lift=moving?Mathf.Abs(step)*.046f:0f;
            visualPivot.localPosition=restPosition+new Vector3(
                .025f*step-.065f*recoil,
                lift+.025f*windup+.045f*(healing?recoil:0f)-.06f*defeat,
                -.075f*windup+.043f*recoil);
            visualPivot.localRotation=restRotation*Quaternion.Euler(
                2.4f*step-8f*windup+10f*recoil+16f*defeat,
                1.7f*step,
                1.9f*step+(healing?-4f:6f)*recoil);
        }

        /// <summary>
        /// A canceled/replaced battle must not carry a pending hit/defeat into
        /// the next preview. No Animator controller rebind is necessary.
        /// </summary>
        public void ResetPresentation()
        {
            if(visualPivot!=null)
            {
                visualPivot.localPosition=restPosition;
                visualPivot.localRotation=restRotation;
            }
            SetMoving(false);
            foreach (var driver in drivers)
            {
                if (!Usable(driver)) continue;
                foreach (var trigger in TransientTriggers)
                    if (driver.Triggers.Contains(trigger))
                        driver.Animator.ResetTrigger(trigger);
            }
        }

        private static bool Usable(Driver driver)
        {
            return driver.Animator != null && driver.Animator.isActiveAndEnabled;
        }

        private void SetMoving(bool value)
        {
            foreach (var driver in drivers)
                if (Usable(driver) && driver.Bools.Contains(Moving))
                    driver.Animator.SetBool(Moving, value);
        }

        private void FireExclusive(int parameter)
        {
            foreach (var driver in drivers)
            {
                if (!Usable(driver)) continue;
                // When several animations occur during one short tactical
                // action, the latest Core-reported cue wins instead of leaving
                // competing triggers queued for later frames.
                foreach (var trigger in TransientTriggers)
                    if (driver.Triggers.Contains(trigger))
                        driver.Animator.ResetTrigger(trigger);
                if (driver.Triggers.Contains(parameter))
                    driver.Animator.SetTrigger(parameter);
            }
        }
    }
}
