# Technical Debt Report - Claro CRM

**Generated:** January 2026
**Last Updated:** January 25, 2026
**Status:** In Progress

---

## Summary

| Category | Severity | Count | Status |
|----------|----------|-------|--------|
| Backup Files | CRITICAL | 8 | RESOLVED |
| Domain Model Issues | CRITICAL | 4 | RESOLVED |
| Security Issues | CRITICAL | 1 | Open |
| Incomplete Implementations | CRITICAL | 3 | Open |
| Error Handling | HIGH | 10+ | Open |
| Performance Issues | HIGH | 2+ | Open |
| Misspellings (Files) | MEDIUM | 2 | Open |
| Test Code in Production | MEDIUM | 3 | Open |
| Missing Tests | HIGH | 0 test projects | Open |

---

## RESOLVED Issues

### Backup Files (8 files) - RESOLVED
All backup `.csproj` files have been deleted from the repository.

### Domain Model Issues - RESOLVED

| Issue | File | Fix |
|-------|------|-----|
| Duplicate `FinalReport` property | `Study.cs` | Removed duplicate declarations |
| `Prise` typo | `Value.cs` | Renamed to `Price` |
| `companyId` lowercase | `AssetProject.cs` | Renamed to `CompanyId` |
| `values` lowercase | `Study.cs` | Renamed to `Values` |
| Inconsistent namespaces | 30+ files | Consolidated to `AssetsCrm.Domain.JsonObjects` |
| Wrong exception type | `Study.cs` | Changed `ArgumentNullException` to `ArgumentOutOfRangeException` |
| TagsController broken | `TagsController.cs` | Fixed missing using and method signatures |

---

## CRITICAL Issues (Open)

### 1. Exposed API Key (SECURITY)

**File:** `Common/Services/AiService/AI.cs:14-15`

```csharp
//    new ApiKeyCredential(
//        "CQH6dLOzwJdCcGqWTT5A4mlqdpWjhItJMI0q8VGP2ChyN4QbV1GOJQQJ99AKACHYHv6XJ3w3AAABACOG6T0S")
```

**Action:** Remove immediately and rotate the API key.

### 2. Silent Error Handling (Multiple Locations)

These catch blocks swallow exceptions without logging:

| File | Line | Issue |
|------|------|-------|
| `Infrastructure/ClaroDbContext.cs` | 86-89 | `catch { // ignored }` |
| `Infrastructure/Services/SmsServices/SmsService.cs` | 37-40 | `catch { // ignored }` |
| `Infrastructure/Services/StorageServices/S3StorageManager.cs` | 62-65 | Returns `true` on failure! |
| `Application/Common/Helpers/FileHelper.cs` | 49, 80 | `// ignored` |
| `Modules/Identity/Identity.Infrastructure/IdentityDbContext.cs` | 92 | `// ignored` |

**Critical Bug in S3StorageManager.cs:**
```csharp
catch
{
    return true;  // Returns success even on delete failure!
}
```

### 3. NotImplementedException Methods

| File | Method | Status |
|------|--------|--------|
| `Infrastructure/Services/StorageServices/S3StorageManager.cs:18` | `SaveAsync(string, byte[], string)` | Not implemented |
| `Common/EmailService/Infrastructure/Senders/LocalClaroEmailSender.cs:35` | `SendAsync` (overload 1) | Not implemented |
| `Common/EmailService/Infrastructure/Senders/LocalClaroEmailSender.cs:37` | `SendAsync` (overload 2) | Not implemented |

---

## HIGH Issues (Open)

### 4. Typos in File Names

| File | Current Name | Should Be |
|------|--------------|-----------|
| `Modules/AssetsCrm/AssetsCrm.Application/Commands/Studies/StudiesPutCommond.cs` | `StudiesPutCommond` | `StudiesPutCommand` |
| `Modules/AssetsCrm/AssetsCrm.Application/Queries/Studies/StudiesGetPageQueryesssss.cs` | `StudiesGetPageQueryesssss` | `StudiesGetPageQuery` |

### 5. HttpClient Created Per-Request (Performance)

**Files:**
- `Infrastructure/Services/SmsServices/SmsService.cs:45-79`
- `Infrastructure/Services/SmsServices/SmsEgService.cs:46-78`

**Issue:** Creating `HttpClient` and `HttpClientHandler` per request causes:
- Socket exhaustion
- Performance degradation
- Memory leaks

**Fix:** Use `IHttpClientFactory` via dependency injection.

### 6. Incomplete TODO Comments

**File:** `Infrastructure/Services/SmsServices/SmsEgService.cs:39`
```csharp
catch (Exception ex)
{
    //TODO:
    Console.WriteLine(ex);  // Should use proper logging
}
```

**File:** `Modules/AssetsCrm/AssetsCrm.Application/Commands/Assets/AssetsPostCommand.cs:17`
```csharp
Code = "", //ToDo fill this
```

### 7. Generic Exception Throws

Should use specific exception types:

| File | Line | Current | Should Be |
|------|------|---------|-----------|
| `Modules/AssetsCrm/AssetsCrm.Application/Commands/Tags/TagsPutCommand.cs` | 17 | `throw new Exception("Tag not found")` | `throw new NotFoundException("Tag", id)` |
| `Modules/Identity/Identity.Infrastructure/DependencyInjection.cs` | 60 | `throw new Exception("...")` | `throw new InvalidOperationException("...")` |

### 8. ArgumentException Without Messages

