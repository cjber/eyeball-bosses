using EyeballBosses.Common;

var failures = 0;

void Check(string name, bool actual)
{
    if (actual) { Console.WriteLine($"ok   {name}"); return; }
    Console.WriteLine($"FAIL {name}");
    failures++;
}

bool Near(float actual, float expected, float tolerance = 0.001f) => MathF.Abs(actual - expected) <= tolerance;

void CheckFloat(string name, float actual, float expected, float tolerance = 0.001f)
{
    if (Near(actual, expected, tolerance)) { Console.WriteLine($"ok   {name}"); return; }
    Console.WriteLine($"FAIL {name}: expected {expected}, got {actual}");
    failures++;
}

// BossCombat: enrage and timings
Check("enrage at exactly 55 percent", BossCombat.IsEnraged(1210, 2200));
Check("not enraged one hp above threshold", !BossCombat.IsEnraged(1211, 2200));
Check("zero hp is enraged", BossCombat.IsEnraged(0, 2200));
Check("negative hp clamps to enraged", BossCombat.IsEnraged(-50, 2200));
Check("zero max hp never enrages", !BossCombat.IsEnraged(0, 0));
Check("custom enrage threshold", BossCombat.IsEnraged(300, 1000, 30) && !BossCombat.IsEnraged(301, 1000, 30));
Check("no overflow on huge life pools", !BossCombat.IsEnraged(int.MaxValue, int.MaxValue));
Check("enraged hover is shorter", BossCombat.HoverDuration(true) < BossCombat.HoverDuration(false));
Check("enraged shot interval is faster", BossCombat.ShotInterval(true) < BossCombat.ShotInterval(false));
CheckFloat("normal shot interval", BossCombat.ShotInterval(false), 80);
CheckFloat("enraged shot interval", BossCombat.ShotInterval(true), 52);

// BossCombat: state machine
Check("hover stays hover before its duration", BossCombat.NextState(BossCombat.HoverState, BossCombat.HoverTicks - 1, false) == BossCombat.HoverState);
Check("hover moves to windup at its duration", BossCombat.NextState(BossCombat.HoverState, BossCombat.HoverTicks, false) == BossCombat.WindupState);
Check("enraged hover moves to windup sooner", BossCombat.NextState(BossCombat.HoverState, BossCombat.EnragedHoverTicks, true) == BossCombat.WindupState);
Check("windup stays windup before its duration", BossCombat.NextState(BossCombat.WindupState, BossCombat.WindupTicks - 1, false) == BossCombat.WindupState);
Check("windup moves to charge", BossCombat.NextState(BossCombat.WindupState, BossCombat.WindupTicks, false) == BossCombat.ChargeState);
Check("charge moves to recover", BossCombat.NextState(BossCombat.ChargeState, BossCombat.ChargeTicks, false) == BossCombat.RecoverState);
Check("recover returns to hover", BossCombat.NextState(BossCombat.RecoverState, BossCombat.RecoverTicks, false) == BossCombat.HoverState);
Check("unknown state returns to hover", BossCombat.NextState(99, 1000, false) == BossCombat.HoverState);
Check("minions spawn once at the phase change", BossCombat.ShouldSpawnMinions(true, false));
Check("minions do not respawn", !BossCombat.ShouldSpawnMinions(true, true));
Check("minions do not spawn before enrage", !BossCombat.ShouldSpawnMinions(false, false));

// BossCombat: aiming and rings
var aim = BossCombat.Aim(30f, 40f, 10f);
CheckFloat("aim scales x", aim.X, 6f);
CheckFloat("aim scales y", aim.Y, 8f);
var zeroAim = BossCombat.Aim(0f, 0f, 7f);
Check("zero-length aim points up", Near(zeroAim.X, 0f) && Near(zeroAim.Y, -7f));

var quarter = BossCombat.Rotate(1f, 0f, MathF.PI / 2f);
CheckFloat("rotate 90 degrees x", quarter.X, 0f);
CheckFloat("rotate 90 degrees y", quarter.Y, 1f);
var spread = BossCombat.Spread(0f, 8f, MathF.PI / 2f);
CheckFloat("spread rotates x", spread.X, -8f);
CheckFloat("spread rotates y", spread.Y, 0f);

