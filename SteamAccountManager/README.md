# Steam Account Management System

This repository contains a Windows 10/11 WinForms-based Steam Account Management System with Server and Client applications, a shared Common library (SQLite, AES-256, networking, Gmail IMAP), and an installer project scaffold.

## Projects
- `SteamManager.Common`: Shared utilities: AES-256 encryption, SQLite data access, models, TCP helpers, Gmail IMAP, logging and configuration.
- `SteamManager.Server`: WinForms server UI for accounts CRUD, client assignment, monitoring.
- `SteamManager.Client`: WinForms client UI for auto/manual Steam login and settings.
- `installer` (pending): WiX/ Inno Setup installer to deploy client or server.

## Build
Open `SteamAccountManager.sln` in Visual Studio 2022 (Windows), restore NuGet packages, build in Release x64.

## Runtime
- Windows 10/11 x64
- .NET 8 Desktop Runtime

## Configuration
Configs are stored under `%AppData%/SteamManager.*` per app. Sensitive config values are protected via DPAPI.

## Security
- AES-256 encryption with PBKDF2-derived keys and HMAC for integrity.
- SQLite database encrypted using SQLCipher via `SQLitePCLRaw.bundle_e_sqlcipher`.

## Installer
A single Setup.exe offering Client or Server installation will be provided via WiX/ Inno Setup (TBD).

## Notes
This is a scaffold with core implementations. Complete UI wiring for CRUD, TCP server/client runtime, and installer authoring will be finalized next.