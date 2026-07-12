# Project Overview

## Overview

Zyp is a URL shortener application where users get a shortened URL for a long URL. Users get routed to the long URL when requests land on the short URL.

## Goals / Features

1. Users are allowed to give a long URL and get a short URL as a response.
2. Users get redirected to the long URL via the short URL.
3. Have analytics on short URL clicks.

## Out of Scope

1. Authentication of users.

## Success Criteria

- Meeting all goals.

## Assumptions

- The system is designed with a stateless API which can be horizontally scaled.
- Analytics assumes total clicks per short URL.
- Short URL lengths are of fixed length, 7 chars, using base62 encoding.
- Expiration policy assumes no expiration
- Duplicate URL request hits handled by returning the already created shortened URL and have 5 retries.
- Users dont need to be authenticated
