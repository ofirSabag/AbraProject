# Abra Web2Lead API

## Overview

This project is a .NET 8 Web API that receives Lead information from an external system and creates a Lead record in Microsoft Dynamics 365 Sales (Dataverse).

The API authenticates using Azure Entra ID (OAuth2 Client Credentials) through an Application User without using a CRM username or password.

---

## Technologies

- .NET 8
- ASP.NET Core Web API
- Microsoft Dataverse SDK
- Microsoft Dynamics 365 Sales
- Azure Entra ID (App Registration)
- Swagger

---

## Authentication

The project uses OAuth2 Client Credentials authentication.

To enable this:

1. Created an Azure App Registration.
2. Generated a Client Secret.
3. Created an Application User in Dynamics 365.
4. Assigned the Application User the System Administrator security role (development environment).
5. Stored the authentication details using .NET User Secrets.

No credentials are hardcoded in the project.

---

## Configuration

The following values are required:

- Dataverse URL
- Tenant ID
- Client ID
- Client Secret

These values are stored in User Secrets.

---

## Project Structure

```
Controllers/
    LeadsController.cs

Services/
    DataverseLeadService.cs
    ILeadService.cs

Models/
    LeadRequest.cs
    LeadResponse.cs

Configuration/
    DataverseOptions.cs

Program.cs
```

- **Controller** receives the HTTP request.
- **Service** contains the business logic.
- **Dataverse Service** connects to Dynamics 365 and creates the Lead.
- **Configuration** stores Dataverse settings.

---

## Validation

The API performs server-side validation before communicating with Dynamics 365. Invalid requests return HTTP 400 and are rejected without creating or attempting to create a Lead in Dataverse.

## Design Decisions

- OAuth2 Client Credentials were used because this API communicates with Dynamics 365 without user interaction.
- Sensitive information is stored using User Secrets instead of hardcoding it.
- The project separates controllers from business logic using a service layer.
- Swagger is included for testing the API.

---

## Source Control

The project is managed using Git and GitHub.

Sensitive files such as User Secrets are not included in the repository.
