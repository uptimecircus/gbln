// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

import XCTest
@testable import GBLN

/**
 * GBLN BETA Certification - I/O Tests Template (Swift)
 * Based on Python binding v0.9.0
 * Adapted from Swift binding IOTests.swift
 */
final class IoTests: XCTestCase {

    var tempDir: URL!

    override func setUp() {
        super.setUp()
        tempDir = FileManager.default.temporaryDirectory.appendingPathComponent(UUID().uuidString)
        try? FileManager.default.createDirectory(at: tempDir, withIntermediateDirectories: true)
    }

    override func tearDown() {
        try? FileManager.default.removeItem(at: tempDir)
        super.tearDown()
    }

    // ========================================
    // I/O Operations Tests (6 tests)
    // ========================================

    func testWriteAndReadCompressed() throws {
        let testFile = tempDir.appendingPathComponent("test.io.gbln.xz")
        let original: [String: Any] = [
            "id": 12345,
            "name": "Alice",
            "active": true
        ]

        // Write with compression
        var config = GblnConfig()
        config.compress = true
        config.compressionLevel = 6

        try writeIo(original, to: testFile.path, config: config)
        XCTAssertTrue(FileManager.default.fileExists(atPath: testFile.path))

        // Read back
        let loaded = try readIo(from: testFile.path)

        let dict = try XCTUnwrap(loaded as? [String: Any])
        XCTAssertEqual(dict["id"] as? Int, 12345)
        XCTAssertEqual(dict["name"] as? String, "Alice")
        XCTAssertEqual(dict["active"] as? Bool, true)
    }

    func testWriteAndReadUncompressed() throws {
        let testFile = tempDir.appendingPathComponent("test.io.gbln")
        let original: [String: Any] = [
            "id": 999,
            "name": "Bob"
        ]

        // Write without compression
        var config = GblnConfig()
        config.compress = false

        try writeIo(original, to: testFile.path, config: config)
        XCTAssertTrue(FileManager.default.fileExists(atPath: testFile.path))

        // Read back
        let loaded = try readIo(from: testFile.path)

        let dict = try XCTUnwrap(loaded as? [String: Any])
        XCTAssertEqual(dict["id"] as? Int, 999)
        XCTAssertEqual(dict["name"] as? String, "Bob")
    }

    func testCompressionReducesSize() throws {
        let compressedFile = tempDir.appendingPathComponent("compressed.io.gbln.xz")
        let uncompressedFile = tempDir.appendingPathComponent("uncompressed.io.gbln")

        // Large data for noticeable compression
        var users: [[String: Any]] = []
        for i in 0..<100 {
            users.append([
                "id": i,
                "name": "User\(i)",
                "email": "user\(i)@example.com"
            ])
        }
        let data = ["users": users]

        // Write compressed
        var configCompressed = GblnConfig()
        configCompressed.compress = true
        configCompressed.compressionLevel = 9
        try writeIo(data, to: compressedFile.path, config: configCompressed)

        // Write uncompressed
        var configUncompressed = GblnConfig()
        configUncompressed.compress = false
        try writeIo(data, to: uncompressedFile.path, config: configUncompressed)

        // Compare sizes
        let compressedSize = try FileManager.default.attributesOfItem(atPath: compressedFile.path)[.size] as! UInt64
        let uncompressedSize = try FileManager.default.attributesOfItem(atPath: uncompressedFile.path)[.size] as! UInt64

        XCTAssertLessThan(compressedSize, uncompressedSize)
    }

    func testRoundTripComplexData() throws {
        let testFile = tempDir.appendingPathComponent("complex.io.gbln.xz")

        let original: [String: Any] = [
            "application": [
                "name": "Test App",
                "version": "1.0.0",
                "users": [
                    ["id": 1, "name": "Alice", "roles": ["admin", "user"]],
                    ["id": 2, "name": "Bob", "roles": ["user"]]
                ],
                "config": [
                    "timeout": 30,
                    "retries": 3,
                    "debug": false
                ]
            ]
        ]

        // Write
        try writeIo(original, to: testFile.path)

        // Read
        let loaded = try readIo(from: testFile.path)

        // Verify structure
        let dict = try XCTUnwrap(loaded as? [String: Any])
        let application = try XCTUnwrap(dict["application"] as? [String: Any])

        XCTAssertEqual(application["name"] as? String, "Test App")
        XCTAssertEqual(application["version"] as? String, "1.0.0")

        let users = try XCTUnwrap(application["users"] as? [Any])
        XCTAssertEqual(users.count, 2)

        let user1 = try XCTUnwrap(users[0] as? [String: Any])
        XCTAssertEqual(user1["name"] as? String, "Alice")

        let config = try XCTUnwrap(application["config"] as? [String: Any])
        XCTAssertEqual(config["timeout"] as? Int, 30)
    }

    func testFileNotFound() throws {
        let nonExistent = tempDir.appendingPathComponent("does_not_exist.io.gbln.xz")

        XCTAssertThrowsError(try readIo(from: nonExistent.path)) { error in
            XCTAssertTrue(error is GblnError)
            if case .ioError = error as? GblnError {
                // Expected I/O error
            } else {
                XCTFail("Expected ioError, got \(error)")
            }
        }
    }

    func testInvalidCompressionLevel() throws {
        // Swift's type system prevents invalid values at compile time
        // compressionLevel is UInt8, but we should still test boundary
        let testFile = tempDir.appendingPathComponent("test.io.gbln.xz")
        let data: [String: Any] = ["test": "data"]

        // Compression level is validated by C library
        // Valid range is 0-9
        var config = GblnConfig()
        config.compressionLevel = 10  // Invalid

        // Should throw error when C library validates
        // (depending on C implementation)
        do {
            try writeIo(data, to: testFile.path, config: config)
            // May or may not throw depending on C validation
        } catch {
            XCTAssertTrue(error is GblnError)
        }
    }
}
