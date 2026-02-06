# Configuration Guide

## Local Development Setup

The secrets have been removed from the repository for security. To run the application locally:

1. Copy the example configuration file:
   ```bash
   cp src/WebUI/appsettings.Local.json.example src/WebUI/appsettings.Local.json
   ```

2. Edit `src/WebUI/appsettings.Local.json` and fill in your actual credentials:
   - Database connection string (SQL Server password)
   - Azure Storage connection string
   - SMTP settings (email and password)

3. The `appsettings.Local.json` file is gitignored and will not be committed.

## Configuration Files

- `appsettings.json` - Base configuration with no secrets (checked into git)
- `appsettings.Development.json` - Development-specific settings (checked into git)
- `appsettings.Production.json` - Production template with empty secrets (checked into git)
- `appsettings.Local.json` - Your local secrets (gitignored, not checked into git)

## Production Deployment

For production, set the connection strings and secrets through:
- Azure App Service Configuration / Application Settings
- Environment variables
- Azure Key Vault (recommended)

Never commit production secrets to the repository.
