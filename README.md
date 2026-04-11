# [Terminal QR Code Generator](https://philipwalsh.github.io/terminal-qr/)

[![CI](https://github.com/Philip-Walsh/terminal-qr/actions/workflows/ci.yml/badge.svg)](https://github.com/Philip-Walsh/terminal-qr/actions/workflows/ci.yml)
[![Docker](https://github.com/Philip-Walsh/terminal-qr/actions/workflows/docker.yml/badge.svg)](https://github.com/Philip-Walsh/terminal-qr/actions/workflows/docker.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

A fast, dependency-free CLI tool that renders QR codes directly in your terminal using Unicode block characters.

```
        ██████████████  ████      ██    ██  ████  ██████    ██████████████
        ██          ██  ██      ██    ██████  ██  ██  ████  ██          ██
        ██  ██████  ██  ████    ██████████      ██          ██  ██████  ██
        ██  ██████  ██  ██    ████    ██  ██        ████    ██  ██████  ██
        ██  ██████  ██  ██  ████  ██      ██        ████    ██  ██████  ██
        ██          ██    ██  ██████████  ██          ████  ██          ██
        ██████████████  ██  ██  ██  ██  ██  ██  ██  ██  ██  ██████████████
                        ██    ████    ██  ████  ████  ████
          ████  ██  ████  ██  ██    ██  ████  ██████████    ██  ██████████
        ██    ██████      ██      ████  ██      ██      ████████      ████
          ██████    ████    ████████    ████    ████    ██    ██    ██  ██
        ████  ████    ██    ██  ██    ██      ██  ██  ██  ██    ██    ██
          ██  ██  ████    ██  ████████████      ████  ████  ██    ██    ██
        ██  ██                  ██  ██████    ██        ██████      ██  ██
        ██    ████  ██      ██████████  ████    ████    ████  ██  ████████
          ██  ██  ██        ████  ██    ██  ██    ██        ████      ██
            ██    ████        ██  ██  ████        ██    ██████    ████
                        ██    ██      ████  ████████    ████████        ██
        ████  ██████████  ██  ████      ██████      ██  ████        ██████
          ██      ██          ████    ██  ████  ██████████  ██████
          ██      ██████  ████  ██  ████  ██████  ██      ██████  ██
              ██  ██          ████  ██  ████    ████    ██  ██        ████
        ██  ██    ████████  ██████████████  ██    ████    ████  ████  ████
          ██████  ██        ██  ██  ██████  ████  ████████  ██  ██      ██
        ██      ██████████          ████    ██  ████    ██████████
                        ████        ██████████          ██      ████  ████
        ██████████████  ████  ██████████  ██          ████  ██  ██  ██████
        ██          ██    ██      ████  ██  ████████    ██      ██    ██
        ██  ██████  ██  ██  ████        ████  ██  ████  ████████████  ██
        ██  ██████  ██    ██████  ██  ████  ██  ██              ████  ████
        ██  ██████  ██  ██    ████    ████        ██            ██████  ██
        ██          ██  ██  ████  ██    ██████████████████      ██    ██
        ██████████████            ██  ██  ██  ██████  ████  ██  ██    ████
```

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download) (for building from source)
- **or** Docker (for running pre-built image)

## Usage

### Option A — Run with Docker (recommended)

```bash
docker pull ghcr.io/philip-walsh/terminal-qr:main

docker run --rm ghcr.io/philip-walsh/terminal-qr:main "https://github.com"


```

### Option B — Build from source

```bash
git clone https://github.com/Philip-Walsh/terminal-qr.git
cd terminal-qr

dotnet run --project TerminalQr/TerminalQr.csproj -- "https://github.com"
```

### Option C — Publish a self-contained binary

```bash
dotnet publish TerminalQr/TerminalQr.csproj \
  --configuration Release \
  --runtime linux-x64 \
  --self-contained false \
  --output ./publish

./publish/TerminalQr "https://example.com"
```

## Running Tests

```bash
dotnet test terminal-qr.sln --configuration Release
```

## Docker Tags

| Tag           | Description                  |
| ------------- | ---------------------------- |
| `main`        | Latest commit on main branch |
| `v1.0.0`      | Specific release             |
| `1.0`         | Latest patch of v1.0         |
| `sha-abc1234` | Exact commit SHA             |

## CI/CD

| Workflow     | Trigger                        | What it does                            |
| ------------ | ------------------------------ | --------------------------------------- |
| `ci.yml`     | Push / PR to `main`            | Restore → Build → Test → Upload results |
| `docker.yml` | Push to `main` or `v*.*.*` tag | Build & push Docker image to GHCR       |

The Docker workflow uses only the built-in `GITHUB_TOKEN` — **no extra secrets are needed**.

To publish a release:

```bash
git tag v1.0.0
git push origin v1.0.0
```

## Project Structure

```
terminal-qr/
├── .github/workflows/
│   ├── ci.yml          # Test & build on every push/PR
│   └── docker.yml      # Publish Docker image to GHCR
├── TerminalQr/
│   ├── Program.cs
│   ├── Services/
│   │   └── QrService.cs
│   ├── Rendering/
│   │   └── ConsoleRenderer.cs
│   └── TerminalQr.Tests/
│       ├── QrServiceTests.cs
│       └── ConsoleRendererTests.cs
├── Dockerfile
├── .dockerignore
├── .editorconfig
├── global.json
└── terminal-qr.sln
```
