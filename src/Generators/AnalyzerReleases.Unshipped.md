; Unshipped analyzer release
; https://github.com/dotnet/roslyn-analyzers/blob/main/src/Microsoft.CodeAnalysis.Analyzers/ReleaseTrackingAnalyzers.Help.md

### New Rules

Rule ID | Category | Severity | Notes
--------|----------|----------|-------
WRAP001 | Wrap.Failure | Error | Method must be static partial and return Failure
WRAP002 | Wrap.Failure | Error | Failure message must not be empty
WRAP003 | Wrap.Failure | Error | Every parameter must have a placeholder, and every placeholder a parameter
WRAP004 | Wrap.Failure | Warning | Placeholder name should match the parameter at the same position
WRAP005 | Wrap.Failure | Error | Method must not be generic or an extension method, have params, ref, out or in parameters, or be in a file-local type
WRAP006 | Wrap.Failure | Error | Failure kind must not be empty when set
WRAP007 | Wrap.Failure | Error | Method must not have more than one Exception parameter