var turned = BossCombat.TurnToward(10f, 0f, 0f, 10f, 0.5f);
CheckFloat("turn keeps speed", MathF.Sqrt(turned.X * turned.X + turned.Y * turned.Y), 10f);
CheckFloat("turn steps toward target", MathF.Atan2(turned.Y, turned.X), 0.5f);
var fullTurn = BossCombat.TurnToward(10f, 0f, 0f, 10f, 10f);
Check("full turn reaches target", Near(MathF.Atan2(fullTurn.Y, fullTurn.X), MathF.PI / 2f));
var wrapped = BossCombat.TurnToward(-1f, 0.01f, -1f, -0.01f, 0.05f);
Check("turn crosses the pi boundary without flipping", wrapped.X < 0f && wrapped.Y < 0.01f);
var still = BossCombat.TurnToward(0f, 0f, 1f, 1f, 0.5f);
Check("turn leaves zero velocity alone", still.X == 0f && still.Y == 0f);
var noTurn = BossCombat.TurnToward(3f, 4f, 0f, 1f, 0f);
Check("zero max turn leaves velocity alone", noTurn.X == 3f && noTurn.Y == 4f);

Check("ring count clamps negatives", BossCombat.RingCount(-3) == 0);
Check("ring count pads zero", BossCombat.RingCount(8) == 8);
CheckFloat("first ring projectile at start angle", BossCombat.RingAngle(0, 8, 1.25f), 1.25f);
var ringStep = BossCombat.RingAngle(1, 8) - BossCombat.RingAngle(0, 8);
CheckFloat("ring is evenly spaced", ringStep, MathF.PI / 4f);
Check("empty ring stays at start angle", BossCombat.RingAngle(0, 0, 2f) == 2f);

// PetMath
Check("negative tick is not blinking", !PetMath.IsBlinking(-1));
Check("blink starts at tick zero", PetMath.IsBlinking(0));
Check("blink lasts through its final tick", PetMath.IsBlinking(PetMath.BlinkDurationTicks - 1));
Check("blink ends after its duration", !PetMath.IsBlinking(PetMath.BlinkDurationTicks));
Check("pet blinks again next period", PetMath.IsBlinking(PetMath.BlinkPeriodTicks));
Check("pet is awake between blinks", !PetMath.IsBlinking(PetMath.BlinkPeriodTicks - 1));

CheckFloat("bob starts centered", PetMath.BobOffset(0), 0f);
Check("bob stays within amplitude", MathF.Abs(PetMath.BobOffset(17)) <= 5f && MathF.Abs(PetMath.BobOffset(17, 9f)) <= 9f);
Check("bob rises then falls", PetMath.BobOffset(10) > 0f && PetMath.BobOffset(70) < 0f);

var centered = PetMath.PupilOffset(0f, 0f);
Check("pupil is centered with no target", centered.X == 0f && centered.Y == 0f);
var farPupil = PetMath.PupilOffset(1000f, 0f);
CheckFloat("far pupil reaches max offset", farPupil.X, PetMath.MaxPupilOffset);
CheckFloat("far pupil stays centered vertically", farPupil.Y, 0f);
var nearPupil = PetMath.PupilOffset(PetMath.MaxPupilRange / 2f, 0f);
CheckFloat("near pupil scales with distance", nearPupil.X, PetMath.MaxPupilOffset / 2f);
var diagonal = PetMath.PupilOffset(300f, 400f);
CheckFloat("diagonal pupil keeps radius", MathF.Sqrt(diagonal.X * diagonal.X + diagonal.Y * diagonal.Y), PetMath.MaxPupilOffset * (500f / PetMath.MaxPupilRange));
CheckFloat("diagonal pupil scales x", diagonal.X, PetMath.MaxPupilOffset * (500f / PetMath.MaxPupilRange) * 0.6f);
CheckFloat("diagonal pupil scales y", diagonal.Y, PetMath.MaxPupilOffset * (500f / PetMath.MaxPupilRange) * 0.8f);
var custom = PetMath.PupilOffset(0f, 10000f, 6f);
CheckFloat("custom max pupil offset", custom.Y, 6f);
var degenerate = PetMath.PupilOffset(10f, 0f, 4f, 0f);
Check("zero range centers the pupil", degenerate.X == 0f && degenerate.Y == 0f);

CheckFloat("follow behind facing right", PetMath.FollowOffsetX(1), -44f);
CheckFloat("follow behind facing left", PetMath.FollowOffsetX(-1), 44f);
CheckFloat("zero facing falls back to left", PetMath.FollowOffsetX(0), -44f);
CheckFloat("custom follow distance", PetMath.FollowOffsetX(-1, 60f), 60f);

// LootRules
Check("goat skull id is replaced", LootRules.IsGoatMountRule(LootRules.GoatSkullItemId));
Check("goat skull id matches vanilla 4795", LootRules.GoatSkullItemId == 4795);
Check("other drops are untouched", !LootRules.IsGoatMountRule(4798));
Check("zero is untouched", !LootRules.IsGoatMountRule(0));
Check("vanilla pet drop denominator is 4", LootRules.MasterPetDropDenominator == 4);
Check("pet drop chance is 25 percent", LootRules.MasterPetDropChancePercent() == 25);

Console.WriteLine(failures == 0 ? "all tests passed" : $"{failures} test(s) failed");
return failures == 0 ? 0 : 1;
