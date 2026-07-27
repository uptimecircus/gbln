// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

/**
 * @file io_tests.cpp
 * @brief I/O Tests for GBLN C++ Binding (BETA v0.9.0 Certification #900)
 * 
 * This template covers 6 tests:
 * - File operations (2): Read/write GBLN files
 * - XZ compression (2): Read/write XZ-compressed GBLN files
 * - Error handling (2): File not found, invalid paths, corrupted files
 * 
 * C++ uses standard library for file operations.
 * XZ compression via C library (liblzma).
 * 
 * Based on C++ I/O patterns with RAII cleanup.
 */

#include <gbln/gbln.hpp>
#include <catch2/catch_test_macros.hpp>
#include <filesystem>
#include <fstream>

using namespace gbln;
namespace fs = std::filesystem;

// Helper class for temporary directory management
class TempDir {
    fs::path path_;
public:
    TempDir() : path_(fs::temp_directory_path() / ("gbln_test_" + std::to_string(std::time(nullptr)))) {
        fs::create_directory(path_);
    }
    
    ~TempDir() {
        if (fs::exists(path_)) {
            fs::remove_all(path_);
        }
    }
    
    fs::path path() const { return path_; }
    fs::path file(const std::string& name) const { return path_ / name; }
};

// ========================================
// File Operations Tests (2 tests)
// ========================================

TEST_CASE("Write and read GBLN file", "[io][files]") {
    TempDir temp;
    auto testFile = temp.file("test.gbln");
    
    // Create test data
    Value user = Value{
        std::map<std::string, Value>{
            {"id", Value(12345)},
            {"name", Value("Alice Johnson")},
            {"age", Value(30)},
            {"active", Value(true)}
        }
    };
    
    // Write to file
    write_file(testFile.string(), user);
    REQUIRE(fs::exists(testFile));
    
    // Read from file
    auto readData = read_file(testFile.string());
    REQUIRE(readData.is_object());
    
    auto& dict = readData.as_object();
    REQUIRE(dict["id"].as_int() == 12345);
    REQUIRE(dict["name"].as_string() == "Alice Johnson");
    REQUIRE(dict["age"].as_int() == 30);
    REQUIRE(dict["active"].as_bool() == true);
}

TEST_CASE("Write and read GBLN file with config", "[io][files][config]") {
    TempDir temp;
    auto testFile = temp.file("test.gbln");
    
    // Create test data
    Value data = Value{
        std::map<std::string, Value>{
            {"value", Value(42)},
            {"text", Value("Hello World")}
        }
    };
    
    // Write with pretty formatting
    Config prettyConfig;
    prettyConfig.mini_mode = false;
    prettyConfig.indent = 2;
    
    write_file(testFile.string(), data, prettyConfig);
    REQUIRE(fs::exists(testFile));
    
    // Verify file content is formatted
    std::ifstream file(testFile);
    std::string content((std::istreambuf_iterator<char>(file)), std::istreambuf_iterator<char>());
    REQUIRE(content.find('\n') != std::string::npos); // Has newlines (pretty format)
    
    // Read back
    auto readData = read_file(testFile.string());
    auto& dict = readData.as_object();
    REQUIRE(dict["value"].as_int() == 42);
    REQUIRE(dict["text"].as_string() == "Hello World");
}

// ========================================
// XZ Compression Tests (2 tests)
// ========================================

TEST_CASE("Write and read XZ-compressed GBLN file", "[io][xz]") {
    TempDir temp;
    auto testFileXz = temp.file("test.gbln.xz");
    
    // Create test data with 10 employees
    std::map<std::string, Value> employees;
    for (int i = 1; i <= 10; ++i) {
        employees["emp" + std::to_string(i)] = Value{
            std::map<std::string, Value>{
                {"id", Value(i)},
                {"name", Value("Employee " + std::to_string(i))},
                {"salary", Value(50000 + (i * 1000))}
            }
        };
    }
    
    Value root = Value{
        std::map<std::string, Value>{
            {"employees", Value(std::move(employees))}
        }
    };
    
    // Write XZ-compressed file
    Config xzConfig;
    xzConfig.compress = true;
    
    write_file(testFileXz.string(), root, xzConfig);
    REQUIRE(fs::exists(testFileXz));
    
    // Verify file is compressed
    auto compressedSize = fs::file_size(testFileXz);
    REQUIRE(compressedSize > 0);
    
    // Read XZ-compressed file
    auto readData = read_file(testFileXz.string(), xzConfig);
    REQUIRE(readData.is_object());
    
    auto& dict = readData.as_object();
    auto& readEmployees = dict["employees"].as_object();
    REQUIRE(readEmployees.size() == 10);
    
    auto& emp1 = readEmployees.at("emp1").as_object();
    REQUIRE(emp1.at("id").as_int() == 1);
    REQUIRE(emp1.at("name").as_string() == "Employee 1");
}

TEST_CASE("XZ compression reduces file size", "[io][xz][compression]") {
    TempDir temp;
    auto uncompressedPath = temp.file("large.gbln");
    auto compressedPath = temp.file("large.gbln.xz");
    
    // Create large test data
    std::map<std::string, Value> largeData;
    for (int i = 0; i < 100; ++i) {
        std::string longDesc;
        for (int j = 0; j < 10; ++j) {
            longDesc += "This is a longer description text that repeats. ";
        }
        
        largeData["record" + std::to_string(i)] = Value{
            std::map<std::string, Value>{
                {"id", Value(i)},
                {"name", Value("Name " + std::to_string(i))},
                {"description", Value(longDesc)}
            }
        };
    }
    
    Value root = Value{
        std::map<std::string, Value>{
            {"data", Value(std::move(largeData))}
        }
    };
    
    // Write both uncompressed and compressed
    Config uncompressedConfig;
    uncompressedConfig.compress = false;
    write_file(uncompressedPath.string(), root, uncompressedConfig);
    
    Config compressedConfig;
    compressedConfig.compress = true;
    write_file(compressedPath.string(), root, compressedConfig);
    
    auto uncompressedSize = fs::file_size(uncompressedPath);
    auto compressedSize = fs::file_size(compressedPath);
    
    // Compressed should be significantly smaller
    REQUIRE(compressedSize < uncompressedSize);
    REQUIRE(compressedSize < uncompressedSize / 2); // At least 50% compression
}

// ========================================
// Error Handling Tests (2 tests)
// ========================================

TEST_CASE("Error: File not found", "[io][errors]") {
    TempDir temp;
    auto nonExistent = temp.file("does_not_exist.gbln");
    
    REQUIRE_THROWS_AS(read_file(nonExistent.string()), IoError);
    
    auto nonExistentXz = temp.file("does_not_exist.gbln.xz");
    Config xzConfig;
    xzConfig.compress = true;
    REQUIRE_THROWS_AS(read_file(nonExistentXz.string(), xzConfig), IoError);
}

TEST_CASE("Error: Invalid file content", "[io][errors]") {
    TempDir temp;
    auto testFile = temp.file("invalid.gbln");
    auto testFileXz = temp.file("invalid.gbln.xz");
    
    // Write invalid GBLN content
    {
        std::ofstream file(testFile);
        file << "invalid{syntax";
    }
    
    REQUIRE_THROWS_AS(read_file(testFile.string()), ParseError);
    
    // Write corrupted XZ file
    {
        std::ofstream file(testFileXz, std::ios::binary);
        file << "\x01\x02\x03\x04";
    }
    
    Config xzConfig;
    xzConfig.compress = true;
    REQUIRE_THROWS_AS(read_file(testFileXz.string(), xzConfig), Exception);
}
