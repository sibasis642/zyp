# Add caching layer

## Requirements

- the redirection should be really fast
- current implementation hits db , hence the need for caching
- use cache aside pattern
- redis layer to be part of Infra
- cache invalidation strategy - set ttl for 24 hours, can be changes to least used key etc

## OutOfScope

- implementation of other concerns in other layers is out of scope

## Acceptance

- cache layer introduction in redirection (Redirect controller)
- add tests
