using System;
using Avinir.SignalGraph;

bool grounded = true;
var actor = new SignalGraph<Mode, Signal>(Mode.Idle)
    .Allow(Mode.Idle, Signal.Jump, Mode.Air, () => grounded)
    .Allow(Mode.Air, Signal.Land, Mode.Idle);
actor.Send(Signal.Jump);

// Declare these enums at file scope:
// enum Mode { Idle, Air }
// enum Signal { Jump, Land }

Check(actor.Current == Mode.Air && !actor.Send(Signal.Jump), "double jump");
bool nested = true;
actor.Changed += (_, next) => nested = actor.Send(Signal.Jump);
Check(actor.Send(Signal.Land) && !nested, "nested event");
grounded = false;
Check(!actor.Send(Signal.Jump) && actor.Current == Mode.Idle, "guard rejected");
try { actor.Allow(Mode.Air, Signal.Land, Mode.Air); throw new Exception("duplicate"); }
catch (ArgumentException) { }
grounded = true;
Check(actor.Send(Signal.Jump), "guard recovered");

Console.WriteLine("All checks passed.");

static void Check(bool condition, string scenario)
{
    if (!condition) throw new Exception(scenario);
}

enum Mode { Idle, Air }
enum Signal { Jump, Land }
