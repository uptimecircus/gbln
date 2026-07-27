// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

/**
 * @file object_array_tests.cpp
 * @brief Object and Array Tests for GBLN C++ Binding (BETA v0.9.0 Certification #900)
 * 
 * This template covers 13 tests:
 * - Object parsing (4): nested objects, empty objects, complex structures
 * - Array parsing (4): typed arrays, mixed arrays, empty arrays, nested arrays
 * - Object creation (2): programmatic object construction
 * - Array creation (2): programmatic array construction
 * - Round-trip tests (1): object/array serialization and reparsing
 * 
 * Based on actual C++ binding patterns from bindings/cpp/examples/basic_usage.cpp
 */

#include <gbln/gbln.hpp>
#include <catch2/catch_test_macros.hpp>

using namespace gbln;

// ========================================
// Object Parsing Tests (4 tests)
// ========================================

TEST_CASE("Parse nested object", "[parse][objects]") {
    const std::string gbln = R"(user{
        id<u32>(12345)
        profile{
            name<s64>(Alice Johnson)
            age<i8>(30)
            location{
                city<s32>(San Francisco)
                country<s16>(USA)
            }
        }
    })";
    
    auto data = parse(gbln);
    REQUIRE(data.is_object());
    
    auto& dict = data.as_object();
    REQUIRE(dict["id"].as_int() == 12345);
    
    auto& profile = dict["profile"].as_object();
    REQUIRE(profile["name"].as_string() == "Alice Johnson");
    REQUIRE(profile["age"].as_int() == 30);
    
    auto& location = profile["location"].as_object();
    REQUIRE(location["city"].as_string() == "San Francisco");
    REQUIRE(location["country"].as_string() == "USA");
}

TEST_CASE("Parse empty object", "[parse][objects]") {
    auto data = parse("empty{}");
    REQUIRE(data.is_object());
    
    auto& dict = data.as_object();
    REQUIRE(dict.empty());
}

TEST_CASE("Parse complex object structure", "[parse][objects]") {
    const std::string gbln = R"(company{
        name<s64>(Tech Corp)
        employees<u16>(150)
        active<b>(true)
        departments{
            engineering<u8>(80)
            sales<u8>(40)
            hr<u8>(30)
        }
        ceo{
            name<s32>(John Doe)
            age<i8>(45)
        }
    })";
    
    auto data = parse(gbln);
    REQUIRE(data.is_object());
    
    auto& dict = data.as_object();
    REQUIRE(dict["name"].as_string() == "Tech Corp");
    REQUIRE(dict["employees"].as_int() == 150);
    REQUIRE(dict["active"].as_bool() == true);
    
    auto& departments = dict["departments"].as_object();
    REQUIRE(departments["engineering"].as_int() == 80);
    REQUIRE(departments["sales"].as_int() == 40);
    REQUIRE(departments["hr"].as_int() == 30);
    
    auto& ceo = dict["ceo"].as_object();
    REQUIRE(ceo["name"].as_string() == "John Doe");
    REQUIRE(ceo["age"].as_int() == 45);
}

TEST_CASE("Parse object with all primitive types", "[parse][objects]") {
    const std::string gbln = R"(data{
        int8<i8>(-42)
        uint32<u32>(4294967295)
        float<f32>(3.14)
        text<s32>(Hello World)
        flag<b>(true)
        nothing<n>(null)
    })";
    
    auto data = parse(gbln);
    REQUIRE(data.is_object());
    
    auto& dict = data.as_object();
    REQUIRE(dict["int8"].as_int() == -42);
    REQUIRE(dict["uint32"].as_int() == 4294967295LL);
    REQUIRE(dict["float"].as_float() == Catch::Approx(3.14));
    REQUIRE(dict["text"].as_string() == "Hello World");
    REQUIRE(dict["flag"].as_bool() == true);
    REQUIRE(dict["nothing"].is_null());
}

// ========================================
// Array Parsing Tests (4 tests)
// ========================================

TEST_CASE("Parse typed array", "[parse][arrays]") {
    auto data = parse("numbers<u8>[1 2 3 4 5]");
    REQUIRE(data.is_array());
    
    auto& arr = data.as_array();
    REQUIRE(arr.size() == 5);
    REQUIRE(arr[0].as_int() == 1);
    REQUIRE(arr[1].as_int() == 2);
    REQUIRE(arr[2].as_int() == 3);
    REQUIRE(arr[3].as_int() == 4);
    REQUIRE(arr[4].as_int() == 5);
}

TEST_CASE("Parse mixed array", "[parse][arrays]") {
    auto data = parse("mixed[<i32>(42) <s16>(hello) <b>(true) <n>(null)]");
    REQUIRE(data.is_array());
    
    auto& arr = data.as_array();
    REQUIRE(arr.size() == 4);
    REQUIRE(arr[0].as_int() == 42);
    REQUIRE(arr[1].as_string() == "hello");
    REQUIRE(arr[2].as_bool() == true);
    REQUIRE(arr[3].is_null());
}

TEST_CASE("Parse empty array", "[parse][arrays]") {
    auto data = parse("empty<i32>[]");
    REQUIRE(data.is_array());
    
    auto& arr = data.as_array();
    REQUIRE(arr.empty());
}

