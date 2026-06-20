Analyze existing application

Context:
- Provide a list of files to inspect (Program.cs, DI, DbContexts, EventStore, consumers, appsettings).

Task:
- Produce a short report listing: projects, DbContexts, event types, registered services, hosted services, and missing configuration points.

Deliverable:
- JSON summary with keys: projects[], dbContexts[], eventTypes[], hostedServices[], missingConfig[]

Instructions:
- Use only files provided in the workspace. Do not modify code.
