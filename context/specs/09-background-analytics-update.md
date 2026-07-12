# Background Analytics update

## Requirements

- A azure function service bus queue trigger function to process click events
- It fits in my presentation layer, in a new folder Zyp.Functions
- Process calls Application layer and follows the flow as we have now
- Function should batch events and fire consodilated query updates to db, using Infra layer to finally roll updates
- no single message processing

## OutOfScope

- Don't touch other functionalities
- don't consider DLQ processing or retries for now

## Acceptance

- Analytics updates happens via the azure function successfully by batching messages on queue
- add tests ensuring async analytics capture

## Observations
