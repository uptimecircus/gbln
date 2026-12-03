#!/bin/sh
# Copyright 2026 Vivian Voss. Licensed under the Apache License, Version 2.0.
# SPDX-License-Identifier: Apache-2.0
#
# Build libgbln for all 8 platforms on one macOS ARM64 machine, without
# Docker, and place the libraries in libs/. All eight come from the same
# commit, with a clean working tree (docs/builds/BUILD_SYSTEM.md); the script
# stops at the first failure and replaces nothing then.
#
# Needs, installed locally:
#   rustup targets  x86_64-unknown-linux-gnu aarch64-unknown-linux-gnu
#                   x86_64-unknown-freebsd x86_64-pc-windows-gnu
#                   aarch64-linux-android x86_64-linux-android
#   nightly         with rust-src (aarch64-unknown-freebsd is tier 3: -Zbuild-std)
#   zig, cargo-zigbuild               (Linux, FreeBSD, Windows)
#   Android NDK at $ANDROID_NDK_HOME  (brew install --cask android-ndk)
set -eu

# One commit, eight libraries: refuse a working tree with changes
if ! git diff --quiet HEAD -- . ':(exclude)libs'; then
    echo "build-local.sh: commit or stash your changes first" >&2
    exit 1
fi

NDK=${ANDROID_NDK_HOME:-/opt/homebrew/share/android-ndk}
NDK_BIN=$NDK/toolchains/llvm/prebuilt/darwin-x86_64/bin
ANDROID_API=21
TARGET_DIR=$(cargo metadata --format-version 1 --no-deps | sed -n 's/.*"target_directory":"\([^"]*\)".*/\1/p')

# liblzma (via xz2) needs <sys/time.h> spelt out for FreeBSD under zig
export CFLAGS_x86_64_unknown_freebsd="-include sys/time.h"
export CFLAGS_aarch64_unknown_freebsd="-include sys/time.h"

cargo build --release --target aarch64-apple-darwin
for t in x86_64-unknown-linux-gnu aarch64-unknown-linux-gnu x86_64-unknown-freebsd x86_64-pc-windows-gnu; do
    cargo zigbuild --release --target "$t"
done
cargo +nightly zigbuild --release -Zbuild-std=std,panic_abort --target aarch64-unknown-freebsd
for arch in aarch64 x86_64; do
    t=$arch-linux-android
    v=$(echo "$t" | tr '-' '_')
    V=$(echo "$v" | tr 'a-z' 'A-Z')
    env "CC_$v=$NDK_BIN/${t}${ANDROID_API}-clang" "AR_$v=$NDK_BIN/llvm-ar" \
        "CARGO_TARGET_${V}_LINKER=$NDK_BIN/${t}${ANDROID_API}-clang" \
        cargo build --release --target "$t"
done

place() { mkdir -p "libs/$2" && cp "$TARGET_DIR/$1/release/$3" "libs/$2/$3"; }
place aarch64-apple-darwin      macos-arm64   libgbln.dylib
place x86_64-unknown-linux-gnu  linux-x64     libgbln.so
place aarch64-unknown-linux-gnu linux-arm64   libgbln.so
place x86_64-unknown-freebsd    freebsd-x64   libgbln.so
place aarch64-unknown-freebsd   freebsd-arm64 libgbln.so
place x86_64-pc-windows-gnu     windows-x64   gbln.dll
place aarch64-linux-android     android-arm64 libgbln.so
place x86_64-linux-android      android-x64   libgbln.so
echo "8 libraries from $(git rev-parse --short HEAD) placed in libs/"
