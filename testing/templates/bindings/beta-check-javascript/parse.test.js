// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

/**
 * GBLN BETA Certification - Parse Tests Template (JavaScript)
 * Based on Python binding v0.9.0 (45/45 tests passing)
 *
 * Adapted for JavaScript/Node.js idioms:
 * - Node.js test runner or Jest/Mocha
 * - ES modules (import/export)
 * - JavaScript type system (Number for all numerics)
 * - throw/catch for exceptions
 *
 * NOTE: JavaScript is FS-DISABLED (WASM-based)
 * Total tests: 41 (no I/O tests)
 */

import { strict as assert } from 'assert';
import { parse, toString } from '../src/index.js';

// ========================================
// Primitive Parsing Tests (11 tests)
// ========================================

export function testParseIntegerI32() {
    const result = parse('<i32>(42)');
    const value = Object.values(result)[0];
    assert.strictEqual(value, 42);
}

export function testParseIntegerNegative() {
    const result = parse('<i32>(-123)');
    const value = Object.values(result)[0];
    assert.strictEqual(value, -123);
}

export function testParseIntegerU32() {
    const result = parse('<u32>(12345)');
    const value = Object.values(result)[0];
    assert.strictEqual(value, 12345);
}

export function testParseFloatF32() {
    const result = parse('<f32>(3.14)');
    const value = Object.values(result)[0];
    assert.ok(Math.abs(value - 3.14) < 0.01);
}

export function testParseFloatF64() {
    const result = parse('<f64>(3.141592653589793)');
    const value = Object.values(result)[0];
    assert.ok(Math.abs(value - 3.141592653589793) < 0.0000001);
}

export function testParseString() {
    const result = parse('<s32>(Hello World)');
    const value = Object.values(result)[0];
    assert.strictEqual(value, 'Hello World');
}

export function testParseBoolTrue() {
    const result = parse('<b>(t)');
    const value = Object.values(result)[0];
    assert.strictEqual(value, true);
}

export function testParseBoolFalse() {
    const result = parse('<b>(f)');
    const value = Object.values(result)[0];
    assert.strictEqual(value, false);
}

export function testParseBoolVerboseTrue() {
    const result = parse('<b>(true)');
    const value = Object.values(result)[0];
    assert.strictEqual(value, true);
}

export function testParseBoolVerboseFalse() {
    const result = parse('<b>(false)');
    const value = Object.values(result)[0];
    assert.strictEqual(value, false);
}

export function testParseNull() {
    const result = parse('<n>()');
    const value = Object.values(result)[0];
    assert.strictEqual(value, null);
}

// ========================================
// Error Handling Tests (6 tests)
// ========================================

export function testParseInvalidSyntax() {
    assert.throws(() => {
        parse('<i32>(not_a_number)');
    }, Error);
}

export function testParseEmptyString() {
    assert.throws(() => {
        parse('');
    }, Error);
}

export function testParseUnterminated() {
    assert.throws(() => {
        parse('<i32>(42');
    }, Error);
}

export function testParseInvalidTypeHint() {
    assert.throws(() => {
        parse('<invalid>(42)');
    }, Error);
}

export function testParseIntegerOutOfRangeI8() {
    assert.throws(() => {
        parse('<i8>(999)'); // i8 max is 127
    }, Error);
}

export function testParseStringTooLong() {
    const longString = 'x'.repeat(100);
    assert.throws(() => {
        parse(`<s8>(${longString})`); // s8 max is 8 chars
    }, Error);
}

// ========================================
// UTF-8 Support Tests (3 tests)
// ========================================

export function testParseUtf8String() {
    const result = parse('<s32>(Привет мир)');
    const value = Object.values(result)[0];
    assert.strictEqual(value, 'Привет мир');
}

export function testParseEmoji() {
    const result = parse('<s16>(Hello 🔥)');
    const value = Object.values(result)[0];
    assert.strictEqual(value, 'Hello 🔥');
}

export function testParseChinese() {
    const result = parse('<s16>(北京)');
    const value = Object.values(result)[0];
    assert.strictEqual(value, '北京');
}

// ========================================
// Type Validation Tests (3 tests)
// ========================================

export function testParseNullRaisesTypeError() {
    assert.throws(() => {
        parse(null);
    }, TypeError);
}

export function testParseIntRaisesTypeError() {
    assert.throws(() => {
        parse(42);
    }, TypeError);
}

export function testParseBytesRaisesTypeError() {
    assert.throws(() => {
        const buffer = Buffer.from('<i32>(42)');
        parse(buffer);
    }, TypeError);
}

// ========================================
// General Function Test (MANDATORY)
// ========================================

export function testGeneralFunction() {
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
    const inputGbln = `
        user{
            id<u32>(12345)
            name<s64>(Alice Johnson)
            age<i8>(30)
            active<b>(true)
            scores<u8>[95 87 92]
        }
    `;

    // Step 1: Parse
    const data = parse(inputGbln);

    // Step 2: Verify values with correct types
    assert.strictEqual(data.user.id, 12345);
    assert.strictEqual(data.user.name, 'Alice Johnson');
    assert.strictEqual(data.user.age, 30);
    assert.strictEqual(data.user.active, true);
    assert.deepStrictEqual(data.user.scores, [95, 87, 92]);

    // Step 3: Serialise back to GBLN (compact mode)
    const output = toString(data);

    // Step 4: Re-parse serialised output
    const data2 = parse(output);

    // Step 5: Verify values unchanged after round-trip
    assert.strictEqual(data2.user.id, data.user.id);
    assert.strictEqual(data2.user.name, data.user.name);
    assert.strictEqual(data2.user.age, data.user.age);
    assert.strictEqual(data2.user.active, data.user.active);
    assert.deepStrictEqual(data2.user.scores, data.user.scores);
}

// ========================================
// Test Runner
// ========================================

const tests = {
    'Parse integer i32': testParseIntegerI32,
    'Parse integer negative': testParseIntegerNegative,
    'Parse integer u32': testParseIntegerU32,
    'Parse float f32': testParseFloatF32,
    'Parse float f64': testParseFloatF64,
    'Parse string': testParseString,
    'Parse bool true': testParseBoolTrue,
    'Parse bool false': testParseBoolFalse,
    'Parse bool verbose true': testParseBoolVerboseTrue,
    'Parse bool verbose false': testParseBoolVerboseFalse,
    'Parse null': testParseNull,
    'Parse invalid syntax': testParseInvalidSyntax,
    'Parse empty string': testParseEmptyString,
    'Parse unterminated': testParseUnterminated,
    'Parse invalid type hint': testParseInvalidTypeHint,
    'Parse integer out of range i8': testParseIntegerOutOfRangeI8,
    'Parse string too long': testParseStringTooLong,
    'Parse UTF-8 string': testParseUtf8String,
    'Parse emoji': testParseEmoji,
    'Parse Chinese': testParseChinese,
    'Parse null raises TypeError': testParseNullRaisesTypeError,
    'Parse int raises TypeError': testParseIntRaisesTypeError,
    'Parse bytes raises TypeError': testParseBytesRaisesTypeError,
    'General Function Test': testGeneralFunction
};

let passed = 0;
let failed = 0;

console.log('🧪 GBLN JavaScript Parse Tests\n');

for (const [name, fn] of Object.entries(tests)) {
    try {
        fn();
        console.log(`✅ ${name}`);
        passed++;
    } catch (e) {
        console.log(`❌ ${name}`);
        console.log(`   Error: ${e.message}`);
        failed++;
    }
}

console.log(`\n📊 Results: ${passed} passed, ${failed} failed`);

if (failed > 0) {
    process.exit(1);
}
