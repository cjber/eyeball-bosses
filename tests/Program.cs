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

// BossCombat: blink and targeting
Check("blink duration is fixed", BossCombat.StateDuration(BossCombat.BlinkState, true) == BossCombat.BlinkTicks);
Check("blink stays blink before its duration", BossCombat.NextState(BossCombat.BlinkState, BossCombat.BlinkTicks - 1, true) == BossCombat.BlinkState);
Check("blink moves back to windup", BossCombat.NextState(BossCombat.BlinkState, BossCombat.BlinkTicks, true) == BossCombat.WindupState);
Check("blink needs enrage, an unused blink and blink ability", BossCombat.ShouldBlink(true, false, true));
Check("blink does not repeat", !BossCombat.ShouldBlink(true, true, true));
Check("blink waits for enrage", !BossCombat.ShouldBlink(false, false, true));
Check("bosses without blink never blink", !BossCombat.ShouldBlink(true, false, false));
var rightBlink = BossCombat.BlinkPoint(100f, 200f, 1);
CheckFloat("blink lands in front of a right-facing player", rightBlink.X, 340f);
CheckFloat("blink lands at hover height", rightBlink.Y, 70f);
var leftBlink = BossCombat.BlinkPoint(100f, 200f, -1);
CheckFloat("blink lands in front of a left-facing player", leftBlink.X, -140f);
CheckFloat("zero facing defaults to right", BossCombat.BlinkPoint(100f, 200f, 0).X, 340f);
CheckFloat("custom blink distance", BossCombat.BlinkPoint(0f, 0f, 1, 100f, 50f).Y, -50f);

Check("living player in range is a valid target", BossCombat.IsTargetValid(true, false, 120f, 4500f));
Check("valid target accepts the distance boundary", BossCombat.IsTargetValid(true, false, 4500f, 4500f));
Check("dead player is not a target", !BossCombat.IsTargetValid(true, true, 120f, 4500f));
Check("inactive player is not a target", !BossCombat.IsTargetValid(false, false, 120f, 4500f));
Check("distant player is not a target", !BossCombat.IsTargetValid(true, false, 4501f, 4500f));
Check("minion stays with a live boss and target", !BossCombat.MinionShouldDespawn(true, true));
Check("minion leaves without a boss", BossCombat.MinionShouldDespawn(false, true));
Check("minion leaves without a target", BossCombat.MinionShouldDespawn(true, false));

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
var nearPupil = PetMath.PupilOffset(PetMath.FullGazeDistance / 2f, 0f);
CheckFloat("near pupil scales with distance", nearPupil.X, PetMath.MaxPupilOffset / 2f);
var diagonal = PetMath.PupilOffset(30f, 40f);
CheckFloat("diagonal pupil keeps radius", MathF.Sqrt(diagonal.X * diagonal.X + diagonal.Y * diagonal.Y), PetMath.MaxPupilOffset * (50f / PetMath.FullGazeDistance));
CheckFloat("diagonal pupil scales x", diagonal.X, PetMath.MaxPupilOffset * (50f / PetMath.FullGazeDistance) * 0.6f);
CheckFloat("diagonal pupil scales y", diagonal.Y, PetMath.MaxPupilOffset * (50f / PetMath.FullGazeDistance) * 0.8f);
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
Check("trophies drop at 1 in 10", LootRules.TrophyDropDenominator == 10);
Check("masks drop at 1 in 7", LootRules.MaskDropDenominator == 7);

// ExpertRules
Check("blink charm lasts one second", ExpertRules.BlinkCharmImmuneTicks / ExpertRules.TicksPerSecond == 1);
Check("blink charm recharges in ten seconds", ExpertRules.BlinkCharmCooldownTicks / ExpertRules.TicksPerSecond == 10);
Check("tyrant's gaze reveals for six seconds", ExpertRules.TyrantsGazeRevealTicks / ExpertRules.TicksPerSecond == 6);
Check("blink charm is ready at zero", ExpertRules.BlinkCharmReady(0));
Check("blink charm is not ready while recharging", !ExpertRules.BlinkCharmReady(1));
Check("blink charm lengthens a short hit protection", ExpertRules.BlinkCharmImmuneTime(40) == 60);
Check("blink charm never shortens a longer protection", ExpertRules.BlinkCharmImmuneTime(90) == 90);
Check("countdown steps by one tick", ExpertRules.CountDown(5) == 4);
Check("countdown stops at zero", ExpertRules.CountDown(0) == 0 && ExpertRules.CountDown(-3) == 0);
Check("reveal is active while ticks remain", ExpertRules.RevealActive(1) && !ExpertRules.RevealActive(0));

