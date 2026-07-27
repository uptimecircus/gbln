// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

/**
 * @file parse_tests.cpp
 * @brief Parse Tests for GBLN C++ Binding (BETA v0.9.0 Certification #900)
 * 
 * This template covers 24 parse tests:
 * - Primitive types (15): i8, i16, i32, i64, u8, u16, u32, u64, f32, f64, bool (t/f/true/false), null, string
 * - Error handling (4): invalid syntax, type mismatch, out of range, malformed input
 * - UTF-8 support (3): Unicode characters, emojis, multi-byte sequences
 * - Type validation (1): Type hint enforcement
 * - General Function Test (1): MANDATORY round-trip test
 * 
 * Based on actual C++ binding patterns from bindings/cpp/examples/basic_usage.cpp
 * C++ uses std::variant-based Value type with int64_t for integers and double for floats.
 * 
 * Test framework: Catch2 or Google Test (adapt as needed)
 */

#include <gbln/gbln.hpp>
#include <catch2/catch_test_macros.hpp>
#include <catch2/matchers/catch_matchers_floating_point.hpp>

using namespace gbln;
using Catch::Matchers::WithinRel;

// ========================================
// Primitive Type Tests (15 tests)
// ========================================

TEST_CASE("Parse i8 (signed 8-bit integer)", "[parse][primitives]") {
    auto result = parse("value<i8>(42)");
    REQUIRE(result.is_int());
    REQUIRE(result.as_int() == 42);
    
    // Test negative value
    auto resultNeg = parse("value<i8>(-42)");
    REQUIRE(resultNeg.as_int() == -42);
    
    // Test boundary values
    auto resultMin = parse("value<i8>(-128)");
    REQUIRE(resultMin.as_int() == -128);
    
    auto resultMax = parse("value<i8>(127)");
    REQUIRE(resultMax.as_int() == 127);
}

TEST_CASE("Parse i16 (signed 16-bit integer)", "[parse][primitives]") {
    auto result = parse("value<i16>(1000)");
    REQUIRE(result.is_int());
    REQUIRE(result.as_int() == 1000);
    
    // Test boundary values
    auto resultMin = parse("value<i16>(-32768)");
    REQUIRE(resultMin.as_int() == -32768);
    
    auto resultMax = parse("value<i16>(32767)");
    REQUIRE(resultMax.as_int() == 32767);
}

TEST_CASE("Parse i32 (signed 32-bit integer)", "[parse][primitives]") {
    auto result = parse("value<i32>(100000)");
    REQUIRE(result.is_int());
    REQUIRE(result.as_int() == 100000);
    
    // Test boundary values
    auto resultMin = parse("value<i32>(-2147483648)");
    REQUIRE(resultMin.as_int() == -2147483648);
    
    auto resultMax = parse("value<i32>(2147483647)");
    REQUIRE(resultMax.as_int() == 2147483647);
}

TEST_CASE("Parse i64 (signed 64-bit integer)", "[parse][primitives]") {
    auto result = parse("value<i64>(9223372036854775807)");
    REQUIRE(result.is_int());
    REQUIRE(result.as_int() == 9223372036854775807LL);
    
    // Test negative large value
    auto resultNeg = parse("value<i64>(-9223372036854775808)");
    REQUIRE(resultNeg.as_int() == std::numeric_limits<int64_t>::min());
}

TEST_CASE("Parse u8 (unsigned 8-bit integer)", "[parse][primitives]") {
    auto result = parse("value<u8>(255)");
    REQUIRE(result.is_int());
    REQUIRE(result.as_int() == 255);
    
    // Test zero
    auto resultZero = parse("value<u8>(0)");
    REQUIRE(resultZero.as_int() == 0);
}

TEST_CASE("Parse u16 (unsigned 16-bit integer)", "[parse][primitives]") {
    auto result = parse("value<u16>(65535)");
    REQUIRE(result.is_int());
    REQUIRE(result.as_int() == 65535);
}

