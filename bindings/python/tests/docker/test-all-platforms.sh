#!/usr/bin/env bash
# Test Python bindings on ALL platforms via Docker
# This is the MANDATORY test method per docs/builds/BINDING_BUILDS.md

set -euo pipefail

cd "$(dirname "$0")"

PLATFORMS=(
    "freebsd-x64"
    "freebsd-arm64"
    "linux-x64"
    "linux-arm64"
    "windows-x64"
    "android-arm64"
    "android-x64"
)

echo "GBLN Python Bindings - Platform Test Suite"
echo "==========================================="
echo "⚠️  MANDATORY: All platforms must pass"
echo ""

FAILED=()

for platform in "${PLATFORMS[@]}"; do
    echo ""
    echo "Testing: $platform"
    echo "-------------------"

    if docker build -f "Dockerfile.$platform" -t "gbln-python:$platform" ../../../.. && \
       docker run --rm "gbln-python:$platform"; then
        echo "✓ $platform: PASSED"
    else
        echo "✗ $platform: FAILED"
        FAILED+=("$platform")
    fi
done

echo ""
echo "========================================="
if [ ${#FAILED[@]} -eq 0 ]; then
    echo "✓ ALL PLATFORMS PASSED (${#PLATFORMS[@]}/${#PLATFORMS[@]})"
    echo "Ticket #100 platform testing: COMPLETE"
    exit 0
else
    echo "✗ FAILURES: ${#FAILED[@]}/${#PLATFORMS[@]}"
    for platform in "${FAILED[@]}"; do
        echo "  - $platform"
    done
    echo ""
    echo "Ticket #100 platform testing: INCOMPLETE"
    exit 1
fi
