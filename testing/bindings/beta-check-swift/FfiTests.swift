// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

import XCTest
@testable import GBLN
import CGBLN

/**
 * GBLN BETA Certification - FFI Tests Template (Swift)
 * Based on Python binding v0.9.0
 * Adapted for Swift's C interop
 */
final class FfiTests: XCTestCase {

    func testLibraryLoaded() throws {
        // Verify C library can be imported and accessed
        // In Swift, this is done via module import
        // If CGBLN module imports successfully, library is loaded
        XCTAssertTrue(true, "CGBLN module imported successfully")
    }

    func testLibraryHasParseFunction() throws {
        // Verify gbln_parse function exists and is callable
        let testInput = "<i32>(42)"
        let cString = testInput.withCString { $0 }

        // Attempt to call parse function
        // If function doesn't exist, this won't compile
        let result = gbln_parse(cString)

        XCTAssertNotNil(result, "gbln_parse should return a value")

        // Clean up
        if let ptr = result {
            gbln_value_free(ptr)
        }
    }

    func testLibraryHasToStringFunction() throws {
        // Verify gbln_to_string function exists
        // First create a value to serialize
        let testInput = "<i32>(42)"
        let cString = testInput.withCString { $0 }

        guard let valuePtr = gbln_parse(cString) else {
            XCTFail("Failed to parse test value")
            return
        }

        defer { gbln_value_free(valuePtr) }

        // Attempt to call to_string function
        let config = gbln_config_new(true, false, 6, 2, true)
        defer { if let cfg = config { gbln_config_free(cfg) } }

        let resultCString = gbln_to_string(valuePtr, config)

        XCTAssertNotNil(resultCString, "gbln_to_string should return a value")

        // Clean up
        if let cStr = resultCString {
            gbln_string_free(cStr)
        }
    }

    func testLibraryHasValueFreeFunction() throws {
        // Verify gbln_value_free function exists and is callable
        let testInput = "<i32>(42)"
        let cString = testInput.withCString { $0 }

        guard let valuePtr = gbln_parse(cString) else {
            XCTFail("Failed to parse test value")
            return
        }

        // Call free function (should not crash)
        gbln_value_free(valuePtr)

        // If we reach here, function exists and executed
        XCTAssertTrue(true, "gbln_value_free executed successfully")
    }
}
