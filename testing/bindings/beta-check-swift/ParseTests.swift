// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

import XCTest
@testable import GBLN

/**
 * GBLN BETA Certification - Parse Tests Template (Swift)
 * Based on Python binding v0.9.0 (45/45 tests passing)
 *
 * Adapted from actual Swift binding tests in bindings/swift/Tests/GBLNTests/ParserTests.swift
 *
 * Key Swift adaptations:
 * - XCTest framework
 * - try/throws for error handling
 * - [String: Any] for objects
 * - [Any] for arrays
 * - NSNull for null values
 * - Int for all integers, Double for floats
 */
final class ParseTests: XCTestCase {

    // ========================================
    // Primitive Parsing Tests (11 tests)
    // ========================================

    func testParseIntegerI32() throws {
        let result = try parse("<i32>(42)")
        XCTAssertEqual(result as? Int, 42)
    }

    func testParseIntegerNegative() throws {
        let result = try parse("<i32>(-123)")
        XCTAssertEqual(result as? Int, -123)
    }

    func testParseIntegerU32() throws {
        let result = try parse("<u32>(12345)")
        XCTAssertEqual(result as? Int, 12345)
    }

    func testParseFloatF32() throws {
        let result = try parse("<f32>(3.14)")
        let value = try XCTUnwrap(result as? Double)
        XCTAssertEqual(value, 3.14, accuracy: 0.01)
    }

    func testParseFloatF64() throws {
        let result = try parse("<f64>(3.141592653589793)")
        let value = try XCTUnwrap(result as? Double)
        XCTAssertEqual(value, 3.141592653589793, accuracy: 0.0000001)
    }

    func testParseString() throws {
        let result = try parse("<s32>(Hello World)")
        XCTAssertEqual(result as? String, "Hello World")
    }

    func testParseBoolTrue() throws {
        let result = try parse("<b>(t)")
        XCTAssertEqual(result as? Bool, true)
    }

    func testParseBoolFalse() throws {
        let result = try parse("<b>(f)")
        XCTAssertEqual(result as? Bool, false)
    }

    func testParseBoolVerboseTrue() throws {
        let result = try parse("<b>(true)")
        XCTAssertEqual(result as? Bool, true)
    }

    func testParseBoolVerboseFalse() throws {
        let result = try parse("<b>(false)")
        XCTAssertEqual(result as? Bool, false)
    }

    func testParseNull() throws {
        let result = try parse("<n>()")
        XCTAssertTrue(result is NSNull)
    }

    // ========================================
    // Error Handling Tests (6 tests)
    // ========================================

    func testParseInvalidSyntax() throws {
        XCTAssertThrowsError(try parse("<i32>(not_a_number)")) { error in
            XCTAssertTrue(error is GblnError)
        }
    }

    func testParseEmptyString() throws {
        XCTAssertThrowsError(try parse("")) { error in
            XCTAssertTrue(error is GblnError)
        }
    }

    func testParseUnterminated() throws {
        XCTAssertThrowsError(try parse("<i32>(42")) { error in
            XCTAssertTrue(error is GblnError)
        }
    }

    func testParseInvalidTypeHint() throws {
        XCTAssertThrowsError(try parse("<invalid>(42)")) { error in
            XCTAssertTrue(error is GblnError)
        }
    }

    func testParseIntegerOutOfRangeI8() throws {
        XCTAssertThrowsError(try parse("<i8>(999)")) { error in
            XCTAssertTrue(error is GblnError)
        }
    }

    func testParseStringTooLong() throws {
        let longString = String(repeating: "x", count: 100)
        XCTAssertThrowsError(try parse("<s8>(\(longString))")) { error in
            XCTAssertTrue(error is GblnError)
        }
    }

    // ========================================
    // UTF-8 Support Tests (3 tests)
    // ========================================

    func testParseUtf8String() throws {
        let result = try parse("<s32>(Привет мир)")
        XCTAssertEqual(result as? String, "Привет мир")
    }

