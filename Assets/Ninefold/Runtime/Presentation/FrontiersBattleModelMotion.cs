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
        private static readonly int Moving = Animator.StringToHash("Moving");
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

        /// <summary>
        /// A canceled/replaced battle must not carry a pending hit/defeat into
        /// the next preview. No Animator controller rebind is necessary.
        /// </summary>
        public void ResetPresentation()
        {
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
