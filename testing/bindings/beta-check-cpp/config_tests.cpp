// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

/**
 * @file config_tests.cpp
 * @brief Config Tests for GBLN C++ Binding (BETA v0.9.0 Certification #900)
 * 
 * This template covers 7 tests:
 * - Config creation (2): struct initialization, default values
 * - Config options (3): mini_mode, compression, comments
 * - Config validation (2): invalid options, boundary conditions
 * 
 * Based on actual C++ binding patterns from bindings/cpp/include/gbln/config.hpp
 * C++ uses plain struct with default member initializers.
 */

#include <gbln/gbln.hpp>
#include <catch2/catch_test_macros.hpp>
#include <fstream>

using namespace gbln;

// ========================================
// Config Creation Tests (2 tests)
// ========================================

TEST_CASE("Create config with struct initialization", "[config]") {
    Config config{
        .mini_mode = false,
        .compress = true,
        .compression_level = 6,
        .indent = 2,
        .strip_comments = true
    };
    
    REQUIRE(config.mini_mode == false);
    REQUIRE(config.compress == true);
    REQUIRE(config.compression_level == 6);
    REQUIRE(config.indent == 2);
    REQUIRE(config.strip_comments == true);
}

TEST_CASE("Create config with default values", "[config]") {
    Config config;
    
    // Default values from config.hpp
    REQUIRE(config.mini_mode == true);      // Default: MINI mode enabled
    REQUIRE(config.compress == true);       // Default: compression enabled
    REQUIRE(config.compression_level == 6); // Default: level 6
    REQUIRE(config.indent == 2);            // Default: 2 spaces
    REQUIRE(config.strip_comments == true); // Default: strip comments
    
    // Test static factory methods
    Config ioConfig = Config::io_default();
    REQUIRE(ioConfig.mini_mode == true);
    REQUIRE(ioConfig.compress == true);
    
    Config sourceConfig = Config::source_default();
    REQUIRE(sourceConfig.mini_mode == false);
    REQUIRE(sourceConfig.compress == false);
}

// ========================================
// Config Options Tests (3 tests)
// ========================================

TEST_CASE("Config option: mini_mode", "[config][options]") {
    Value user = Value{
        std::map<std::string, Value>{
            {"id", Value(12345)},
            {"name", Value("Alice")}
        }
    };
    
    // MINI mode (compact, no whitespace)
    Config miniConfig;
    miniConfig.mini_mode = true;
    
    std::string miniOutput = to_string(user, miniConfig);
    REQUIRE_FALSE(miniOutput.empty());
    REQUIRE(miniOutput.find('\n') == std::string::npos); // No newlines
    
    // Pretty mode (formatted with whitespace)
    Config prettyConfig;
    prettyConfig.mini_mode = false;
    prettyConfig.indent = 2;
    
    std::string prettyOutput = to_string_pretty(user, prettyConfig);
    REQUIRE_FALSE(prettyOutput.empty());
    REQUIRE(prettyOutput.find('\n') != std::string::npos); // Has newlines
}

TEST_CASE("Config option: compression", "[config][options][io]") {
    Value data = Value{
        std::map<std::string, Value>{
            {"value", Value(42)},
            {"text", Value("Hello World")}
        }
    };
    
    const char* tempPath = "/tmp/gbln_test_config.gbln";
    const char* tempPathXz = "/tmp/gbln_test_config.gbln.xz";
    
    // With compression
    Config compressedConfig;
    compressedConfig.compress = true;
    
    write_file(tempPathXz, data, compressedConfig);
    auto readCompressed = read_file(tempPathXz, compressedConfig);
    REQUIRE(readCompressed.is_object());
    REQUIRE(readCompressed.as_object()["value"].as_int() == 42);
    
    // Without compression
    Config uncompressedConfig;
    uncompressedConfig.compress = false;
    
    write_file(tempPath, data, uncompressedConfig);
    auto readUncompressed = read_file(tempPath, uncompressedConfig);
    REQUIRE(readUncompressed.is_object());
    REQUIRE(readUncompressed.as_object()["value"].as_int() == 42);
    
    // Cleanup
    std::remove(tempPath);
    std::remove(tempPathXz);
}

TEST_CASE("Config option: strip_comments", "[config][options]") {
    Value data = Value{
        std::map<std::string, Value>{
            {"id", Value(12345)},
            {"name", Value("Alice")}
        }
    };
    
    // With comments stripped
    Config stripConfig;
    stripConfig.strip_comments = true;
    
    std::string strippedOutput = to_string(data, stripConfig);
    REQUIRE_FALSE(strippedOutput.empty());
    REQUIRE(strippedOutput.find(":|") == std::string::npos); // No comment markers
    
    // With comments preserved (if supported)
    Config keepConfig;
    keepConfig.strip_comments = false;
    
    std::string keptOutput = to_string(data, keepConfig);
    REQUIRE_FALSE(keptOutput.empty());
    // Note: Comments may not be added during serialization
}

// ========================================
// Config Validation Tests (2 tests)
// ========================================

TEST_CASE("Validate config: Invalid compression level", "[config][validation]") {
    Config invalidConfig1;
    invalidConfig1.compression_level = -1;
    REQUIRE_THROWS_AS(invalidConfig1.validate(), ValidationError);
    
    Config invalidConfig2;
    invalidConfig2.compression_level = 10;
    REQUIRE_THROWS_AS(invalidConfig2.validate(), ValidationError);
}

TEST_CASE("Validate config: Boundary conditions", "[config][validation]") {
    // Minimum valid indent
    Config minIndent;
    minIndent.indent = 0;
    REQUIRE_NOTHROW(minIndent.validate());
    REQUIRE(minIndent.indent == 0);
    
    // Maximum reasonable indent
    Config maxIndent;
    maxIndent.indent = 16;
    REQUIRE_NOTHROW(maxIndent.validate());
    REQUIRE(maxIndent.indent == 16);
    
    // Invalid negative indent
    Config negIndent;
    negIndent.indent = -1;
    REQUIRE_THROWS_AS(negIndent.validate(), ValidationError);
    
    // Invalid too large indent
    Config hugeIndent;
    hugeIndent.indent = 100;
    REQUIRE_THROWS_AS(hugeIndent.validate(), ValidationError);
    
    // All valid options combined
    Config allOptions{
        .mini_mode = true,
        .compress = true,
        .compression_level = 6,
        .indent = 4,
        .strip_comments = false
    };
    REQUIRE_NOTHROW(allOptions.validate());
}
