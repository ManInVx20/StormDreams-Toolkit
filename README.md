# StormDreams Toolkit

Reusable systems, patterns and utilities for Unity (`com.stormdreams.toolkit`). Requires Unity 6000.3 or newer.

## Contents

| Area | What it provides |
|---|---|
| Event bus | `EventBus<T>` with `EventBinding<T>`; events are structs implementing `IEvent` |
| State machine | Plain C# `StateMachine` with predicate transitions, `IState`, `BaseState` |
| Singletons | `MonoSingleton<T>`, `PersistentMonoSingleton<T>` |
| Pooling | `PoolManager`, `PrefabPool`, `PooledObject`, `IPoolable` |
| Data | `DataManager` with JSON (Newtonsoft) or binary (MemoryPack) file services |
| Timers | `CountdownTimer`, `StopwatchTimer`, `Cooldown` |
| Utilities | `SDLogger`, `SerializableGuid` (with property drawer), Vector/Transform/GameObject/Collection/Math extensions |

## Installation

Unity does not resolve scoped registries or NuGet packages on behalf of a Git package, so a few one-time steps
are needed in the consuming project. Follow them in order.

### 1. Add the OpenUPM registry

Add this to your project's `Packages/manifest.json` (merge with an existing `scopedRegistries` array if present):

```json
"scopedRegistries": [
  {
    "name": "package.openupm.com",
    "url": "https://package.openupm.com",
    "scopes": [
      "com.github-glitchenzo.nugetforunity",
      "com.cysharp.memorypack",
      "com.cysharp.zlinq",
      "com.cysharp.zstring"
    ]
  }
]
```

### 2. Install NuGetForUnity

MemoryPack and ZLinq ship their core DLLs on NuGet only, and the toolkit needs both. Add NuGetForUnity to the same
manifest's `dependencies` (or install it from **Package Manager > My Registries**):

```json
"com.github-glitchenzo.nugetforunity": "4.5.0"
```

### 3. Install the NuGet packages

Open **NuGet > Manage NuGet Packages**, search for each package, and install the version listed:

| NuGet package | Version |
|---|---|
| MemoryPack | 1.22.0 |
| ZLinq | 1.6.1 |

NuGetForUnity pulls in their own dependencies (`MemoryPack.Core`, `MemoryPack.Generator`,
`System.Collections.Immutable`, `System.Runtime.CompilerServices.Unsafe`) and writes `Assets/packages.config` and
`Assets/Packages`. Commit those so teammates do not need to repeat this step.

### 4. Install the toolkit

Open **Window > Package Manager > + > Install package from git URL** and enter:

```
https://github.com/ManInVx20/StormDreams-Toolkit.git
```

Append `#<tag>` to pin a version, for example `#v0.1.0`. Unity installs `com.cysharp.memorypack`,
`com.cysharp.zlinq`, `com.cysharp.zstring` and `com.unity.nuget.newtonsoft-json` automatically through the registry
from step 1. Because the NuGet packages are already in place, it should compile without errors.

## Dependencies

| Package | Version | Source | Used for |
|---|---|---|---|
| `com.unity.nuget.newtonsoft-json` | 3.2.2 | Unity registry | JSON data service |
| `com.cysharp.memorypack` | 1.22.0 | OpenUPM | Binary data service (Unity integration) |
| `com.cysharp.zlinq` | 1.6.1 | OpenUPM | Allocation-free LINQ (Unity integration) |
| `com.cysharp.zstring` | 2.6.0 | OpenUPM | Allocation-free strings (editor drawer) |
| `MemoryPack` | 1.22.0 | NuGet | Core library for the binary data service |
| `ZLinq` | 1.6.1 | NuGet | Core library for ZLinq |

## License

MIT. See [LICENSE](LICENSE).
