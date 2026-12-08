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
        private readonly float gaitWeight;
        private readonly float breathingWeight;
        private readonly float stanceSide;
        private readonly float responseWeight;
        private readonly bool hasAuthoredController;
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
            // A stable per-unit phase avoids identical breathing on five
            // silhouettes of similar dimensions. Never use randomized state,
            // allocation or Unity instance IDs in the battle render loop.
            uint fingerprint=2166136261u;
            string identity=modelRoot==null?string.Empty:modelRoot.name;
            unchecked
            {
                foreach(char ch in identity) fingerprint=(fingerprint^ch)*16777619u;
            }
            rhythmOffset=(fingerprint%997u)*.006f;
            gaitWeight=.83f+.23f*((fingerprint>>9)%101u)/100f;
            breathingWeight=.72f+.30f*((fingerprint>>17)%97u)/96f;
            // Stable, subtle asymmetry prevents identical silhouette acting
            // without rotating the Core-owned unit or inventing new anatomy.
            stanceSide=((fingerprint>>5)&1u)==0u?-1f:1f;
            responseWeight=.83f+.17f*((fingerprint>>13)%89u)/88f;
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
            hasAuthoredController=drivers.Length>0;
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
            float phase=unscaledTime*(.97f+gaitWeight*.17f)+rhythmOffset;
            float breath=Mathf.Sin(phase);
            // Extra procedural fallback motion is reduced for finished
            // source-authored rigs; double-driving skeletal animation would
            // otherwise make their silhouette appear rubbery.
            float weight=hasAuthoredController ? .42f : 1f;
            float settle=.64f*Mathf.Sin(phase*.31f+rhythmOffset*.4f);
            visualPivot.localPosition=restPosition+
                Vector3.up*(.022f*breath*breathingWeight*weight);
            visualPivot.localRotation=restRotation*Quaternion.Euler(
                (1.7f*Mathf.Sin(phase*.73f)+.6f*settle)*weight,
                1.5f*Mathf.Sin(phase*.44f+rhythmOffset)*weight,
                (1.15f*Mathf.Sin(phase*.68f)+.4f*settle)*weight);
        }

        public void PosePlayback(float movementTime,float strike,
            bool moving,bool acting,bool target,bool healing,bool defeated)
        {
            if(visualPivot==null)return;
            float travel=Mathf.Clamp01(movementTime);
            float acceleration=travel*travel*(3f-2f*travel);
            float stride=moving?Mathf.Sin(acceleration*Mathf.PI*6f)*gaitWeight:0f;
            float footfall=moving?Mathf.Pow(Mathf.Abs(Mathf.Sin(
                acceleration*Mathf.PI*6f)),1.7f):0f;
            // A staged anticipation and follow-through remains evident at
            // tactical camera scale but cannot change any target or hit frame.
            float brace=acting?Mathf.Sin(Mathf.Clamp01(travel/.55f)*Mathf.PI):0f;
            float release=acting?Mathf.Sin(Mathf.Clamp01((travel-.55f)/.45f)*Mathf.PI):0f;
            float recoil=target?Mathf.Sin(Mathf.Clamp01(strike)*Mathf.PI):0f;
            float defeat=defeated?Mathf.Clamp01(strike):0f;
            float relief=healing?recoil:0f;
            // Interleaved brace/return and hit recoil make the fallback art
            // read as weighted movement instead of a synchronized rubber
            // wobble. Both envelopes are exactly zero at playback endpoints.
            float guard=acting?Mathf.Pow(Mathf.Sin(
                Mathf.Clamp01(travel)*Mathf.PI),2f):0f;
            float settle=target&&!healing?Mathf.Sin(
                Mathf.Clamp01(strike)*Mathf.PI)*responseWeight:0f;
            float counter=stanceSide*(.45f*guard+.60f*settle);
            float weight=hasAuthoredController ? .56f : 1f;
            visualPivot.localPosition=restPosition+weight*new Vector3(
                .036f*stride-.060f*recoil+counter*.026f,
                footfall*.052f-.022f*brace+.026f*release+.038f*relief-.065f*defeat,
                -.068f*brace+.094f*release+.035f*recoil-.018f*guard);
            visualPivot.localRotation=restRotation*Quaternion.Euler(
                weight*(3.1f*stride-10f*brace+6f*release+11f*recoil+18f*defeat),
                weight*(2.0f*stride+1.4f*release+counter*3.0f),
                weight*(2.6f*stride+6f*recoil-4f*relief+counter*2.4f));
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
