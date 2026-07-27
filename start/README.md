# GBLN Installer

Quick installation script for the GBLN CLI.

## Usage

**Linux / macOS / FreeBSD:**
```bash
curl -fsSL https://raw.githubusercontent.com/gbln-org/start/main/install.sh | bash
```

**Alternative with wget:**
```bash
wget -qO- https://raw.githubusercontent.com/gbln-org/start/main/install.sh | bash
```

## What it does

- ✅ Auto-detects your platform (Linux/FreeBSD/macOS x64/ARM64)
- ✅ Downloads latest GBLN CLI from GitHub releases
- ✅ Installs to `~/.local/bin`
- ✅ Shows PATH configuration instructions
- ✅ Verifies installation

## Supported Platforms

- Linux x64
- Linux ARM64
- FreeBSD x64
- FreeBSD ARM64
- macOS ARM64 (Apple Silicon)

## Windows

Use PowerShell:
```powershell
irm https://raw.githubusercontent.com/gbln-org/start/main/install.ps1 | iex
```

## Manual Installation

See [gbln-cli](https://github.com/gbln-org/gbln-cli) for manual installation instructions.

## About GBLN

GBLN (Goblin Bounded Lean Notation) is the first type-safe LLM-native data format.

- **Website**: [gbln.dev](https://gbln.dev) (coming soon)
- **Specification**: [github.com/gbln-org/gbln](https://github.com/gbln-org/gbln)
- **CLI Tools**: [github.com/gbln-org/gbln-cli](https://github.com/gbln-org/gbln-cli)

## License

Apache License 2.0