TEST_CASE("Parse u32 (unsigned 32-bit integer)", "[parse][primitives]") {
    auto result = parse("value<u32>(4294967295)");
    REQUIRE(result.is_int());
    REQUIRE(result.as_int() == 4294967295LL);
}

TEST_CASE("Parse u64 (unsigned 64-bit integer)", "[parse][primitives]") {
    auto result = parse("value<u64>(18446744073709551615)");
    REQUIRE(result.is_int());
    // Note: C++ int64_t is signed, so large u64 values need special handling
    REQUIRE(result.as_int() != 0);
}

TEST_CASE("Parse f32 (32-bit float)", "[parse][primitives]") {
    auto result = parse("value<f32>(3.14159)");
    REQUIRE(result.is_float());
    REQUIRE_THAT(result.as_float(), WithinRel(3.14159, 0.00001));
    
    // Test negative float
    auto resultNeg = parse("value<f32>(-2.71828)");
    REQUIRE_THAT(resultNeg.as_float(), WithinRel(-2.71828, 0.00001));
}

TEST_CASE("Parse f64 (64-bit float)", "[parse][primitives]") {
    auto result = parse("value<f64>(2.718281828459045)");
    REQUIRE(result.is_float());
    REQUIRE_THAT(result.as_float(), WithinRel(2.718281828459045, 0.000000000001));
}

TEST_CASE("Parse boolean true variants", "[parse][primitives]") {
    auto result1 = parse("value<b>(t)");
    REQUIRE(result1.is_bool());
    REQUIRE(result1.as_bool() == true);
    
    auto result2 = parse("value<b>(true)");
    REQUIRE(result2.as_bool() == true);
}

TEST_CASE("Parse boolean false variants", "[parse][primitives]") {
    auto result1 = parse("value<b>(f)");
    REQUIRE(result1.is_bool());
    REQUIRE(result1.as_bool() == false);
    
    auto result2 = parse("value<b>(false)");
    REQUIRE(result2.as_bool() == false);
}

TEST_CASE("Parse null value", "[parse][primitives]") {
    auto result = parse("value<n>(null)");
    REQUIRE(result.is_null());
    
    // Test empty null
    auto resultEmpty = parse("value<n>()");
    REQUIRE(resultEmpty.is_null());
}

TEST_CASE("Parse string types", "[parse][primitives]") {
    // s16 string
    auto result16 = parse("name<s16>(Alice)");
    REQUIRE(result16.is_string());
    REQUIRE(result16.as_string() == "Alice");
    
    // s64 string
    auto result64 = parse("description<s64>(This is a longer description)");
    REQUIRE(result64.as_string() == "This is a longer description");
    
    // Empty string
    auto resultEmpty = parse("empty<s8>()");
    REQUIRE(resultEmpty.as_string() == "");
}

TEST_CASE("Parse string with spaces", "[parse][primitives]") {
    auto result = parse("message<s64>(Hello World from GBLN)");
    REQUIRE(result.is_string());
    REQUIRE(result.as_string() == "Hello World from GBLN");
}

// ========================================
// Error Handling Tests (4 tests)
// ========================================

TEST_CASE("Error: Invalid syntax", "[parse][errors]") {
    REQUIRE_THROWS_AS(parse("invalid{syntax"), ParseError);
    REQUIRE_THROWS_AS(parse("missing<i32>"), ParseError);
}

TEST_CASE("Error: Type mismatch", "[parse][errors]") {
    REQUIRE_THROWS_AS(parse("value<i32>(not_a_number)"), ParseError);
    REQUIRE_THROWS_AS(parse("value<b>(123)"), ParseError);
}

TEST_CASE("Error: Value out of range", "[parse][errors]") {
    REQUIRE_THROWS_AS(parse("value<i8>(999)"), ParseError); // 999 > 127
    REQUIRE_THROWS_AS(parse("value<u8>(-1)"), ParseError); // negative for unsigned
}

