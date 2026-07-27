#!/usr/bin/env bash
# GBLN CLI Installer
# Supports: Linux (x64, ARM64), FreeBSD (x64, ARM64), macOS (ARM64)
#
# Usage:
#   curl -fsSL https://raw.githubusercontent.com/ProVivianVossNet/gbln/main/start/install.sh | bash
#   wget -qO- https://raw.githubusercontent.com/ProVivianVossNet/gbln/main/start/install.sh | bash

set -e

# Colors
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Configuration
REPO="ProVivianVossNet/gbln"
INSTALL_DIR="${GBLN_INSTALL_DIR:-$HOME/.local/bin}"
VERSION="${GBLN_VERSION:-latest}"

# Helper functions
info() {
    echo -e "${BLUE}==>${NC} $1"
}

success() {
    echo -e "${GREEN}✓${NC} $1"
}

error() {
    echo -e "${RED}✗ Error:${NC} $1" >&2
    exit 1
}

warn() {
    echo -e "${YELLOW}⚠${NC} $1"
}

# Detect OS and Architecture
detect_platform() {
    local os arch

    # Detect OS
    case "$(uname -s)" in
        Linux*)     os="linux" ;;
        Darwin*)    os="macos" ;;
        FreeBSD*)   os="freebsd" ;;
        *)          error "Unsupported OS: $(uname -s)" ;;
    esac

    # Detect Architecture
    case "$(uname -m)" in
        x86_64)     arch="x64" ;;
        aarch64)    arch="arm64" ;;
        arm64)      arch="arm64" ;;
        *)          error "Unsupported architecture: $(uname -m)" ;;
    esac

    # Platform-specific validation
    if [[ "$os" == "macos" && "$arch" != "arm64" ]]; then
        error "macOS x64 is not supported. Apple Silicon (ARM64) only."
    fi

    echo "${os}-${arch}"
}

# Get latest release version from GitHub
get_latest_version() {
    info "Fetching latest version from GitHub..."

    if command -v curl &> /dev/null; then
        version=$(curl -fsSL "https://api.github.com/repos/${REPO}/releases/latest" | grep '"tag_name"' | sed -E 's/.*"v?([^"]+)".*/\1/')
    elif command -v wget &> /dev/null; then
        version=$(wget -qO- "https://api.github.com/repos/${REPO}/releases/latest" | grep '"tag_name"' | sed -E 's/.*"v?([^"]+)".*/\1/')
    else
        error "Neither curl nor wget found. Please install one of them."
    fi

    if [[ -z "$version" ]]; then
        error "Failed to fetch latest version"
    fi

    echo "$version"
}

# Download and install
install_gbln() {
    local platform="$1"
    local version="$2"
    local archive_name="gbln-cli-${version}-${platform}.tar.gz"
    local download_url="https://github.com/${REPO}/releases/download/v${version}/${archive_name}"
    local tmp_dir=$(mktemp -d)

    info "Detected platform: ${platform}"
    info "Installing GBLN CLI v${version}..."

    # Download
    info "Downloading from ${download_url}..."
    if command -v curl &> /dev/null; then
        curl -fsSL "$download_url" -o "${tmp_dir}/${archive_name}" || error "Download failed"
    elif command -v wget &> /dev/null; then
        wget -qO "${tmp_dir}/${archive_name}" "$download_url" || error "Download failed"
    fi

    # Extract
    info "Extracting archive..."
    tar -xzf "${tmp_dir}/${archive_name}" -C "${tmp_dir}" || error "Extraction failed"

    # Install
    info "Installing to ${INSTALL_DIR}..."
    mkdir -p "$INSTALL_DIR"

    if [[ -f "${tmp_dir}/gbln" ]]; then
        mv "${tmp_dir}/gbln" "${INSTALL_DIR}/gbln"
        chmod +x "${INSTALL_DIR}/gbln"
    else
        error "Binary not found in archive"
    fi

    # Cleanup
    rm -rf "$tmp_dir"

    success "GBLN CLI v${version} installed successfully!"
}

# Check if already installed
check_existing() {
    if command -v gbln &> /dev/null; then
        local current_version=$(gbln --version 2>/dev/null | grep -oE '[0-9]+\.[0-9]+\.[0-9]+' || echo "unknown")
        warn "GBLN CLI is already installed (version: ${current_version})"
        echo -n "Do you want to reinstall? [y/N] "
        read -r response
        if [[ ! "$response" =~ ^[Yy]$ ]]; then
            info "Installation cancelled"
            exit 0
        fi
    fi
}

# Add to PATH if needed
update_path() {
    if [[ ":$PATH:" != *":$INSTALL_DIR:"* ]]; then
        warn "$INSTALL_DIR is not in your PATH"

        local shell_rc=""
        case "$SHELL" in
            */bash)
                shell_rc="$HOME/.bashrc"
                [[ -f "$HOME/.bash_profile" ]] && shell_rc="$HOME/.bash_profile"
                ;;
            */zsh)
                shell_rc="$HOME/.zshrc"
                ;;
            */fish)
                shell_rc="$HOME/.config/fish/config.fish"
                ;;
        esac

        if [[ -n "$shell_rc" ]]; then
            info "Add this to your $shell_rc:"
            echo ""
            echo "    export PATH=\"\$PATH:$INSTALL_DIR\""
            echo ""
        else
            info "Add $INSTALL_DIR to your PATH manually"
        fi
    fi
}

# Verify installation
verify_installation() {
    info "Verifying installation..."

    if "${INSTALL_DIR}/gbln" --version &> /dev/null; then
        local installed_version=$("${INSTALL_DIR}/gbln" --version | grep -oE '[0-9]+\.[0-9]+\.[0-9]+')
        success "Installation verified! (v${installed_version})"
        echo ""
        info "Quick start:"
        echo "  gbln --help              # Show all commands"
        echo "  gbln parse file.gbln     # Validate a GBLN file"
        echo "  gbln format file.gbln    # Format a GBLN file"
        echo "  gbln write file.gbln     # Generate optimized I/O format"
        echo ""
    else
        error "Installation verification failed"
    fi
}

# Main
main() {
    echo ""
    info "GBLN CLI Installer"
    echo ""

    # Check for existing installation
    check_existing

    # Detect platform
    platform=$(detect_platform)

    # Get version
    if [[ "$VERSION" == "latest" ]]; then
        VERSION=$(get_latest_version)
    fi

    # Install
    install_gbln "$platform" "$VERSION"

    # Update PATH
    update_path

    # Verify
    verify_installation

    success "Done! 🦇"
    echo ""
}

main "$@"
