# Abra Assignment

This repository contains the implementation of the technical assignment for Abra.

## Solution Structure

```
AbraAssignment
│
├── Abra.Web2Lead.Api      // ASP.NET Core Web API
├── Plugins                // Dynamics 365 Plugin
├── WebResources           // JavaScript Web Resources
└── Abra.Web2Lead.Api.sln
```

---

# Task 1 – Web2Lead API

An ASP.NET Core Web API that creates Leads in Microsoft Dataverse.

### Features

- OAuth authentication using Microsoft Entra ID (Azure AD)
- Uses Microsoft.PowerPlatform.Dataverse.Client
- Request validation before sending data to Dataverse
- Email validation
- Optional sector field
- Returns appropriate HTTP status codes

### Endpoint

```
POST /api/Leads
```

Example request:

```json
{
  "firstName": "Ofir",
  "lastName": "Sabag",
  "email": "ofir@example.com",
  "companyName": "Abra",
  "sector": "Security",
  "inquiryDetails": "Test lead"
}
```

---

# Task 2 – Post Create Lead Plugin

A synchronous Post-Operation plugin registered on Lead Create.

### Logic

1. Retrieve the Lead email.
2. Search for an existing Contact with the same email.
3. If found:
   - Link the Lead to the Contact (`Parent Contact`).
4. If no Contact exists:
   - Create a new Contact using:
     - First Name
     - Last Name
     - Email
   - Link the Lead to the newly created Contact.

---

# Task 3 – Contact JavaScript

JavaScript Web Resources for the Contact form.

### Structure

- **common.js**
  - Shared helper methods
  - Form utilities
  - WebApi wrappers
  - Alert dialog wrapper

- **contact.js**
  - Contact-specific business logic

The code follows a modular namespace pattern to keep reusable functionality separated from entity-specific logic.

---

# Technologies

- .NET 8
- ASP.NET Core Web API
- Microsoft Dataverse
- Microsoft.PowerPlatform.Dataverse.Client
- Microsoft.Xrm.Sdk
- JavaScript
- Dynamics 365 Web API

---

# Running the API

The project uses **User Secrets** for sensitive configuration.

Configure the following values:

```
Dataverse:
    Url
    TenantId
    ClientId
    ClientSecret
```

Run the Web API and open Swagger:

```
https://localhost:<port>/swagger
```

---

# Repository

The repository contains:

- Web API
- Dynamics 365 Plugin
- JavaScript Web Resources
- Solution file

---

# Notes

Sensitive information such as client secrets and credentials is **not included** in the repository.

Configuration values are stored using ASP.NET Core User Secrets.
