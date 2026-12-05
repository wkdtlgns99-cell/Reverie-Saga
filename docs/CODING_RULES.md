# Coding Rules

Required before changing code, tests or executable configuration. Read the applicable architecture contracts and [verification commands](../README.md#verification).

- Deliver useful,maintainable structure and measured efficiency,not test-shaped patches;reject
  hardcoded outcomes,duplicated rules and unnecessary abstractions.
- Make small changes by responsibility, not arbitrary line counts;explain non-obvious exceptions. Separate formatting,
  structure and behavior;complexity thresholds belong in approved tool configuration. Preserve deterministic
  CORE,phase barriers,COMMIT-only writes,atomic durability/publication,idempotent retries,
  read-view ownership/lifetime and frozen contracts. Cache validated static metadata only.
- Validate external inputs without relying on asserts;preserve exact-type restrictions and
  specific rejection codes. CORE bugs must not become ordinary player rejections.
  No domain Any,silent catches,fake success or executable stubs.
- At external IO boundaries,cover library exceptions,owned-resource cleanup and unchanged
  precommit state. Count managed resources by exact identity;exclude sidecars/unowned paths.
- Async/UI boundaries log ordinary failures and expose explicit errors;preserve input,
  polling and shutdown after failure/cancellation. Process-control exceptions propagate.
