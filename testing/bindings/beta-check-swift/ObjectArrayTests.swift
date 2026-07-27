// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

import XCTest
@testable import GBLN

/**
 * GBLN BETA Certification - Objects & Arrays Tests Template (Swift)
 * Based on Python binding v0.9.0
 * Adapted from Swift binding ParserTests.swift
 */
final class ObjectArrayTests: XCTestCase {

    // ========================================
    // Object Parsing Tests (3 tests)
    // ========================================

    func testParseSimpleObject() throws {
        let gbln = "user{id<u32>(123)name<s64>(Alice)}"
        let result = try parse(gbln)

        let dict = try XCTUnwrap(result as? [String: Any])
        let user = try XCTUnwrap(dict["user"] as? [String: Any])

        XCTAssertEqual(user["id"] as? Int, 123)
        XCTAssertEqual(user["name"] as? String, "Alice")
    }

    func testParseNestedObjects() throws {
        let gbln = "response{status<u16>(200)data{user{id<u32>(456)name<s32>(Bob)}}}"
        let result = try parse(gbln)

        let dict = try XCTUnwrap(result as? [String: Any])
        let response = try XCTUnwrap(dict["response"] as? [String: Any])
        let data = try XCTUnwrap(response["data"] as? [String: Any])
        let user = try XCTUnwrap(data["user"] as? [String: Any])

        XCTAssertEqual(response["status"] as? Int, 200)
        XCTAssertEqual(user["id"] as? Int, 456)
        XCTAssertEqual(user["name"] as? String, "Bob")
    }

    func testParseEmptyObject() throws {
        let gbln = "empty{}"
        let result = try parse(gbln)

        let dict = try XCTUnwrap(result as? [String: Any])
        let empty = try XCTUnwrap(dict["empty"] as? [String: Any])

        XCTAssertTrue(empty.isEmpty)
    }

    // ========================================
    // Array Parsing Tests (3 tests)
    // ========================================

    func testParseSimpleArray() throws {
        let gbln = "tags<s16>[rust python golang]"
        let result = try parse(gbln)

        let dict = try XCTUnwrap(result as? [String: Any])
        let tags = try XCTUnwrap(dict["tags"] as? [Any])

        XCTAssertEqual(tags.count, 3)
        XCTAssertEqual(tags[0] as? String, "rust")
        XCTAssertEqual(tags[1] as? String, "python")
        XCTAssertEqual(tags[2] as? String, "golang")
    }

    func testParseObjectArray() throws {
        let gbln = "users[{id<u32>(1)name<s32>(Alice)}{id<u32>(2)name<s32>(Bob)}]"
        let result = try parse(gbln)

        let dict = try XCTUnwrap(result as? [String: Any])
        let users = try XCTUnwrap(dict["users"] as? [Any])

        XCTAssertEqual(users.count, 2)

        let user1 = try XCTUnwrap(users[0] as? [String: Any])
        XCTAssertEqual(user1["id"] as? Int, 1)
        XCTAssertEqual(user1["name"] as? String, "Alice")

        let user2 = try XCTUnwrap(users[1] as? [String: Any])
        XCTAssertEqual(user2["id"] as? Int, 2)
        XCTAssertEqual(user2["name"] as? String, "Bob")
    }

    func testParseEmptyArray() throws {
        let gbln = "empty[]"
        let result = try parse(gbln)

        let dict = try XCTUnwrap(result as? [String: Any])
        let empty = try XCTUnwrap(dict["empty"] as? [Any])

        XCTAssertTrue(empty.isEmpty)
    }

    // ========================================
    // Object Creation Tests (2 tests)
    // ========================================

    func testCreateSimpleObject() throws {
        let user: [String: Any] = [
            "id": 789,
            "name": "Charlie",
            "active": true
        ]

        let gbln = try toString(user)
        let result = try parse(gbln)

        let dict = try XCTUnwrap(result as? [String: Any])
        XCTAssertEqual(dict["id"] as? Int, 789)
        XCTAssertEqual(dict["name"] as? String, "Charlie")
        XCTAssertEqual(dict["active"] as? Bool, true)
    }

    func testCreateNestedObjects() throws {
        let config: [String: Any] = [
            "server": [
                "host": "localhost",
                "port": 8080,
                "ssl": false
            ],
            "database": [
                "host": "db.example.com",
                "port": 5432
            ]
        ]

        let gbln = try toString(config)
        let result = try parse(gbln)

        let dict = try XCTUnwrap(result as? [String: Any])
        let server = try XCTUnwrap(dict["server"] as? [String: Any])
        let database = try XCTUnwrap(dict["database"] as? [String: Any])

        XCTAssertEqual(server["host"] as? String, "localhost")
        XCTAssertEqual(server["port"] as? Int, 8080)
        XCTAssertEqual(server["ssl"] as? Bool, false)
        XCTAssertEqual(database["host"] as? String, "db.example.com")
        XCTAssertEqual(database["port"] as? Int, 5432)
    }

    // ========================================
    // Array Creation Tests (2 tests)
    // ========================================

