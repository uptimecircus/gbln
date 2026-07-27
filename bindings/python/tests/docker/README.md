# GBLN Python Bindings - Docker Platform Tests

**Ticket:** #100  
**Status:** Required for ticket completion  
**Policy:** Mandatory per `docs/builds/BINDING_BUILDS.md`

---

## Overview

This directory contains the **mandatory Docker-based platform test infrastructure** for Python bindings.

**All 7 platforms must pass before Ticket #100 can be completed.**

---

## Platforms

| Platform | Dockerfile | Status |
|----------|------------|--------|
| FreeBSD x86_64 | `Dockerfile.freebsd-x64` | Required |
| FreeBSD ARM64 | `Dockerfile.freebsd-arm64` | Required |
| Linux x86_64 | `Dockerfile.linux-x64` | Required |
| Linux ARM64 | `Dockerfile.linux-arm64` | Required |
| Windows x86_64 | `Dockerfile.windows-x64` | Required |
| Android ARM64 | `Dockerfile.android-arm64` | Required |
| Android x86_64 | `Dockerfile.android-x64` | Required |

**Total:** 7 platforms  
**Required:** All must pass

---

## Prerequisites

### 1. Build C FFI for all platforms

```bash
cd ../../../core/ffi
./build-docker.sh
```

This builds `libgbln.so` / `gbln.dll` for all platforms using Docker.

**Verify artifacts exist:**
```bash
ls -lh target/*/release/libgbln.*
```

### 2. Docker installed

```bash
docker --version
```

---

## Running Tests

### Test All Platforms

```bash
./test-all-platforms.sh
```

This will:
1. Build Docker image for each platform
2. Run Python tests inside container
3. Report pass/fail for each platform
4. Exit with error if any platform fails

### Test Single Platform

```bash
# Build image
docker build -f Dockerfile.linux-x64 -t gbln-python:linux-x64 ../../..

# Run tests
docker run --rm gbln-python:linux-x64
```

---

## What Each Dockerfile Does

1. **Starts from base image** (Python 3.11 on Linux, FreeBSD, Windows, Android)
2. **Copies platform-specific libgbln** from `core/ffi/target/{triple}/release/`
3. **Copies Python bindings** from `bindings/python/`
4. **Runs tests** (`test_quick.py` and `test_comprehensive.py`)
5. **Reports results** (✓ or ✗)

---

## Success Criteria

**For Ticket #100 to be complete:**

```bash
./test-all-platforms.sh
# Must output:
# ✓ ALL PLATFORMS PASSED (7/7)
# Ticket #100 platform testing: COMPLETE
```

**Any failures → Ticket incomplete**

---

## Debugging Failed Tests

### View build logs

```bash
docker build -f Dockerfile.linux-x64 -t gbln-python:linux-x64 ../../.. 2>&1 | tee build.log
```

### Interactive debugging

```bash
# Build image
docker build -f Dockerfile.linux-x64 -t gbln-python:linux-x64 ../../..

# Run interactively
docker run --rm -it gbln-python:linux-x64 /bin/bash

# Inside container:
python3 test_quick.py
python3 test_comprehensive.py
```

### Check library loading

```bash
docker run --rm gbln-python:linux-x64 sh -c "python3 -c 'import sys; sys.path.insert(0, \"src\"); from gbln import ffi; print(ffi._lib)'"
```

---

## Notes

### macOS / iOS

macOS and iOS are not included because:
- Docker on macOS cannot run native macOS containers
- iOS requires Xcode simulator or physical device

These platforms are tested via:
- macOS: Native build on developer machine (pragmatic exception)
- iOS: Future - requires different infrastructure

### Windows Containers

Windows containers require:
- Docker Desktop with Windows containers enabled
- Windows Server Core base image
- Larger image sizes (~5GB vs ~500MB for Linux)

### Android (Termux)

Android tests run in Termux environment:
- Full Linux userland on Android
- Python available via pkg
- Library paths specific to Termux

---

## CI/CD Integration

This infrastructure is designed for GitHub Actions:

```yaml
# .github/workflows/test-python.yml
name: Test Python Bindings

on: [push, pull_request]

jobs:
  test-platforms:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      
      - name: Build C FFI
        run: cd core/ffi && ./build-docker.sh
      
      - name: Test Python Bindings
        run: cd bindings/python/tests/docker && ./test-all-platforms.sh
```

---

## Reference

- **Build System Docs:** `docs/builds/BUILD_SYSTEM.md`
- **Binding Build Guide:** `docs/builds/BINDING_BUILDS.md`
- **Ticket #100:** `.claude/tickets/100-gbln-bindings-python.md`

---

**END OF DOCUMENT**
