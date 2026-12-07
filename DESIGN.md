# M0 Visual Direction

This is a temporary geometry prototype, not the final art direction.

## Game world
- Miniature city provides scale; first-person silver/red block hands, segmented carmine kaiju.
- Pale concrete and slate streets keep the enemy readable.
- Amber denotes incoming threats; cyan denotes hero energy/guard. Text and shape cues accompany color.
- Static sun, restrained fog, no cinematic postprocessing or external artwork.

## Interface mode: Operate
- HUD exists to teach controls and expose combat state, not decorate the view.
- Top: health/target resources; bottom: controls/time scale/current feedback.
- Ready, pause, win and defeat share a direct action to begin/resume/retry.
- Desktop debug fast-forward is explicitly labelled; diagnostic overlay optional.
- English in-game labels avoid bundling unlicensed system fonts; Chinese instructions live in README.
- XR currently gets temporary TextMesh readout, not a finished comfort-validated spatial interface.

## Verification boundary
Actual Unity standalone captures are available in deliverables/validation/player (1440x900). City, hands, guard and ready/defeat/victory states were rendered; gameplay and victory captures were inspected. Default desktop look is tilted down 10 degrees and idle hands are raised for visibility. The render smoke uses injected poses, not physical input. Hidden windows skipped rendering on this machine; final captures came from a visible player. VR spatial UI comfort and hardware performance remain unverified.
