# Code Standards

## General

- Follow SOLID.
- Split work into chunks if the requirement is too broad.
- Prompt the user if a requirement is missing that could affect implementation approaches; proceed upon approval.
- Follow CLEAN architecture
- Zyp.Api, Zyp.Functions is my presentaion layer
- Zyp.Application is my application layer which would orchestrate use cases
- Zyp.Domain contains my domain entities
- Zyp.Infrastructure should deal with my infra (like dbs, external dependencies)