| File | Line |
|------|------|
| `Infrastructure/Services/StorageServices/S3StorageManager.cs` | 27 |
| `Infrastructure/Services/StorageServices/LocalStorageService.cs` | 24, 75 |
| `Infrastructure/ClaroDbContext.cs` | 49 |

---

## MEDIUM Issues (Open)

### 9. Test Code in Production

These should be removed or moved to a test project:

- `ClaroWeb/API/Controllers/TestController.cs`
- `Infrastructure/Services/CacheServices/Testing.cs`
- `Infrastructure/Jobs/Tests/` directory

### 10. Magic Numbers

**File:** `ClaroWeb/API/Configurations/RateLimiterConfiguration.cs`
```csharp
PermitLimit = 100,      // Should be configurable
QueueLimit = 100,       // Should be configurable
StatusCode = 418        // "I'm a teapot" - unusual choice
```

**File:** `Application/Common/Models/PagingOptionsRequest.cs:127, 130`
```csharp
.InclusiveBetween(0, 99999);
.InclusiveBetween(-99999, 99999);
```

### 11. Empty XML Documentation

**File:** `Common/Services/AiService/AI.cs`
```csharp
/// <summary>
/// </summary>
public class Ai
{
    /// <summary>
    ///
    /// </summary>
    /// <returns></returns>
```

### 12. Hardcoded Configuration Keys

Should extract to constants:

```csharp
// SmsService.cs
_configuration["Cequens:Uri"]
_configuration["Cequens:Token"]
_configuration["Cequens:SenderName"]

// StorageConfiguration.cs
configuration["S3:AccessKey"]
configuration["S3:SecretKey"]
```

### 13. SSL Certificate Validation Bypass

**Files:**
- `Infrastructure/Services/SmsServices/SmsEgService.cs:46-57`
- `Infrastructure/Services/SmsServices/SmsService.cs:45-56`

```csharp
ServerCertificateCustomValidationCallback = (_, _, _, sslPolicyErrors) =>
{
    if (_env.IsDevelopment())
    {
        return true;  // Disables SSL validation in dev
    }
    return sslPolicyErrors == SslPolicyErrors.None;
}
```

**Note:** Acceptable for development but should be logged.

### 14. Typo in Error Message

**File:** `ClaroWeb/API/Filters/ApiExceptionFilterAttribute.cs:127`
```csharp
"The specified resource was not founded"  // Should be "found"
```

---

## LOW Issues (Open)

### 15. Commented-Out Code

| File | Description |
|------|-------------|
| `Common/Services/AiService/AI.cs:11-33` | Entire Azure OpenAI implementation |
| `Modules/AssetsCrm/AssetsCrm.Application/Commands/Studies/StudiesPutCommond.cs:43-47` | Tag assignment logic |
| `Common/EmailService/Infrastructure/Senders/LocalClaroEmailSender.cs:18-30, 50-62` | Logging infrastructure |
| `Infrastructure/Services/SmsServices/SmsService.cs:34` | Amazon SMS implementation |

### 16. Hardcoded Delays

**File:** `Infrastructure/Services/CacheServices/Testing.cs:19`
```csharp
await Task.Delay(6000);  // 6-second hardcoded delay
```

### 17. Missing Unit Tests

- No Unit Test projects found in the repository
- No integration tests
- Complex validation logic untested

---

## Recommended Action Plan

### Phase 1: Critical (Immediate)

- [x] ~~Delete all 8 backup `.csproj` files~~ DONE
- [x] ~~Fix duplicate FinalReport in Study.cs~~ DONE
- [x] ~~Fix property naming (Prise, companyId, values)~~ DONE
- [x] ~~Consolidate namespaces to JsonObjects~~ DONE
- [ ] Remove API key from `AI.cs` comments
- [ ] Rotate the exposed Azure OpenAI API key
- [ ] Fix S3 delete returning `true` on failure
- [ ] Replace bare `catch` blocks with proper logging

### Phase 2: High Priority (Week 1-2)

- [ ] Rename `StudiesPutCommond.cs` → `StudiesPutCommand.cs`
- [ ] Rename `StudiesGetPageQueryesssss.cs` → `StudiesGetPageQuery.cs`
- [ ] Implement `IHttpClientFactory` for SMS services
- [ ] Remove test code from production
- [ ] Replace generic `Exception` throws with specific types
- [ ] Add error messages to `ArgumentException` throws
- [ ] Implement `NotImplementedException` methods or remove them

### Phase 3: Medium Priority (Week 3-4)

- [ ] Create Unit Test project
- [ ] Write tests for critical business logic
- [ ] Add proper XML documentation
- [ ] Extract magic numbers to configuration/constants
- [ ] Remove all commented-out code
- [ ] Fix typo "founded" → "found"

### Phase 4: Ongoing

- [ ] Establish code review standards
- [ ] Add pre-commit hooks for code quality
- [ ] Set up CI/CD with code analysis
- [ ] Regular technical debt reviews

---

## Progress Tracking

| Date | Items Resolved | Notes |
|------|----------------|-------|
| Jan 25, 2026 | 8 backup files deleted | Cleaned up repository |
| Jan 25, 2026 | Domain model fixes (7 items) | Fixed build errors, naming conventions, namespaces |

---

## Notes

- This report should be reviewed and updated after each fix
- Track progress using the checkboxes above
- Assign owners to each phase for accountability
- Build currently passes with 0 errors
