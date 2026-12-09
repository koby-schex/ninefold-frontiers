# PR240 — Data-directed reconstruction of four existing Ashbound signature tools

## Starting evidence
The exact assembled roster audit in merged PR239 found unusually similar equipment hulls at fixed front-camera scale:
- Castigator and Witness: 0.97242 overlap
- Forager and Seer: 0.967235 overlap

These are convex 2D equipment measures, not final art scores. This branch targets those four original named pieces instead of applying one generic treatment to the entire roster.

## Actual shared-model changes
- Castigator right forearm cage: its intermediate wearable rings shift laterally and forward, with a broader center section; original end caps and joint are unchanged.
- Witness right camp registry satchel: its middle ring shifts the opposite lateral/depth direction and is narrower.
- Forager hooked route reader: the existing reader shaft gets a modest directional offset.
- Seer offset Wake capture cassette: the existing cassette midsection shifts away from the reader and narrows.

All changes are in the existing AshboundWearablePlan.Geometry closed loft. Four signature profiles are bounded to an 8.5-centimeter normalized-source centerline offset and 10% central radial width change, tapered to zero at the old caps. No extra objects, equipment pieces, biological appendages, names, mesh files, rig joints or gameplay changes. Geometry feeds both live Unity battle construction and the exact C# exported rest models. All other equipment, living sensory mantle and bodies remain unchanged.

## Testing and art acceptance
1. Windows/Ubuntu Core tests sample the new signature profiles and check bounded/finite output, unchanged original endpoints, distinct signatures, original topology and protected living tissue.
2. Full First Encounter Model Review exports all six actual assembled character meshes and produces silhouette-audit239.json. Compare targeted equipment-overlap values to the baseline before claiming improvements.
3. Review model sheets front, side and at portrait battle-camera scale, looking for clipping and recognizable differentiation. Convex hull scores alone cannot establish artistic quality.
4. Native Unity 6.3 compilation, physical iPhone 14 framing, animation clearance and frame-time remain separate QA.
5. PR stays draft until all required GitHub checks on its final commit pass.

This is targeted piece-level model reconstruction, not a complete character remodel.
