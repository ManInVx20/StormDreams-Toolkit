# StormDreams Toolkit

Reusable systems, patterns and utilities for Unity (`com.stormdreams.toolkit`). Requires Unity 6000.3 or newer.

## Contents

| Area | What it provides |
|---|---|
| Event bus | `EventBus<T>` with `EventBinding<T>`; events are structs implementing `IEvent` |
| State machine | Plain C# `StateMachine` with predicate transitions, `IState`, `BaseState` |
| Singletons | `MonoSingleton<T>`, `PersistentMonoSingleton<T>` |
| Pooling | `PoolManager`, `PrefabPool`, `PooledObject`, `IPoolable` |
| Data | `DataManager` with a JSON (Newtonsoft) file service |
| Timers | `CountdownTimer`, `StopwatchTimer`, `Cooldown` |
| Utilities | `SDLogger`, `SerializableGuid` (with property drawer), Vector/Transform/GameObject/Collection/Math extensions |

## Installation

Open **Window > Package Manager > + > Install package from git URL** and enter:

```
https://github.com/ManInVx20/StormDreams-Toolkit.git
```

Append `#<tag>` to pin a version, for example `#v0.2.0`.

## Dependencies

| Package | Version | Source | Used for |
|---|---|---|---|
| `com.unity.nuget.newtonsoft-json` | 3.2.2 | Unity registry | JSON data service |

Unity installs it automatically; no scoped registry or NuGet setup is needed.

## License

MIT. See [LICENSE](LICENSE).
