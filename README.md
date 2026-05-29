# Levolution Clock Progressable

Clock-driven progress and value interpolation primitives for Levolution Clock.

## Features

- Enumerate normalized animation progress from any `IClock`.
- Convert progress into typed values through `ILerp<T>` and `ValueScaler<T, TLerp>`.
- Await clock-driven durations with cancellation support.
- Use manual or custom clocks for deterministic tests and simulations.
- Keep the core package independent from UnityEngine.

## Installation

Add this package and `levolution.clock` to your Unity Package Manager manifest:

```json
{
  "dependencies": {
    "levolution.clock": "https://github.com/LeonAkasaka/Levolution.Clock-UnityPackage.git",
    "levolution.clock.progressable": "https://github.com/LeonAkasaka/Levolution.Clock.Progressable-UnityPackage.git"
  }
}
```

## Quick Start

```csharp
using Levolution.Clock;
using Levolution.Clock.Progressable;

var clock = new ManualClock();
var progressable = clock.Begin(1.0f);

foreach (var progress in progressable)
{
    var value = progress;
}
```

## Value Interpolation

```csharp
using Levolution.Clock;
using Levolution.Clock.Progressable;

var clock = Clocks.System;
var values = clock.Begin(2.0f).From(0f, 10f, new FloatLerp());

foreach (var value in values)
{
    // Apply the interpolated value to your own target.
}
```

## Waiting

```csharp
await Clocks.System.WaitAsync(0.5f, cancellationToken);
```

## Relationship to Levolution Clock

`Levolution.Clock` owns time sources and clock composition. This package turns those clocks into finite progress sequences, delta progress, and interpolated values. Looping, bouncing, and easing should be composed at the clock layer when possible.

## License

MIT License. See [LICENSE](LICENSE).
