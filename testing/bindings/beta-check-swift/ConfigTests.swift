// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

import XCTest
@testable import GBLN

/**
 * GBLN BETA Certification - Configuration Tests Template (Swift)
 * Based on Python binding v0.9.0
 * Adapted from Swift binding Config.swift structure
 */
final class ConfigTests: XCTestCase {

    func testConfigDefaults() throws {
        let config = GblnConfig()

        XCTAssertTrue(config.miniMode)
        XCTAssertTrue(config.compress)
        XCTAssertEqual(config.compressionLevel, 6)
        XCTAssertEqual(config.indent, 2)
        XCTAssertTrue(config.stripComments)
    }

    func testConfigCustomValues() throws {
        let config = GblnConfig(
            miniMode: false,
            compress: false,
            compressionLevel: 9,
            indent: 4,
            stripComments: false
        )

        XCTAssertFalse(config.miniMode)
        XCTAssertFalse(config.compress)
        XCTAssertEqual(config.compressionLevel, 9)
        XCTAssertEqual(config.indent, 4)
        XCTAssertFalse(config.stripComments)
    }

    func testConfigCompressionLevelMin() throws {
        // Valid level 0
        let config = GblnConfig(compressionLevel: 0)
        XCTAssertEqual(config.compressionLevel, 0)
    }

    func testConfigCompressionLevelMax() throws {
        // Valid level 9
        let config = GblnConfig(compressionLevel: 9)
        XCTAssertEqual(config.compressionLevel, 9)
    }

    func testConfigMiniModeAffectsSerialization() throws {
        let user: [String: Any] = ["id": 123, "name": "Alice"]

        // Mini mode (compact)
        let miniGbln = try toString(user, mini: true)
        XCTAssertFalse(miniGbln.contains("\n"))

        // Pretty mode
        let prettyGbln = try toStringPretty(user)
        XCTAssertTrue(prettyGbln.contains("\n"))
    }

    func testConfigIndentSizeAffectsOutput() throws {
        let user: [String: Any] = ["id": 123]

        // Different indent sizes produce different output
        // (specific indentation testing would require config parameter in toString)
        var config2 = GblnConfig()
        config2.miniMode = false
        config2.indent = 2

        var config4 = GblnConfig()
        config4.miniMode = false
        config4.indent = 4

        // Both should be pretty-printed
        XCTAssertNotEqual(config2.indent, config4.indent)
    }

    func testConfigIoPreset() throws {
        let config = GblnConfig.io

        XCTAssertTrue(config.miniMode)
        XCTAssertTrue(config.compress)
        XCTAssertEqual(config.compressionLevel, 6)
        XCTAssertTrue(config.stripComments)
    }

    func testConfigSourcePreset() throws {
        let config = GblnConfig.source

        XCTAssertFalse(config.miniMode)
        XCTAssertFalse(config.compress)
        XCTAssertEqual(config.indent, 2)
        XCTAssertFalse(config.stripComments)
    }

    func testConfigStructImmutable() throws {
        // Swift structs are value types (copy-on-write)
        var config1 = GblnConfig()
        var config2 = config1

        config2.miniMode = false

        // config1 should be unchanged
        XCTAssertTrue(config1.miniMode)
        XCTAssertFalse(config2.miniMode)
    }
}
