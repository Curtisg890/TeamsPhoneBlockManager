# Microsoft Teams Phone Block Manager

[![License](https://img.shields.io/github/license/Curtisg890/TeamsPhoneBlockManager)](LICENSE)
[![Stars](https://img.shields.io/github/stars/Curtisg890/TeamsPhoneBlockManager)](https://github.com/Curtisg890/TeamsPhoneBlockManager/stargazers)
[![Issues](https://img.shields.io/github/issues/Curtisg890/TeamsPhoneBlockManager)](https://github.com/Curtisg890/TeamsPhoneBlockManager/issues)

A web-based administration tool for managing Microsoft Teams tenant-wide blocked phone numbers.

> This project is not affiliated with, endorsed by, or supported by Microsoft.

## Features

- View blocked numbers
- Search blocked numbers
- Add blocked numbers
- Delete blocked numbers
- Teams PowerShell integration
- Certificate-based authentication
- IIS deployment support
- Web-based configuration page

## Screenshots

### Block List

<img src="docs/screenshots/block-list.png">

### Settings

<img src="docs/screenshots/settings-page.png">

## Installation

Full installation documentation is available in the Wiki:

- https://github.com/Curtisg890/TeamsPhoneBlockManager/wiki/Installation-Guide
- https://github.com/Curtisg890/TeamsPhoneBlockManager/wiki/Troubleshooting
- https://github.com/Curtisg890/TeamsPhoneBlockManager/wiki/FAQ

## Requirements

- Microsoft Teams Phone
- PowerShell 7
- MicrosoftTeams PowerShell Module
- .NET 10 (ASP.NET Core Hosting Bundle)
- IIS with Windows Authentication

## Access control

Only members of one Windows group can use the site, and it will not start until that group is set.

1. In IIS, enable **Windows Authentication** for the site and disable **Anonymous Authentication**.
2. Create `appsettings.Production.json` in the published folder:

   ```json
   {
     "Authorization": {
       "AdminGroup": "DOMAIN\\GroupName"
     }
   }
   ```

## License

Licensed under the MIT License.