    func testCreateSimpleArray() throws {
        let numbers = [1, 2, 3, 4, 5]

        let gbln = try toString(numbers)
        let result = try parse(gbln)

        let array = try XCTUnwrap(result as? [Any])
        XCTAssertEqual(array.count, 5)
        for i in 0..<5 {
            XCTAssertEqual(array[i] as? Int, i + 1)
        }
    }

    func testCreateObjectArray() throws {
        let employees: [[String: Any]] = [
            ["id": 1, "name": "Alice", "department": "Engineering"],
            ["id": 2, "name": "Bob", "department": "Sales"],
            ["id": 3, "name": "Charlie", "department": "Marketing"]
        ]

        let gbln = try toString(employees)
        let result = try parse(gbln)

        let array = try XCTUnwrap(result as? [Any])
        XCTAssertEqual(array.count, 3)

        let emp1 = try XCTUnwrap(array[0] as? [String: Any])
        XCTAssertEqual(emp1["name"] as? String, "Alice")

        let emp2 = try XCTUnwrap(array[1] as? [String: Any])
        XCTAssertEqual(emp2["department"] as? String, "Sales")

        let emp3 = try XCTUnwrap(array[2] as? [String: Any])
        XCTAssertEqual(emp3["id"] as? Int, 3)
    }

    // ========================================
    // Mixed Types Test (1 test)
    // ========================================

    func testMixedTypes() throws {
        let mixed: [String: Any] = [
            "int": 42,
            "float": 3.14,
            "string": "hello",
            "bool": true,
            "null": NSNull(),
            "array": [1, 2, 3],
            "object": ["nested": "value"]
        ]

        let gbln = try toString(mixed)
        let result = try parse(gbln)

        let dict = try XCTUnwrap(result as? [String: Any])

        XCTAssertEqual(dict["int"] as? Int, 42)
        let floatVal = try XCTUnwrap(dict["float"] as? Double)
        XCTAssertEqual(floatVal, 3.14, accuracy: 0.01)
        XCTAssertEqual(dict["string"] as? String, "hello")
        XCTAssertEqual(dict["bool"] as? Bool, true)
        XCTAssertTrue(dict["null"] is NSNull)

        let array = try XCTUnwrap(dict["array"] as? [Any])
        XCTAssertEqual(array.count, 3)

        let object = try XCTUnwrap(dict["object"] as? [String: Any])
        XCTAssertEqual(object["nested"] as? String, "value")
    }

    // ========================================
    // Pretty Printing Test (1 test)
    // ========================================

    func testPrettyPrinting() throws {
        let server: [String: Any] = [
            "host": "localhost",
            "port": 8080,
            "endpoints": ["/api", "/health", "/metrics"]
        ]

        let pretty = try toStringPretty(server)

        // Should contain newlines
        XCTAssertTrue(pretty.contains("\n"))

        // Should be parseable
        let result = try parse(pretty)
        let dict = try XCTUnwrap(result as? [String: Any])
        XCTAssertEqual(dict["port"] as? Int, 8080)
    }

    // ========================================
    // Round-trip Test (1 test)
    // ========================================

    func testRoundTripComplex() throws {
        let application: [String: Any] = [
            "name": "GBLN Test",
            "version": "1.0.0",
            "features": [
                "parsing": true,
                "serialization": true,
                "validation": true
            ],
            "supported_types": ["int", "float", "string", "bool", "null", "array", "object"],
            "limits": [
                "max_string": 1024,
                "max_int": 9223372036854775807
            ]
        ]

        // Convert to GBLN
        let gbln = try toString(application)

        // Parse back
        let result = try parse(gbln)

        // Verify structure
        let dict = try XCTUnwrap(result as? [String: Any])
        XCTAssertEqual(dict["name"] as? String, "GBLN Test")
        XCTAssertEqual(dict["version"] as? String, "1.0.0")

        let features = try XCTUnwrap(dict["features"] as? [String: Any])
        XCTAssertEqual(features["parsing"] as? Bool, true)

        let supportedTypes = try XCTUnwrap(dict["supported_types"] as? [Any])
        XCTAssertEqual(supportedTypes.count, 7)

        let limits = try XCTUnwrap(dict["limits"] as? [String: Any])
        XCTAssertEqual(limits["max_string"] as? Int, 1024)
    }

    // ========================================
    // Unicode Test (1 test)
    // ========================================

    func testUnicodeStrings() throws {
        let greetings: [String: Any] = [
            "english": "Hello",
            "german": "Hallo",
            "japanese": "こんにちは",
            "emoji": "Hello 👋 World 🌍"
        ]

        let gbln = try toString(greetings)
        let result = try parse(gbln)

        let dict = try XCTUnwrap(result as? [String: Any])
        XCTAssertEqual(dict["english"] as? String, "Hello")
        XCTAssertEqual(dict["german"] as? String, "Hallo")
        XCTAssertEqual(dict["japanese"] as? String, "こんにちは")
        XCTAssertEqual(dict["emoji"] as? String, "Hello 👋 World 🌍")
    }
}
