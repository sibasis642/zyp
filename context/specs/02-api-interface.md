# Create api Interface

## Requirements

- Create Api interfaces
- api endpoint to create short url
- creation of short url should be resilient when collistion occurs and retry few times before returing error response
- api endpoint that redirects to long url
- redirects should be 302 as analytics should be captured by system
- api endpoint to get analytics data
- put components in their respective layers
- input validations to be done
- you can have api layer to depend on definitions/abstractions in other layers
- have swagger UI
- main domain entity in the system is URL(id, shorturl, longurl, createdAt, expiresAt, ClickCount)

## OutOfScope

- implementation of other concerns in other layers is out of scope

## Acceptance

- Added changes should build fine with no errors
- test cases added should test the functionality and pass.

## Observations

- agent created all modules instead of just api interface as I had the requirement that proj. should build.
- Hence it created all dependendent modules underneath
