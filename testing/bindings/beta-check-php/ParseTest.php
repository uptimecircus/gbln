<?php

// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

declare(strict_types=1);

/**
 * Parse Tests for GBLN PHP Binding (BETA v0.9.0 Certification #900)
 *
 * This template covers 24 parse tests:
 * - Primitive types (15): i8, i16, i32, i64, u8, u16, u32, u64, f32, f64, bool (t/f/true/false), null, string
 * - Error handling (4): invalid syntax, type mismatch, out of range, malformed input
 * - UTF-8 support (3): Unicode characters, emojis, multi-byte sequences
 * - Type validation (1): Type hint enforcement
 * - General Function Test (1): MANDATORY round-trip test
 *
 * Based on actual PHP binding test patterns from bindings/php/tests/ParserTest.php
 * PHP uses PHPUnit TestCase with assertSame, arrays for objects.
 */

namespace GBLN\Tests;

use GBLN\Parser;
use GBLN\Serialiser;
use GBLN\Exceptions\ParseException;
use PHPUnit\Framework\TestCase;

final class ParseTest extends TestCase
{
    // ========================================
    // Primitive Type Tests (15 tests)
    // ========================================

    public function testParseI8(): void
    {
        $result = Parser::parse('value<i8>(42)');
        $this->assertSame(42, $result['value']);

        $resultNeg = Parser::parse('value<i8>(-42)');
        $this->assertSame(-42, $resultNeg['value']);

        $resultMin = Parser::parse('value<i8>(-128)');
        $this->assertSame(-128, $resultMin['value']);

        $resultMax = Parser::parse('value<i8>(127)');
        $this->assertSame(127, $resultMax['value']);
    }

    public function testParseI16(): void
    {
        $result = Parser::parse('value<i16>(1000)');
        $this->assertSame(1000, $result['value']);

        $resultMin = Parser::parse('value<i16>(-32768)');
        $this->assertSame(-32768, $resultMin['value']);

        $resultMax = Parser::parse('value<i16>(32767)');
        $this->assertSame(32767, $resultMax['value']);
    }

    public function testParseI32(): void
    {
        $result = Parser::parse('value<i32>(100000)');
        $this->assertSame(100000, $result['value']);

        $resultMin = Parser::parse('value<i32>(-2147483648)');
        $this->assertSame(-2147483648, $resultMin['value']);

        $resultMax = Parser::parse('value<i32>(2147483647)');
        $this->assertSame(2147483647, $resultMax['value']);
    }

    public function testParseI64(): void
    {
        $result = Parser::parse('value<i64>(9223372036854775807)');
        $this->assertIsInt($result['value']);

        $resultNeg = Parser::parse('value<i64>(-9223372036854775808)');
        $this->assertIsInt($resultNeg['value']);
    }

    public function testParseU8(): void
    {
        $result = Parser::parse('value<u8>(255)');
        $this->assertSame(255, $result['value']);

        $resultZero = Parser::parse('value<u8>(0)');
        $this->assertSame(0, $resultZero['value']);
    }

    public function testParseU16(): void
    {
        $result = Parser::parse('value<u16>(65535)');
        $this->assertSame(65535, $result['value']);
    }

    public function testParseU32(): void
    {
        $result = Parser::parse('value<u32>(4294967295)');
        $this->assertIsInt($result['value']);
        $this->assertSame(4294967295, $result['value']);
    }

    public function testParseU64(): void
    {
        $result = Parser::parse('value<u64>(18446744073709551615)');
        $this->assertIsInt($result['value']);
    }

    public function testParseF32(): void
    {
        $result = Parser::parse('value<f32>(3.14159)');
        $this->assertIsFloat($result['value']);
        $this->assertEqualsWithDelta(3.14159, $result['value'], 0.00001);

        $resultNeg = Parser::parse('value<f32>(-2.71828)');
        $this->assertEqualsWithDelta(-2.71828, $resultNeg['value'], 0.00001);
    }

    public function testParseF64(): void
    {
        $result = Parser::parse('value<f64>(2.718281828459045)');
        $this->assertEqualsWithDelta(2.718281828459045, $result['value'], 0.000000000001);
    }

    public function testParseBooleanTrue(): void
    {
        $result1 = Parser::parse('value<b>(t)');
        $this->assertTrue($result1['value']);

        $result2 = Parser::parse('value<b>(true)');
        $this->assertTrue($result2['value']);
    }

    public function testParseBooleanFalse(): void
    {
        $result1 = Parser::parse('value<b>(f)');
        $this->assertFalse($result1['value']);

        $result2 = Parser::parse('value<b>(false)');
        $this->assertFalse($result2['value']);
    }

