# Changelog

Versions follow [Semantic Versioning](https://semver.org).

## 1.0.0, December 2026

Rebranded to **Purrlix**, upgraded dependencies, and expanded CI test & release packaging.

- Full rebrand to Purrlix (`Purrlix.exe`, `PurrlixCore.exe`, `PurrlixSpatial.exe`, `PurrlixSettings.exe`, `purrlix-cli.exe`), including Purrlix wake-word support alongside Jarvis.
- Replaced third-party eye shaders with Purrlix's native Deep Focus cyan/gold optical design across the spatial shell and UI, making the codebase 100% MIT-licensed.
- Upgraded NuGet packages (`Microsoft.Data.Sqlite`, `System.Security.Cryptography.ProtectedData`, `QRCoder`, `Microsoft.NET.Test.Sdk`, `xunit`) and GitHub Actions workflow (`build`, `test`, and `Purrlix-Setup-1.0.0.exe` packaging).

## 0.9.0, December 2026

First public version.

- Talk or type in English, Hindi and Hinglish, with an optional wake word.
- Day planning, reminders, memory, research with sources, and visual explanations.
- Opens apps and files, controls media, and presses buttons in other windows, under a permission system with a full record and an emergency stop.
- Choice of AI: Gemini, OpenAI, Anthropic, OpenRouter, Groq, any OpenAI-format server, or an offline model.
- Offline voice, hearing and AI models, downloaded inside the app and checked before use.
- Installer for Windows 11 and Windows 10 (version 2004 or newer). Not yet tested on a real Windows 10 PC.