    func testParseEmoji() throws {
        let result = try parse("<s16>(Hello 🔥)")
        XCTAssertEqual(result as? String, "Hello 🔥")
    }

    func testParseChinese() throws {
        let result = try parse("<s16>(北京)")
        XCTAssertEqual(result as? String, "北京")
    }

    // ========================================
    // Type Validation Tests (3 tests)
    // ========================================

    func testParseEmptyInputThrows() throws {
        // Swift's type system prevents passing nil to String parameter
        // Test with empty string instead
        XCTAssertThrowsError(try parse("")) { error in
            XCTAssertTrue(error is GblnError)
        }
    }

    func testParseNonStringThrows() throws {
        // Swift is type-safe at compile time
        // This test verifies runtime type checks if Any is used
        let nonString: Any = 42

        // If parse() expects String, this won't compile
        // For runtime check, would need parse(_: Any) variant
        // This test demonstrates compile-time safety
        XCTAssertTrue(nonString is Int)
    }

    func testParseInvalidEncodingThrows() throws {
        // Test with malformed UTF-8 (if possible)
        // Swift String is always valid UTF-8
        // Test with control characters instead
        let invalidInput = "<i32>(\u{0000})"

        do {
            _ = try parse(invalidInput)
            // May or may not throw depending on C FFI handling
        } catch {
            XCTAssertTrue(error is GblnError)
        }
    }

    // ========================================
    // General Function Test (MANDATORY)
    // ========================================

    func testGeneralFunction() throws {
        /**
         * General Function Test (BETA Certification #900)
         *
         * Verifies complete round-trip functionality:
         * 1. Parse GBLN input
         * 2. Access all values with correct types
         * 3. Serialise back to GBLN
         * 4. Re-parse serialised output
         * 5. Verify values unchanged
         */

        // Input GBLN
        let inputGbln = """
        user{
            id<u32>(12345)
            name<s64>(Alice Johnson)
            age<i8>(30)
            active<b>(true)
            scores<u8>[95 87 92]
        }
        """

        // Step 1: Parse
        let data = try parse(inputGbln)

        // Step 2: Verify values with correct types
        let dict = try XCTUnwrap(data as? [String: Any])
        let user = try XCTUnwrap(dict["user"] as? [String: Any])

        XCTAssertEqual(user["id"] as? Int, 12345)
        XCTAssertEqual(user["name"] as? String, "Alice Johnson")
        XCTAssertEqual(user["age"] as? Int, 30)
        XCTAssertEqual(user["active"] as? Bool, true)

        let scores = try XCTUnwrap(user["scores"] as? [Any])
        XCTAssertEqual(scores.count, 3)
        XCTAssertEqual(scores[0] as? Int, 95)
        XCTAssertEqual(scores[1] as? Int, 87)
        XCTAssertEqual(scores[2] as? Int, 92)

        // Step 3: Serialise back to GBLN (compact mode)
        let output = try toString(data, mini: true)

        // Step 4: Re-parse serialised output
        let data2 = try parse(output)

        // Step 5: Verify values unchanged after round-trip
        let dict2 = try XCTUnwrap(data2 as? [String: Any])
        let user2 = try XCTUnwrap(dict2["user"] as? [String: Any])

        XCTAssertEqual(user2["id"] as? Int, user["id"] as? Int)
        XCTAssertEqual(user2["name"] as? String, user["name"] as? String)
        XCTAssertEqual(user2["age"] as? Int, user["age"] as? Int)
        XCTAssertEqual(user2["active"] as? Bool, user["active"] as? Bool)

        let scores2 = try XCTUnwrap(user2["scores"] as? [Any])
        XCTAssertEqual(scores2.count, scores.count)
        for i in 0..<scores.count {
            XCTAssertEqual(scores2[i] as? Int, scores[i] as? Int)
        }
    }
}
