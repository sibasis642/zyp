# Click Updates

## Requirements

- Updates on ClickCount should not land into lost update problems due to concurrent requests
- use sychronization on db layer

## OutOfScope

- implementation of other concerns in other layers is out of scope

## Acceptance

- fulfill requirements
- add tests

## Observations

- future scope to have data collection asynchronously via service bus queue
- agent added cases for non relational db as well where it handled synchronization via semaphoreslim(allowed one thread into click updates)