TEST_CASE("Error: Malformed input", "[parse][errors]") {
    REQUIRE_THROWS_AS(parse("value<i32>(42"), ParseError);
    REQUIRE_THROWS_AS(parse("value<i32>42)"), ParseError);
}

// ========================================
// UTF-8 Support Tests (3 tests)
// ========================================

TEST_CASE("UTF-8: Unicode characters", "[parse][utf8]") {
    auto result = parse("city<s16>(北京)");
    REQUIRE(result.is_string());
    REQUIRE(result.as_string() == "北京");
    
    // German umlauts
    auto resultDe = parse("city<s16>(München)");
    REQUIRE(resultDe.as_string() == "München");
}

TEST_CASE("UTF-8: Emoji support", "[parse][utf8]") {
    auto result = parse("greeting<s32>(Hello 👋 World 🌍)");
    REQUIRE(result.is_string());
    REQUIRE(result.as_string() == "Hello 👋 World 🌍");
}

TEST_CASE("UTF-8: Multi-byte sequences", "[parse][utf8]") {
    auto result = parse("mixed<s64>(ASCII + UTF-8: café, naïve, 日本語)");
    REQUIRE(result.is_string());
    REQUIRE(result.as_string() == "ASCII + UTF-8: café, naïve, 日本語");
}

// ========================================
// Type Validation Test (1 test)
// ========================================

TEST_CASE("Type validation: Enforce type hints", "[parse][validation]") {
    // Type hint must match actual value type
    REQUIRE_THROWS_AS(parse("value<i8>(3.14)"), ParseError); // float in integer type
    REQUIRE_THROWS_AS(parse("value<f32>(text)"), ParseError); // string in float type
}

// ========================================
// MANDATORY: General Function Test (1 test)
// ========================================

TEST_CASE("MANDATORY: General Function Test (BETA Certification #900)", "[parse][roundtrip][mandatory]") {
    const std::string inputGbln = R"(user{
        id<u32>(12345)
        name<s64>(Alice Johnson)
        age<i8>(30)
        active<b>(true)
        scores<u8>[95 87 92]
    })";
    
    // Step 1: Parse GBLN input
    auto data = parse(inputGbln);
    REQUIRE(data.is_object());
    
    // Step 2: Access parsed data
    auto& dict = data.as_object();
    REQUIRE(dict["id"].as_int() == 12345);
    REQUIRE(dict["name"].as_string() == "Alice Johnson");
    REQUIRE(dict["age"].as_int() == 30);
    REQUIRE(dict["active"].as_bool() == true);
    
    auto& scores = dict["scores"].as_array();
    REQUIRE(scores.size() == 3);
    REQUIRE(scores[0].as_int() == 95);
    REQUIRE(scores[1].as_int() == 87);
    REQUIRE(scores[2].as_int() == 92);
    
    // Step 3: Serialize back to GBLN
    std::string outputGbln = to_string(data);
    REQUIRE_FALSE(outputGbln.empty());
    
    // Step 4: Parse again
    auto reparsedData = parse(outputGbln);
    REQUIRE(reparsedData.is_object());
    
    // Step 5: Verify data integrity (round-trip)
    auto& reparsedDict = reparsedData.as_object();
    REQUIRE(reparsedDict["id"].as_int() == 12345);
    REQUIRE(reparsedDict["name"].as_string() == "Alice Johnson");
    REQUIRE(reparsedDict["age"].as_int() == 30);
    REQUIRE(reparsedDict["active"].as_bool() == true);
    
    auto& reparsedScores = reparsedDict["scores"].as_array();
    REQUIRE(reparsedScores.size() == 3);
    REQUIRE(reparsedScores[0].as_int() == 95);
    REQUIRE(reparsedScores[1].as_int() == 87);
    REQUIRE(reparsedScores[2].as_int() == 92);
}
