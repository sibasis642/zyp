# Add Async Analytics (Brownfield)

## Requirements

- Move away from synchronous analytics capture to asynchrnous approach
- Use Azure service bus queue to drop a light weight message for asynchrnous update in db
- Background process should listen to the queue and process the analytics update
- Pushing mechanism should be loosely coupled like others are
- Application layer and infra layer are the impacted areas for this change
- should only concentrate on endpoint handling redirects from short url to long url flow

## OutOfScope

- Dont' implement the background process which handles analytics updates

## Acceptance

- Analytics updates should asycnhrnously drop a packet in queue for down stream process to consume and update
- add tests ensuring async analytics capture

## Observations
