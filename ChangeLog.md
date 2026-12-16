# Changelog

All notable changes to this project will be documented in this file.
Messerli.ChangeCase adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## Messerli.ChangeCase 2.0.0

### Breaking Changes

* Depends on Funcky 4 (`[4.1.0, 5)`) instead of Funcky 3.
* Target frameworks are now `netstandard2.0`, `net10.0` and `net11.0`. The `net6.0` target was removed.

The public API and the casing behaviour are unchanged.

## Messerli.ChangeCase 1.1.0

* Support a single dot (`.`) as incoming separator.
* Numbers adjacent to words are parsed as words. (one or multiple digits)

