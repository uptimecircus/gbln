// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

/**
 * @file ffi_tests.cpp
 * @brief FFI Tests for GBLN C++ Binding (BETA v0.9.0 Certification #900)
 * 
 * This template covers 4 tests:
 * - Library loading (1): Verify C library loads correctly
 * - FFI calls (2): Direct calls to C functions
 * - Error handling (1): FFI errors and exceptions
 * 
 * C++ binding directly links to C library (libgbln.so/dylib/dll).
 * 
 * Based on C++ FFI patterns for direct C library linking.
 */

#include <gbln/gbln.hpp>
#include <catch2/catch_test_macros.hpp>

using namespace gbln;

// ========================================
// Library Loading Test (1 test)
// ========================================

TEST_CASE("Load C library successfully", "[ffi][loading]") {
    // The library should already be loaded when gbln namespace is used
    // This test verifies it loaded successfully by calling a function
    
    auto result = parse("test<i32>(42)");
    REQUIRE(result.is_int());
    REQUIRE(result.as_int() == 42);
}

// ========================================
// FFI Calls Tests (2 tests)
// ========================================

TEST_CASE("FFI call: Parse via C library", "[ffi][parse]") {
    const std::string gbln = R"(user{
        id<u32>(12345)
        name<s64>(Alice)
    })";
    
    // This call goes through C++ wrapper to C FFI
    auto result = parse(gbln);
    
    REQUIRE(result.is_object());
    auto& dict = result.as_object();
    REQUIRE(dict["id"].as_int() == 12345);
    REQUIRE(dict["name"].as_string() == "Alice");
}

TEST_CASE("FFI call: Serialise via C library", "[ffi][serialise]") {
    Value user = Value{
        std::map<std::string, Value>{
            {"id", Value(12345)},
            {"name", Value("Alice")}
        }
    };
    
    // Serialise via C FFI
    std::string gbln = to_string(user);
    
    REQUIRE_FALSE(gbln.empty());
    REQUIRE(gbln.find("id") != std::string::npos);
    REQUIRE(gbln.find("12345") != std::string::npos);
    REQUIRE(gbln.find("Alice") != std::string::npos);
}

// ========================================
// Error Handling Test (1 test)
// ========================================

TEST_CASE("FFI error handling", "[ffi][errors]") {
    // Test that FFI errors are properly caught and converted to C++ exceptions
    
    // Invalid GBLN should throw exception from C library
    REQUIRE_THROWS_AS(parse("invalid{syntax"), ParseError);
    
    // Malformed type hint
    REQUIRE_THROWS_AS(parse("value<invalid>(42)"), ParseError);
    
    // Out of range value
    REQUIRE_THROWS_AS(parse("value<i8>(999)"), ParseError); // 999 exceeds i8 range
}
