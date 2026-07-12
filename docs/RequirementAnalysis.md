# Requirement Analysis

## Functional Requirements

- Any user can create short URLs in the system.
- Users would be redirected to long URLs from short URLs.
- Analytics on the system should be present.

## Non-Functional Requirements

- System should be highly available.
- System should be scalable.
- System components should be testable.

## Ambiguities

- Application peak load is not mentioned.
- Analytics requirement was too broad.
- Max number of unique URLs that the system can support.
- Expiration policy.
- Short URL length constraints not given.
- Duplicate URL request hits handling.

## Assumptions

- Throughput requirements are not mentioned; the system is designed with a stateless API which can be horizontally scaled.
- Analytics assumes total clicks per short URL.
- Short URL lengths are of fixed length, 7 chars, using base62 encoding.
- Expiration policy assumes no expiration if the user does not specify.
- Duplicate URL request hits handled by returning the already created shortened URL and have 5 retries.
