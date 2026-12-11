# Authenticatr

Authenticatr is a two-factor authentication server for Windows. Originally released as a commercial application in the mid-2010s the software is no longer being sold commercially so we have taken the decision to release both the application and source code under an open-source license.

[![License](https://img.shields.io/badge/license-Apache%20License%202.0-blue)](https://www.apache.org/licenses/LICENSE-2.0.txt)



## Table of contents

* [Introduction](#introduction)
* [Installation](#installation)
* [Quick start](#quick-start)
* [Usage](#usage)
* [Known issues and limitations](#known-issues-and-limitations)
* [Getting help](#getting-help)
* [Contributing](#contributing)
* [License](#license)
* [Acknowledgments](#acknowledgments)


## Introduction

Authenticatr provides two-factor authentication support for Windows, for any client that supports the RADIUS authentication protocol. This includes most firewall remote access clients, VPN software and other network access devices. Authenticatr supports the industry standard Time-Based One-Time Password (TOTP) as used by Google, Microsoft, Cisco and other major vendors.

Authenticatr requires the Microsoft.NET Framework 4.8 and can run on any modern supported Windows operating system including Windows Server 2019, 2022 and 2025, or Windows 11 . Older versions of Windows may work but would be on an "as-is" basis.


## Installation

To get started with Authenticatr, simply download and run the Authenticatr.Installer MSI installation package from the GitHub Releases for this project. Please note that Authenticatr will require admin privileges to install, if you are running as a standard user it will prompt for an admin username/password during the installation process.

## Using the Source Code

Authenticatr is split into four different projects:

 - Authenticatr.Core contains the core dependencies for the Authenticatr service and admin application
 - Authenticatr.Service is the Windows Service which provides the basic TOTP functionality
 - Authenticatr.Admin is a simple Windows Forms application that allows basic administration of Authenticatr
 - Authenticatr.Installer is a WiX installer which installs all of the above on an end-user computer

### Getting Started

Clone or otherwise download the Authenticatr repository on your computer. Then open the Authenticatr.sln file in Visual Studio . Ensure that all four projects have loaded. 

Please note that in order to properly load the Authenticatr.Installer project you will need WiX 5 installed and integrated into your Visual Studio IDE. This can be done by installing the HeatWave extension for Visual Studio.

Once you have confirmed all four projects are visible in the solution window, you can build the solution.


## Quick start

Authenticatr will install as a Windows Service which will start automatically with your computer. Additionally an Authenticatr.Admin application will be installed which can be used to manage Authenticatr.

Once installation is complete, run the Authenticatr.Admin application and use the *Add User* button to add your first user. This will guide you through the process of entering a username, creating a PIN for the user and either importing an existing hardware token or (more commonly) providing a QR Code that can be scanned by any authentication software that supports TOTP (such as Google Authenticator, Microsoft Authenticator, Duo or similar apps).

For further help, please refer to the User Guide in the Docs folder in this repository. Please note that the User Guide was originally written when Authenticatr was a commercially released product. We have amended the User Guide to remove sections relating to commercial support and licensing, but some references may remain.


## Known issues and limitations

Authenticatr includes a simple web API which was included as a proof of concept. As a result this only supports calls over http and cannot use secure protocols such as https.

Although Authenticatr has been patched to support CVE-2024-3596 (known as Blast-RADIUS) this has not been fully tested.

Originally Authenticatr had a built in licensing system based on the number of purchased users. We have amended the source code to automatically assign a 99 year license for up to 9999 users on first run. However references to license and user counts will remain visible in the application.


## Getting help

The Authenticatr application and source code are provided "as-is" and with no warranty or guaranteed support whatsoever. However if you discover a bug or have a problem, please raise an issue within GitHub and we will do our best to provide what assistance we can.

## Security

Please see SECURITY.md for details of how to report any security issues, bug reports or other related issues. Please note that we do not currently operate a bug bounty scheme.


## Contributing

We accept contributions, please fork the repository, make your change(s) and then submit a Pull Request.

For larger issues or changes we would suggest you open an Issue first so we can discuss the details of your proposed changes.


## License

Authenticatr is copyright &copy; 2026 Andrew Dancy trading as Lothian Productions.

Licensed under the Apache License, Version 2.0 (the "License"); you may not use this file except in compliance with the License.

You may obtain a copy of the License at

       http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software distributed under the License is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.

See the License for the specific language governing permissions and limitations under the License.


## Acknowledgments

The following individuals or companies have contributed to the development of Authenticatr over the years:

* [Reincubate](https://reincubate.com)
* [Lovetts Solicitors](https://lovetts.co.uk)

