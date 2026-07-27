<?php

// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

declare(strict_types=1);

namespace GBLN\Tests;

use GBLN\Parser;
use GBLN\Serialiser;
use PHPUnit\Framework\TestCase;

final class ObjectArrayTest extends TestCase
{
    public function testParseNestedObject(): void
    {
        $gbln = 'user{id<u32>(12345)profile{name<s64>(Alice Johnson)age<i8>(30)location{city<s32>(San Francisco)country<s16>(USA)}}}';
        $result = Parser::parse($gbln);

        $this->assertSame(12345, $result['user']['id']);
        $this->assertSame('Alice Johnson', $result['user']['profile']['name']);
        $this->assertSame(30, $result['user']['profile']['age']);
        $this->assertSame('San Francisco', $result['user']['profile']['location']['city']);
        $this->assertSame('USA', $result['user']['profile']['location']['country']);
    }

    public function testParseEmptyObject(): void
    {
        $result = Parser::parse('empty{}');
        $this->assertIsArray($result['empty']);
        $this->assertEmpty($result['empty']);
    }

    public function testParseComplexObject(): void
    {
        $gbln = 'company{name<s64>(Tech Corp)employees<u16>(150)active<b>(true)departments{engineering<u8>(80)sales<u8>(40)hr<u8>(30)}ceo{name<s32>(John Doe)age<i8>(45)}}';
        $result = Parser::parse($gbln);

        $this->assertSame('Tech Corp', $result['company']['name']);
        $this->assertSame(150, $result['company']['employees']);
        $this->assertTrue($result['company']['active']);
        $this->assertSame(80, $result['company']['departments']['engineering']);
        $this->assertSame('John Doe', $result['company']['ceo']['name']);
    }

    public function testParseObjectAllTypes(): void
    {
        $gbln = 'data{int8<i8>(-42)uint32<u32>(4294967295)float<f32>(3.14)text<s32>(Hello World)flag<b>(true)nothing<n>(null)}';
        $result = Parser::parse($gbln);

        $this->assertSame(-42, $result['data']['int8']);
        $this->assertSame(4294967295, $result['data']['uint32']);
        $this->assertEqualsWithDelta(3.14, $result['data']['float'], 0.01);
        $this->assertSame('Hello World', $result['data']['text']);
        $this->assertTrue($result['data']['flag']);
        $this->assertNull($result['data']['nothing']);
    }

    public function testParseTypedArray(): void
    {
        $result = Parser::parse('numbers<u8>[1 2 3 4 5]');
        $this->assertCount(5, $result['numbers']);
        $this->assertSame(1, $result['numbers'][0]);
        $this->assertSame(5, $result['numbers'][4]);
    }

    public function testParseMixedArray(): void
    {
        $result = Parser::parse('mixed[<i32>(42) <s16>(hello) <b>(true) <n>(null)]');
        $this->assertCount(4, $result['mixed']);
        $this->assertSame(42, $result['mixed'][0]);
        $this->assertSame('hello', $result['mixed'][1]);
        $this->assertTrue($result['mixed'][2]);
        $this->assertNull($result['mixed'][3]);
    }

    public function testParseEmptyArray(): void
    {
        $result = Parser::parse('empty<i32>[]');
        $this->assertIsArray($result['empty']);
        $this->assertEmpty($result['empty']);
    }

    public function testParseNestedArrays(): void
    {
        $gbln = 'matrix{row1<i32>[1 2 3]row2<i32>[4 5 6]row3<i32>[7 8 9]}';
        $result = Parser::parse($gbln);

        $this->assertCount(3, $result['matrix']['row1']);
        $this->assertSame(1, $result['matrix']['row1'][0]);
        $this->assertSame(6, $result['matrix']['row2'][2]);
    }

    public function testCreateObjectProgrammatically(): void
    {
        $user = [
            'id' => 12345,
            'name' => 'Alice Johnson',
            'age' => 30,
            'active' => true
        ];

        $gbln = Serialiser::toString($user);
        $this->assertNotEmpty($gbln);

        $reparsed = Parser::parse($gbln);
        $this->assertSame(12345, $reparsed['id']);
        $this->assertSame('Alice Johnson', $reparsed['name']);
    }

    public function testCreateNestedObject(): void
    {
        $profile = [
            'name' => 'Alice',
            'location' => [
                'city' => 'San Francisco',
                'country' => 'USA'
            ]
        ];

        $gbln = Serialiser::toString($profile);
        $reparsed = Parser::parse($gbln);
        $this->assertSame('San Francisco', $reparsed['location']['city']);
    }

    public function testCreateArray(): void
    {
        $numbers = [1, 2, 3, 4, 5];
        $gbln = Serialiser::toString($numbers);
        $reparsed = Parser::parse($gbln);
        $this->assertCount(5, $reparsed);
    }

    public function testCreateMixedArray(): void
    {
        $mixed = [42, 'hello', true, null];
        $gbln = Serialiser::toString($mixed);
        $reparsed = Parser::parse($gbln);
        $this->assertCount(4, $reparsed);
    }

    public function testRoundTripComplex(): void
    {
        $gbln = 'company{name<s64>(Tech Corp)employees<u16>(150)departments[{name<s32>(Engineering)headcount<u8>(80)}{name<s32>(Sales)headcount<u8>(40)}]}';
        $data = Parser::parse($gbln);

        $this->assertSame('Tech Corp', $data['company']['name']);
        $this->assertCount(2, $data['company']['departments']);

        $output = Serialiser::toString($data);
        $reparsed = Parser::parse($output);
        $this->assertSame('Tech Corp', $reparsed['company']['name']);
    }
}
