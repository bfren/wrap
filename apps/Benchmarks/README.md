# Wrap benchmarks

Compares Wrap 1.x with the current 2.x code using [BenchmarkDotNet](https://benchmarkdotnet.org).

- `AppBenchmarkv1` runs against **Wrap 1.4.0 from NuGet**.
- `AppBenchmarkv2` runs against the **local code** in `src/`.

Both apps compile the same files from this folder, so every benchmark runs identical code against each version. Both target `net11.0`, so the runtime is the same too.

## Running

Run each benchmark **in its own process**, in Release, from Git Bash. Run it from `apps/AppBenchmarkv1` or `apps/AppBenchmarkv2`:

```bash
dotnet build -c Release
dotnet run -c Release --no-build -- --list flat | grep '^Benchmarks\.' | while read -r b; do
  dotnet run -c Release --no-build -- --filter "$b" | grep -E '^\| [A-Z]' | grep -v '^| Method'
done
```

To run a single benchmark:

```bash
dotnet run -c Release -- --filter "Benchmarks.ResultBenchmarks.Bind"
```

Run v1 and v2 back to back on the same machine, with nothing heavy running, and compare the two outputs. BenchmarkDotNet can't join results across the two apps.

## Allocation check

The `Allocations` workflow runs `Check-Allocations.ps1` on every push to a branch that changes `src/`. It runs each v2 benchmark in its own process with `--job short`, about 12 minutes for all of them, and fails if any benchmark allocates more than `allocations.json` allows, plus 8 B for measurement noise. Allocations are checked because, unlike timings, they repeat exactly from run to run. Timings on shared runners are too noisy to compare.

```bash
pwsh apps/Benchmarks/Check-Allocations.ps1          # check against allocations.json
pwsh apps/Benchmarks/Check-Allocations.ps1 -Update  # rewrite allocations.json after an intended change
```

A new or renamed benchmark fails the check until `allocations.json` is updated.

## Things that skew the results

- **Several benchmarks in one run.** BenchmarkDotNet 0.15.8 can't start a separate process for `net11.0`, so `Program.cs` always adds `--inProcess`. Benchmarks in the same run then share JIT state and profile data. A method such as `R.Match<int,int>` ends up compiled for whichever benchmark ran first. `MatchFailure` measured 13–17 ns in a combined run but 2.5 ns on its own. Allocations change too: `MaybeMap` allocated 112 B in a combined run but 11.83 KB on its own. That's why the loop above starts a new process for each benchmark. Drop `--inProcess` once a BenchmarkDotNet release supports .NET 11.
- **`DOTNET_TieredCompilation=0`** changes what gets allocated, not only the timings. `MaybeFilter` allocated 112 B with it and 21.16 KB without it, so don't use it to speed up a run.
- **Ad-hoc timing loops and wrapper methods.** A helper that wraps the code under test can stop the JIT inlining it, which hides optimisations such as stack-allocating a `yield` iterator. An early test like that favoured returning `[x]` from `GetEnumerator`. In a real benchmark it was 20× slower than `yield`. Measure with BenchmarkDotNet, as here.
- **`--job dry`** runs a single cold iteration. It's useful for checking that everything runs, but its timings and allocations mean nothing.
- **About 0 ns** means the JIT optimised the call away entirely. Read it as "free", not as an exact figure.
- Repeated runs of the same benchmark differ by up to about 0.5 ns, so treat smaller differences as noise.

## Results

Measured on 1 December 2026 on branch `194-work-on-hot-paths-to-improve-performance` (commit `512af72`). Each benchmark ran in its own process, v1 and then v2 back to back, so each pair saw the same machine state. Timings for both versions shift by 5–10% from day to day, so compare the two versions within one run, not across runs.

```
BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10075)
AMD Ryzen 7 3700X 3.60GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 11.0.100
  [Host] : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v3
```

Time is the mean per operation. Allocated is per operation. The enumerable benchmarks process 1,000 items, half Some/Ok and half None/Failure. Only benchmarks that also build against v1 are listed here. `allocations.json` holds the allocations of every v2 benchmark.

### EnumerableBenchmarks

| Benchmark | v1 time | v1 allocated | v2 time | v2 allocated | v2 vs v1 |
|---|---:|---:|---:|---:|---|
| MaybeFilter | 25.78 µs | 130.54 KB | 6.198 µs | 10.63 KB | **4.2× faster** |
| MaybeMap | 16.04 µs | 89.95 KB | 5.986 µs | 11.83 KB | **2.7× faster** |
| MaybeAsyncMap | 23.91 µs | 106.48 KB | 8.642 µs | 28.27 KB | **2.8× faster** |
| MaybeFilterMap | 37.96 µs | 224.3 KB | 7.741 µs | 21.17 KB | **4.9× faster** |
| MaybeIterate | 7.009 µs | 31.25 KB | 1.083 µs | 0 B | **6.5× faster** |
| ResultFilter | 42.09 µs | 172.87 KB | 13.02 µs | 6.9 KB | **3.2× faster** |
| ResultMap | 31.72 µs | 175.89 KB | 12.04 µs | 128 B | **2.6× faster** |
| ResultAsyncMap | 41.77 µs | 192.41 KB | 16.63 µs | 32.54 KB | **2.5× faster** |
| ResultFilterMap | 57.79 µs | 305.22 KB | 12.11 µs | 6.91 KB | **4.8× faster** |
| ResultIterate | 9.136 µs | 31.25 KB | 1.080 µs | 0 B | **8.5× faster** |
| MaybeAsyncBind | 23.11 µs | 63.36 KB | 8.863 µs | 28.27 KB | **2.6× faster** |
| MaybeAsyncIterate | 6.852 µs | 31.4 KB | 1.105 µs | 72 B | **6.2× faster** |
| ResultAsyncBind | 24.53 µs | 63.51 KB | 15.85 µs | 32.54 KB | **1.5× faster** |
| ResultAsyncIterate | 9.200 µs | 31.4 KB | 1.106 µs | 72 B | **8.3× faster** |

### MaybeBenchmarks

| Benchmark | v1 time | v1 allocated | v2 time | v2 allocated | v2 vs v1 |
|---|---:|---:|---:|---:|---|
| WrapInt | 4.417 ns | 24 B | 0.0 ns | 0 B | **free** (inlined away) |
| WrapString | 6.140 ns | 24 B | 1.720 ns | 0 B | **3.6× faster** |
| WrapNull | 0.8208 ns | 0 B | 0.0177 ns | 0 B | **free** (inlined away) |
| Map | 9.926 ns | 48 B | 1.468 ns | 0 B | **6.8× faster** |
| Bind | 6.312 ns | 24 B | 1.792 ns | 0 B | **3.5× faster** |
| MatchSome | 1.504 ns | 0 B | 1.269 ns | 0 B | **1.2× faster** |
| MatchNone | 1.055 ns | 0 B | 1.272 ns | 0 B | 1.2× slower |
| Chain | 16.31 ns | 72 B | 3.924 ns | 0 B | **4.2× faster** |
| Linq | 39.56 ns | 248 B | 2.351 ns | 0 B | **16.8× faster** |
| AsyncMap | 42.71 ns | 248 B | 27.54 ns | 144 B | **1.6× faster** |
| AsyncAudit | 37.76 ns | 224 B | 22.04 ns | 144 B | **1.7× faster** |
| AsyncBind | 31.14 ns | 168 B | 30.04 ns | 144 B | about the same |
| AsyncFilter | 42.19 ns | 248 B | 26.79 ns | 144 B | **1.6× faster** |
| AsyncMatch | 21.15 ns | 144 B | 20.22 ns | 144 B | about the same |
| AsyncToResult | 74.51 ns | 392 B | 22.71 ns | 152 B | **3.3× faster** |
| UnsafeUnwrap | 0.4586 ns | 0 B | 0.0007 ns | 0 B | **free** (inlined away) |
| UnsafeForeach | 0.4630 ns | 0 B | 0.0051 ns | 0 B | **free** (inlined away) |
| Foreach | 0.5629 ns | 0 B | 0.0001 ns | 0 B | **free** (inlined away) |
| If | 14.28 ns | 64 B | 3.725 ns | 0 B | **3.8× faster** |
| MapIf | 21.77 ns | 144 B | 2.232 ns | 0 B | **9.8× faster** |
| MatchIf | 8.825 ns | 40 B | 2.771 ns | 0 B | **3.2× faster** |
| ToResult | 75.78 ns | 272 B | 21.99 ns | 176 B | **3.4× faster** |
| UnwrapNone | 13.38 ns | 104 B | 0.9426 ns | 0 B | **14.2× faster** |

### ResultBenchmarks

| Benchmark | v1 time | v1 allocated | v2 time | v2 allocated | v2 vs v1 |
|---|---:|---:|---:|---:|---|
| WrapInt | 3.993 ns | 24 B | 0.3038 ns | 0 B | **13.1× faster** |
| WrapString | 5.401 ns | 24 B | 3.131 ns | 0 B | **1.7× faster** |
| Fail | 14.06 ns | 72 B | 7.126 ns | 64 B | **2.0× faster** |
| Map | 24.16 ns | 144 B | 4.581 ns | 0 B | **5.3× faster** |
| Bind | 6.251 ns | 24 B | 2.356 ns | 0 B | **2.7× faster** |
| MatchOk | 1.916 ns | 0 B | 1.768 ns | 0 B | **1.1× faster** |
| MatchFailure | 1.634 ns | 0 B | 2.114 ns | 0 B | 1.3× slower |
| Chain | 31.23 ns | 168 B | 5.357 ns | 0 B | **5.8× faster** |
| Linq | 49.77 ns | 344 B | 6.781 ns | 0 B | **7.3× faster** |
| AsyncMap | 49.92 ns | 344 B | 30.93 ns | 160 B | **1.6× faster** |
| AsyncAudit | 37.64 ns | 224 B | 32.10 ns | 160 B | **1.2× faster** |
| AsyncBind | 28.41 ns | 168 B | 24.90 ns | 160 B | **1.1× faster** |
| AsyncFilter | 35.20 ns | 248 B | 28.27 ns | 160 B | **1.2× faster** |
| AsyncMatch | 23.24 ns | 144 B | 22.30 ns | 152 B | about the same |
| AsyncToMaybe | 71.56 ns | 400 B | 27.82 ns | 152 B | **2.6× faster** |
| UnsafeUnwrap | 0.4650 ns | 0 B | 0.3757 ns | 0 B | **1.2× faster** |
| If | 17.90 ns | 64 B | 3.276 ns | 0 B | **5.5× faster** |
| MapIf | 36.23 ns | 232 B | 7.048 ns | 0 B | **5.1× faster** |
| MatchIf | 9.720 ns | 40 B | 3.348 ns | 0 B | **2.9× faster** |
| ToMaybe | 12.53 ns | 48 B | 1.112 ns | 0 B | **11.3× faster** |
| UnwrapFailure | 5.737 ns | 24 B | 1.898 ns | 0 B | **3.0× faster** |

### Notes

- **v2 is faster in 53 of 58 benchmarks and about the same in three.** Most single operations allocate nothing.
- **Result `AsyncMatch` allocates 8 B more than v1** (152 B against 144 B). The extra bytes are in the benchmark's own `Task.FromResult`, not `MatchAsync`. `Result<int>` is a 16-byte struct (the value, the `isOk` flag and a `StrongBox<Failure>` reference), so a `Task<Result<int>>` is 80 B. In v1 it held an 8-byte reference to an existing `Ok` and was 72 B. The returned `Task<int>` is 72 B in both. The other Result async benchmarks allocate 160 B, where Maybe's allocate 144 B, because they also return a `Task<Result<int>>`. The trade-off is that v2 never allocates an `Ok` or `Failure` object for each result.
- **`If`, `MapIf`, `MatchIf`, `ToMaybe` and `Unwrap` allocate nothing in v2.** In v1 each call allocated 24–232 B, mostly for the closures that captured the caller's functions. `ToResult` on `None` still allocates 176 B, because it builds a `Failure` with a message and context.
- **`MaybeFilter` allocates half what it did on 14 November** (10.63 KB, was 21.16 KB), because `Filter` now returns the original Maybe instead of wrapping the value again (commit `0bac529`).
- **`Fail` and `ToResult` allocate 8 B more than on 14 November**, because each `Failure` now carries a `FailureKind` (commit `b77641b`).
- **`MatchNone` is not really slower than v1.** It took 0.90–1.29 ns over three separate runs, against 1.08–1.52 ns for v1, so the gap in the table is noise.
- **`MatchFailure` is about 0.5 ns slower than v1** in every run, as it was on 14 November. `Result<T>` is a struct, so `Match` reads three fields into registers, where v1 read one reference.
- **Result `Map` takes 4.6 ns, against 12.3 ns before commit `512af72`.** `R.Try` held the `try`, so the JIT couldn't inline it, and it returned the 16-byte `Result` through memory for `Map` to copy. Now a private `Invoke` holds the `try` and returns only the exception, with the value in an `out` parameter, and `Try` inlines into `Map`. The same commit builds the `Failure` context string with `string.Concat` and caches `DefaultExceptionHandler` in a field. Result `Chain` went from 7.7 to 5.4 ns, Result `Linq` from 7.8 to 6.8 ns, Maybe `ToResult` from 62 to 22 ns, and the Result enumerable benchmarks that map or filter are 18–33% faster.
- **Result `MapIf` is obsolete**, and in `Wrap.Obsolete` it calls its replacement, `Filter(fTest).Map(f)`. Its time is `Map` plus `Filter`: 13.5 ns before commit `512af72`, against 8.337 ns on 14 November when it was a single `switch`, and 7.0 ns now. We aren't optimising it further, because new code should call `Filter` and `Map` directly.
- **Result `WrapInt` measures either about 0.02 ns or 0.30 ns** in v2, depending on the process: 0.30 ns in 11 of 16 separate runs. The JIT produces the same machine code each time, and the empty overhead loop stays at 1.78 ns per call, but the `WrapInt` loop takes one CPU cycle longer in some processes. A `Result<int>` is 16 bytes, so `WrapInt` returns it through three stores to a buffer on the caller's stack. Maybe `WrapInt` returns 8 bytes in a register and doesn't vary like this. So the extra cycle is probably a hardware effect on those stores that depends on where each process puts its code and stack, such as alignment or address aliasing. That isn't confirmed with hardware counters, and Wrap's code can't change it.
- **v1 Maybe `Linq` allocates either 192 B or 248 B**, depending on the process. v1 is the unchanged 1.4.0 package.
- **Result `Bind`, `Map`, `Match`, `Unwrap` and `ToMaybe` use a discard (`_ =>`) for the failure arm**, with a code comment saying why. An explicit `Failure =>` arm made the JIT set up a 40-byte `Failure` local on every call: Result `Chain` took 28.9 ns with it, 17.3 ns once `Bind` and `Map` used a discard, and 8.4 ns once `Match` did too.
- The reasons behind these numbers (`StrongBox<Failure>`, `PassFailure`, `TryGetLeft`/`TryGetRight`, `yield`) are recorded in section 10 of [the union types analysis](https://github.com/bfren/wrap/blob/06396aaa58534d937fbe6eebcbaf78bd7006cd1f/docs/union-types-analysis.md), kept in the git history.
