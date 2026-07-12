# Redirect controller fix

## Issues

- users when hit shorten url , it also fires a get request for favicon and we intercept get requests in redirect controller. Two requests hit when user clicks on shorten url
- app logs going forward will have noise

## OutOfScope

- implementation of other concerns in other layers is out of scope

## Acceptance

- faicon requests from browser has to be ignored by system
- add tests for this