TEST_CASE("Parse nested arrays", "[parse][arrays]") {
    const std::string gbln = R"(matrix{
        row1<i32>[1 2 3]
        row2<i32>[4 5 6]
        row3<i32>[7 8 9]
    })";
    
    auto data = parse(gbln);
    REQUIRE(data.is_object());
    
    auto& dict = data.as_object();
    
    auto& row1 = dict["row1"].as_array();
    REQUIRE(row1.size() == 3);
    REQUIRE(row1[0].as_int() == 1);
    REQUIRE(row1[1].as_int() == 2);
    REQUIRE(row1[2].as_int() == 3);
    
    auto& row2 = dict["row2"].as_array();
    REQUIRE(row2.size() == 3);
    REQUIRE(row2[0].as_int() == 4);
    REQUIRE(row2[1].as_int() == 5);
    REQUIRE(row2[2].as_int() == 6);
}

// ========================================
// Object Creation Tests (2 tests)
// ========================================

TEST_CASE("Create object programmatically", "[create][objects]") {
    // Create object using C++ constructors
    Value user = Value{
        std::map<std::string, Value>{
            {"id", Value(12345)},
            {"name", Value("Alice Johnson")},
            {"age", Value(30)},
            {"active", Value(true)}
        }
    };
    
    REQUIRE(user.is_object());
    
    // Serialize to GBLN
    std::string gbln = to_string(user);
    REQUIRE_FALSE(gbln.empty());
    
    // Parse back
    auto reparsed = parse(gbln);
    REQUIRE(reparsed.is_object());
    
    auto& dict = reparsed.as_object();
    REQUIRE(dict["id"].as_int() == 12345);
    REQUIRE(dict["name"].as_string() == "Alice Johnson");
    REQUIRE(dict["age"].as_int() == 30);
    REQUIRE(dict["active"].as_bool() == true);
}

TEST_CASE("Create nested object programmatically", "[create][objects]") {
    // Create nested object
    Value location = Value{
        std::map<std::string, Value>{
            {"city", Value("San Francisco")},
            {"country", Value("USA")}
        }
    };
    
    Value profile = Value{
        std::map<std::string, Value>{
            {"name", Value("Alice")},
            {"location", std::move(location)}
        }
    };
    
    REQUIRE(profile.is_object());
    
    // Serialize to GBLN
    std::string gbln = to_string(profile);
    REQUIRE_FALSE(gbln.empty());
    
    // Parse back
    auto reparsed = parse(gbln);
    auto& dict = reparsed.as_object();
    auto& loc = dict["location"].as_object();
    
    REQUIRE(loc["city"].as_string() == "San Francisco");
    REQUIRE(loc["country"].as_string() == "USA");
}

// ========================================
// Array Creation Tests (2 tests)
// ========================================

TEST_CASE("Create array programmatically", "[create][arrays]") {
    // Create array using C++ vector
    Value numbers = Value{
        std::vector<Value>{
            Value(1), Value(2), Value(3), Value(4), Value(5)
        }
    };
    
    REQUIRE(numbers.is_array());
    
    // Serialize to GBLN
    std::string gbln = to_string(numbers);
    REQUIRE_FALSE(gbln.empty());
    
    // Parse back
    auto reparsed = parse(gbln);
    REQUIRE(reparsed.is_array());
    
    auto& arr = reparsed.as_array();
    REQUIRE(arr.size() == 5);
    REQUIRE(arr[0].as_int() == 1);
    REQUIRE(arr[4].as_int() == 5);
}

TEST_CASE("Create mixed array programmatically", "[create][arrays]") {
    // Create mixed array
    Value mixed = Value{
        std::vector<Value>{
            Value(42),
            Value("hello"),
            Value(true),
            Value(nullptr)
        }
    };
    
    REQUIRE(mixed.is_array());
    
    // Serialize to GBLN
    std::string gbln = to_string(mixed);
    REQUIRE_FALSE(gbln.empty());
    
    // Parse back
    auto reparsed = parse(gbln);
    auto& arr = reparsed.as_array();
    
    REQUIRE(arr.size() == 4);
    REQUIRE(arr[0].as_int() == 42);
    REQUIRE(arr[1].as_string() == "hello");
    REQUIRE(arr[2].as_bool() == true);
    REQUIRE(arr[3].is_null());
}

// ========================================
// Round-Trip Test (1 test)
// ========================================

TEST_CASE("Round-trip: Complex object with arrays", "[roundtrip]") {
    const std::string inputGbln = R"(company{
        name<s64>(Tech Corp)
        employees<u16>(150)
        departments[
            {
                name<s32>(Engineering)
                headcount<u8>(80)
            }
            {
                name<s32>(Sales)
                headcount<u8>(40)
            }
        ]
    })";
    
    // Parse
    auto data = parse(inputGbln);
    REQUIRE(data.is_object());
    
    auto& dict = data.as_object();
    REQUIRE(dict["name"].as_string() == "Tech Corp");
    REQUIRE(dict["employees"].as_int() == 150);
    
    auto& departments = dict["departments"].as_array();
    REQUIRE(departments.size() == 2);
    
    auto& dept1 = departments[0].as_object();
    REQUIRE(dept1["name"].as_string() == "Engineering");
    REQUIRE(dept1["headcount"].as_int() == 80);
    
    // Serialize
    std::string outputGbln = to_string(data);
    REQUIRE_FALSE(outputGbln.empty());
    
    // Reparse
    auto reparsed = parse(outputGbln);
    auto& reparsedDict = reparsed.as_object();
    
    REQUIRE(reparsedDict["name"].as_string() == "Tech Corp");
    REQUIRE(reparsedDict["employees"].as_int() == 150);
    
    auto& reparsedDepts = reparsedDict["departments"].as_array();
    REQUIRE(reparsedDepts.size() == 2);
}
