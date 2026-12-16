PR241 - Ashbound signature silhouette differences

Actual 3D model changes:
- Parted Striker: original blunt-contact ridge gets an outward/rearward midsection contour, plus 8.5% middle-width relief.
- Anchor Wrecker: existing anchor contact-pad gets a contrasting outward/forward middle contour with 11% width relief.
- Original end caps, existing piece names, wearer rig joints, paired Avarin biology, unit counts, and all combat behavior remain untouched. The exact same source mesh generator feeds Unity and authoritative review OBJ exports.

Improved measurable evidence:
The PR239 audit uses the convex front silhouette of all equipment, which can hide individual piece-level changes. PR241 adds isolated signature-piece vertex count, front/side silhouette coverage, source bounds and nearest signature-piece overlap to the existing JSON, without removing any fields.

Acceptance:
- Both Windows and Ubuntu Core checks: intact source caps, finite bounded profiles, closed mesh topology, unchanged joint bindings.
- Full Repository checks, historic geometry validators and new PR241 integration contract pass on the final commit.
- First Encounter review exports all six actual assembled models and uploads updated signature comparison metrics alongside model sheets.
- Native Unity 6.3 visual review and real iPhone 14 mobile frame pacing, animation clearance and professional art review remain unverified by CI.

These are targeted geometry refinements to two original existing tools, not complete character model replacements.
