<picture>
  <source media="(max-width: 650px)" srcset="Docs~/cover-mobile.svg">
  <img src="Docs~/cover.svg" width="100%" alt="Signal graph">
</picture>

Typed gameplay transitions with guards, explicit rejection and protection against reentrant signals.

[![Core checks](https://github.com/avinir-nikolaev/unity-state-machine/actions/workflows/checks.yml/badge.svg)](https://github.com/avinir-nikolaev/unity-state-machine/actions/workflows/checks.yml)

### Guard a jump

![A grounded jump enters the air state. Landing returns to idle.](Docs~/motion.svg)

A grounded jump enters the air state. Landing returns to idle.

### Try it

Add the following Git URL in Unity 6 → Window → Package Manager → Install package from git URL.

`https://github.com/avinir-nikolaev/unity-state-machine.git#v1.0.0`

```csharp
using Avinir.SignalGraph;

bool grounded = true;
var actor = new SignalGraph<Mode, Signal>(Mode.Idle)
    .Allow(Mode.Idle, Signal.Jump, Mode.Air, () => grounded)
    .Allow(Mode.Air, Signal.Land, Mode.Idle);
actor.Send(Signal.Jump);

// Declare these enums at file scope:
// enum Mode { Idle, Air }
// enum Signal { Jump, Land }
```

### Dispatch contract

```mermaid
stateDiagram-v2
    [*] --> Idle
    Idle --> Air : Jump when grounded
    Air --> Idle : Land
```

Use the enums shown in the comments. Register edges once, then send signals from an input or physics adapter. Subscribe to `Changed` for animation and sound. A duplicate state/signal pair throws during configuration.

A missing edge, failed guard or nested call returns false. Guards run before the state changes. Observers run after commit, so a throwing observer leaves the new state in place. Queue follow-up signals in the caller for the next tick. Single-threaded.

### Verify

Run `dotnet run --project Checks~` with the .NET 10 SDK from a checkout. The [checks](Checks~/Program.cs) compile the same [source](Runtime/SignalGraph.cs) as the Unity assembly. Unity skips folders ending in `~`.

[More Unity projects](https://github.com/avinir-nikolaev)