    public function testParseNull(): void
    {
        $result = Parser::parse('value<n>(null)');
        $this->assertNull($result['value']);

        $resultEmpty = Parser::parse('value<n>()');
        $this->assertNull($resultEmpty['value']);
    }

    public function testParseString(): void
    {
        $result16 = Parser::parse('name<s16>(Alice)');
        $this->assertSame('Alice', $result16['name']);

        $result64 = Parser::parse('description<s64>(This is a longer description)');
        $this->assertSame('This is a longer description', $result64['description']);

        $resultEmpty = Parser::parse('empty<s8>()');
        $this->assertSame('', $resultEmpty['empty']);
    }

    public function testParseStringWithSpaces(): void
    {
        $result = Parser::parse('message<s64>(Hello World from GBLN)');
        $this->assertSame('Hello World from GBLN', $result['message']);
    }

    // ========================================
    // Error Handling Tests (4 tests)
    // ========================================

    public function testErrorInvalidSyntax(): void
    {
        $this->expectException(ParseException::class);
        Parser::parse('invalid{syntax');
    }

    public function testErrorTypeMismatch(): void
    {
        $this->expectException(ParseException::class);
        Parser::parse('value<i32>(not_a_number)');
    }

    public function testErrorOutOfRange(): void
    {
        $this->expectException(ParseException::class);
        Parser::parse('value<i8>(999)');
    }

    public function testErrorMalformed(): void
    {
        $this->expectException(ParseException::class);
        Parser::parse('value<i32>(42');
    }

    // ========================================
    // UTF-8 Support Tests (3 tests)
    // ========================================

    public function testUtf8Unicode(): void
    {
        $result = Parser::parse('city<s16>(北京)');
        $this->assertSame('北京', $result['city']);

        $resultDe = Parser::parse('city<s16>(München)');
        $this->assertSame('München', $resultDe['city']);
    }

    public function testUtf8Emoji(): void
    {
        $result = Parser::parse('greeting<s32>(Hello 👋 World 🌍)');
        $this->assertSame('Hello 👋 World 🌍', $result['greeting']);
    }

    public function testUtf8Multibyte(): void
    {
        $result = Parser::parse('mixed<s64>(ASCII + UTF-8: café, naïve, 日本語)');
        $this->assertSame('ASCII + UTF-8: café, naïve, 日本語', $result['mixed']);
    }

    // ========================================
    // Type Validation Test (1 test)
    // ========================================

    public function testTypeValidation(): void
    {
        $this->expectException(ParseException::class);
        Parser::parse('value<i8>(3.14)');
    }

    // ========================================
    // MANDATORY: General Function Test (1 test)
    // ========================================

    public function testGeneralFunctionMandatory(): void
    {
        $inputGbln = <<<GBLN
        user{
            id<u32>(12345)
            name<s64>(Alice Johnson)
            age<i8>(30)
            active<b>(true)
            scores<u8>[95 87 92]
        }
        GBLN;

        // Step 1: Parse GBLN input
        $data = Parser::parse($inputGbln);
        $this->assertIsArray($data);

        // Step 2: Access parsed data
        $this->assertIsArray($data['user']);
        $this->assertSame(12345, $data['user']['id']);
        $this->assertSame('Alice Johnson', $data['user']['name']);
        $this->assertSame(30, $data['user']['age']);
        $this->assertTrue($data['user']['active']);

        $this->assertIsArray($data['user']['scores']);
        $this->assertCount(3, $data['user']['scores']);
        $this->assertSame(95, $data['user']['scores'][0]);
        $this->assertSame(87, $data['user']['scores'][1]);
        $this->assertSame(92, $data['user']['scores'][2]);

        // Step 3: Serialize back to GBLN
        $outputGbln = Serialiser::toString($data);
        $this->assertNotEmpty($outputGbln);

        // Step 4: Parse again
        $reparsedData = Parser::parse($outputGbln);
        $this->assertIsArray($reparsedData);

        // Step 5: Verify data integrity (round-trip)
        $this->assertSame(12345, $reparsedData['user']['id']);
        $this->assertSame('Alice Johnson', $reparsedData['user']['name']);
        $this->assertSame(30, $reparsedData['user']['age']);
        $this->assertTrue($reparsedData['user']['active']);

        $this->assertCount(3, $reparsedData['user']['scores']);
        $this->assertSame(95, $reparsedData['user']['scores'][0]);
        $this->assertSame(87, $reparsedData['user']['scores'][1]);
        $this->assertSame(92, $reparsedData['user']['scores'][2]);
    }
}