// ConfigRules
Check("default health multiplier is 1", ConfigRules.DefaultHealthMultiplier == 1f);
Check("default damage multiplier is 1", ConfigRules.DefaultDamageMultiplier == 1f);
Check("default enrage threshold matches the README", ConfigRules.DefaultEnragePercent == 55);
Check("default staff drop odds match the README", ConfigRules.DefaultStaffDropDenominator == 3);
CheckFloat("multiplier clamps low", ConfigRules.ClampMultiplier(0.1f), ConfigRules.MinMultiplier);
CheckFloat("multiplier clamps high", ConfigRules.ClampMultiplier(9f), ConfigRules.MaxMultiplier);
CheckFloat("multiplier keeps values in range", ConfigRules.ClampMultiplier(1.5f), 1.5f);
Check("life scales with the multiplier", ConfigRules.ScaleLife(2400, 1.5f) == 3600);
Check("half life scales down", ConfigRules.ScaleLife(2400, 0.5f) == 1200);
Check("life rounds away from zero", ConfigRules.ScaleLife(101, 0.5f) == 51);
Check("life never drops below one", ConfigRules.ScaleLife(1, 0.5f) == 1);
Check("zero or negative life stays zero", ConfigRules.ScaleLife(0, 3f) == 0 && ConfigRules.ScaleLife(-10, 3f) == 0);
Check("huge life clamps to int max", ConfigRules.ScaleLife(int.MaxValue, 3f) == int.MaxValue);
Check("damage scales with the multiplier", ConfigRules.ScaleDamage(22, 1.5f) == 33);
Check("zero damage stays zero", ConfigRules.ScaleDamage(0, 3f) == 0);
Check("custom damage multiplier clamps", ConfigRules.ScaleDamage(10, 10f) == 30);
Check("enrage percent clamps low", ConfigRules.ClampEnragePercent(2) == 10);
Check("enrage percent clamps high", ConfigRules.ClampEnragePercent(99) == 90);
Check("enrage percent keeps values in range", ConfigRules.ClampEnragePercent(60) == 60);
Check("staff drop odds clamp low", ConfigRules.ClampStaffDropDenominator(0) == 1);
Check("staff drop odds clamp high", ConfigRules.ClampStaffDropDenominator(99) == 10);
Check("staff drop odds keep values in range", ConfigRules.ClampStaffDropDenominator(4) == 4);

// SummonRules
Check("Gazed lasts as long as the reveal", SummonRules.GazedTicks == ExpertRules.TyrantsGazeRevealTicks);
Check("summon hits on a Gazed enemy gain the bonus", SummonRules.GazedBonus(true, true) == SummonRules.GazedBonusDamage);
Check("non-summon hits gain nothing", SummonRules.GazedBonus(true, false) == 0);
Check("hits on enemies that are not Gazed gain nothing", SummonRules.GazedBonus(false, true) == 0);
Check("range check includes the edge", SummonRules.InRange(3f, 4f, 5f) && !SummonRules.InRange(3f, 4.1f, 5f));
Check("a lone familiar hovers straight above the player", Near(SummonRules.FamiliarIdleOffset(0, 1, 0).X, 0f) && SummonRules.FamiliarIdleOffset(0, 1, 0).Y < 0f);
Check("two familiars fan out to opposite sides",
    SummonRules.FamiliarIdleOffset(0, 2, 0).X < 0f && SummonRules.FamiliarIdleOffset(1, 2, 0).X > 0f);
Check("familiars never fan wider than the cap", Math.Abs(SummonRules.FamiliarIdleOffset(0, 12, 0).X) <= 110.001f);
Check("a zero count is treated as one familiar", Near(SummonRules.FamiliarIdleOffset(0, 0, 0).X, 0f));
Check("the sentry waits out its shot interval", !SummonRules.SentryShouldFire(SummonRules.SentryShotTicks - 1) && SummonRules.SentryShouldFire(SummonRules.SentryShotTicks));
Check("the sentry lowers its lid just after firing", SummonRules.SentryFrame(0) == 1 && SummonRules.SentryFrame(8) == 0);

Console.WriteLine(failures == 0 ? "all tests passed" : $"{failures} test(s) failed");
return failures == 0 ? 0 : 1;
