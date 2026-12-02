# Wild Minds — tranche 01

Status: experimental design and controller/simulated-selection browser prototype. No real EEG support or neural-performance claim in this tranche.

## Product
A 2D animal embodiment platformer. Hands own precision; a bounded neural interaction selects a strategic capability before an action. Species differ by ecology rather than cosmetic reskins.

First slice: Canopy Crossing. A flying squirrel climbs/jumps between branches, selects a landing route, and glides across gaps. Reach the canopy nest. No mandatory flicker or headset. Prototype has three simulated choices: left route, right route, lift. Left/right are navigation commitments; lift extends airtime. The production neural pilot starts with exactly two classes (route selection), retaining lift as manual until independent evidence justifies expansion.

## Scope and reuse
Keep First Guardian unchanged. The browser prototype is isolated in wild_minds/ and deliberately not wired to EEG.
Production Unity slice should reuse the existing Python acquisition, FBCCA, participant frequency calibration, NeuralEvent v2, GameMarker v1, evidence-window provenance and gaze-confound qualification. Do not extend Sight/Guard enum semantics silently: a species-specific mapping translates authorized class IDs to currently valid verbs. Raw EEG remains outside Unity. Session identity, epoch, source, quality, evidence freshness and expiration must be checked before activation. Explicit arming, bounded decision windows and abstention are required. Manual fallback is always available; distinguish fallback and simulated events in telemetry.

## Species roadmap
- Squirrel: route selection at rest, precision manual gliding.
- Newt: bounded recovery feedback; no inference that EEG measures regeneration.
- Mole rat: colony task selection; cooperative fusion only after individual qualification.
- Bat: choose sonar mode before flight; audio/spatial accessibility controls.
- Octopus: select task for semi-autonomous arm; camouflage via discrete modes.
- Cuttlefish: choose cover/decoy; distinct from octopus via stealth, not additional decoder complexity.

## Personalized mapping experiment
Hypothesis: participant-specific mapping improves held-out task success or reduces false selections compared with a common baseline. Scalp EEG geometry is not a measured whole-brain manifold. Start with FBCCA and display-compatible two-target candidate pairs; fit thresholds/spatial channel selection on calibration data only. Compare fixed common baseline, personalized pair, and (later) regularized covariance/tangent-space model. Candidate choice must include idle and artifact trials, not just attended target accuracy. Freeze mapping before held-out session. Group splits by session/participant; never randomly split overlapping windows. For transfer evaluate leave-one-participant-out, then evaluate a disjoint session after limited adaptation. Zero-shot and few-shot results are reported separately. Do not select the best model on final test data.

## Continuous control experiment
Treat c-VEP as separate stimulus/decoder research, not a drop-in SSVEP confidence meter. Verify physical presentation timing, code sequence alignment, display/photodiode and dropped frames. First compare discrete selection against graded control in a stationary lab task. Graded score is not a calibrated probability or mental effort measure. Use bounded output, slew limits, abstention and neutral reset on stale evidence. No flight-critical actuation. No flicker in the prototype; any future stimulation requires explicit consent, accessibility alternative and safety review.

## Evaluation
Counterbalanced within-participant conditions: controller, real EEG, yoked/replay feedback (consented and debriefed), with a matched visual/gaze control where feasible. Match game timing, available actions and task difficulty. Log source, participant pseudonym, session, trial, mapping version, stimulus epoch, onset and timing quality, intended cued target (only in cued trials), emitted and rejected decisions, action authorization, route, outcome, latency and disconnects. Store no raw EEG without separate consent; never label naturalistic inferred intention as ground truth. Predefine exclusion and analysis plan; report all conditions including abstentions and failures.

Initial engineering goals (not empirical results): calibration <=5 minutes; >=80% balanced accuracy on held-out cued trials counting abstention as failure; <=0.2 false activations/minute during armed idle; median accepted latency <=2.5 s with coverage reported; no unauthorized action during disarmed, stale, disconnect or invalid-context tests. Estimate participant-level uncertainty; 10-person feasibility pilot does not establish general efficacy. Track route completion, retries, perceived agency, comfort and desire to replay. Set thresholds before prospective pilot and adjust only in a new version.

## Release gates
1. Browser prototype fun and readable without EEG, with clear simulation label.
2. Unity movement/camera playtested, exact asset licensing and provenance documented.
3. Native decoder adapter and tests for malformed/stale/replayed events; verify physical stimulus delivery.
4. Offline held-out benchmark and hardware loopback qualification.
5. Consented human pilot and sham/controller comparison. No claims of reading minds or animal neural states.
