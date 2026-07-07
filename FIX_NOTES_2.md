# Fix Notes 2

Fixed compile error:

```text
IHttpClientFactory could not be found
```

Reason:
`IHttpClientFactory` requires an additional package/reference that was not included.

Fix:
- Removed `IHttpClientFactory` from `ModelProvider`
- Used a static `HttpClient` instead
- Removed `builder.Services.AddHttpClient()`

Use this package instead of previous v10.0 builds.
