<?php

// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

declare(strict_types=1);

namespace GBLN\Tests;

use GBLN\Parser;
use GBLN\Serialiser;
use GBLN\Exceptions\ParseException;
use PHPUnit\Framework\TestCase;

final class FfiTest extends TestCase
{
    public function testLoadLibrary(): void
    {
        $result = Parser::parse('test<i32>(42)');
        $this->assertSame(42, $result['test']);
    }

    public function testFfiCallParse(): void
    {
        $gbln = 'user{id<u32>(12345)name<s64>(Alice)}';
        $result = Parser::parse($gbln);

        $this->assertIsArray($result);
        $this->assertSame(12345, $result['user']['id']);
        $this->assertSame('Alice', $result['user']['name']);
    }

    public function testFfiCallSerialise(): void
    {
        $user = [
            'id' => 12345,
            'name' => 'Alice'
        ];

        $gbln = Serialiser::toString($user);

        $this->assertNotEmpty($gbln);
        $this->assertStringContainsString('id', $gbln);
        $this->assertStringContainsString('12345', $gbln);
        $this->assertStringContainsString('Alice', $gbln);
    }

    public function testFfiErrorHandling(): void
    {
        $this->expectException(ParseException::class);
        Parser::parse('invalid{syntax');
    }
}
