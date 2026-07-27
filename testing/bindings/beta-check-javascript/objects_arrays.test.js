// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

/**
 * GBLN BETA Certification - Objects & Arrays Tests Template (JavaScript)
 * Based on Python binding v0.9.0
 */

import { strict as assert } from 'assert';
import { parse, toString, toStringPretty } from '../src/index.js';

// Object Parsing Tests (3 tests)

export function testParseSimpleObject() {
    const gbln = 'user{id<u32>(123)name<s64>(Alice)}';
    const result = parse(gbln);

    assert.ok(typeof result === 'object');
    assert.ok('user' in result);
    assert.strictEqual(result.user.id, 123);
    assert.strictEqual(result.user.name, 'Alice');
}

export function testParseNestedObjects() {
    const gbln = 'response{status<u16>(200)data{user{id<u32>(456)name<s32>(Bob)}}}';
    const result = parse(gbln);

    assert.strictEqual(result.response.status, 200);
    assert.strictEqual(result.response.data.user.id, 456);
    assert.strictEqual(result.response.data.user.name, 'Bob');
}

export function testParseEmptyObject() {
    const gbln = 'empty{}';
    const result = parse(gbln);

    assert.ok(typeof result.empty === 'object');
    assert.strictEqual(Object.keys(result.empty).length, 0);
}

// Array Parsing Tests (3 tests)

export function testParseSimpleArray() {
    const gbln = 'tags<s16>[rust python golang]';
    const result = parse(gbln);

    assert.ok(Array.isArray(result.tags));
    assert.deepStrictEqual(result.tags, ['rust', 'python', 'golang']);
}

export function testParseObjectArray() {
    const gbln = 'users[{id<u32>(1)name<s32>(Alice)}{id<u32>(2)name<s32>(Bob)}]';
    const result = parse(gbln);

    assert.ok(Array.isArray(result.users));
    assert.strictEqual(result.users.length, 2);
    assert.strictEqual(result.users[0].id, 1);
    assert.strictEqual(result.users[0].name, 'Alice');
    assert.strictEqual(result.users[1].id, 2);
    assert.strictEqual(result.users[1].name, 'Bob');
}

export function testParseEmptyArray() {
    const gbln = 'empty<u32>[]';
    const result = parse(gbln);

    assert.ok(Array.isArray(result.empty));
    assert.strictEqual(result.empty.length, 0);
}

// Object Creation Tests (2 tests)

export function testCreateSimpleObject() {
    const input = 'user{id<u32>(789)name<s64>(Charlie)active<b>(true)}';
    const value = parse(input);
    const gbln = toString(value);
    const result = parse(gbln);

    assert.strictEqual(result.user.id, 789);
    assert.strictEqual(result.user.name, 'Charlie');
    assert.strictEqual(result.user.active, true);
}

export function testCreateNestedObjects() {
    const input = 'config{server{host<s64>(localhost)port<u16>(8080)ssl<b>(false)}database{host<s64>(db.example.com)port<u16>(5432)}}';
    const value = parse(input);
    const gbln = toString(value);
    const result = parse(gbln);

    assert.strictEqual(result.config.server.host, 'localhost');
    assert.strictEqual(result.config.server.port, 8080);
    assert.strictEqual(result.config.server.ssl, false);
    assert.strictEqual(result.config.database.host, 'db.example.com');
    assert.strictEqual(result.config.database.port, 5432);
}

// Array Creation Tests (2 tests)

export function testCreateSimpleArray() {
    const input = 'numbers<u8>[1 2 3 4 5]';
    const value = parse(input);
    const gbln = toString(value);
    const result = parse(gbln);

    assert.deepStrictEqual(result.numbers, [1, 2, 3, 4, 5]);
}

export function testCreateObjectArray() {
    const input = 'employees[{id<u32>(1)name<s32>(Alice)department<s32>(Engineering)}{id<u32>(2)name<s32>(Bob)department<s32>(Sales)}{id<u32>(3)name<s32>(Charlie)department<s32>(Marketing)}]';
    const value = parse(input);
    const gbln = toString(value);
    const result = parse(gbln);

    assert.strictEqual(result.employees.length, 3);
    assert.strictEqual(result.employees[0].name, 'Alice');
    assert.strictEqual(result.employees[1].department, 'Sales');
    assert.strictEqual(result.employees[2].id, 3);
}

// Mixed Types Test (1 test)

export function testMixedTypes() {
    const input = 'mixed{int<u32>(42)float<f32>(3.14)string<s32>(hello)bool<b>(true)null<n>()array<u8>[1 2 3]object{nested<s16>(value)}}';
    const value = parse(input);
    const gbln = toString(value);
    const result = parse(gbln);

    assert.strictEqual(result.mixed.int, 42);
    assert.ok(Math.abs(result.mixed.float - 3.14) < 0.01);
    assert.strictEqual(result.mixed.string, 'hello');
    assert.strictEqual(result.mixed.bool, true);
    assert.strictEqual(result.mixed.null, null);
    assert.deepStrictEqual(result.mixed.array, [1, 2, 3]);
    assert.strictEqual(result.mixed.object.nested, 'value');
}

// Pretty Printing Test (1 test)

export function testPrettyPrinting() {
    const input = 'server{host<s64>(localhost)port<u16>(8080)endpoints<s32>[/api /health /metrics]}';
    const value = parse(input);
    const pretty = toStringPretty(value);

    assert.ok(pretty.includes('\n'));
    const result = parse(pretty);
    assert.strictEqual(result.server.port, 8080);
}

// Round-trip Test (1 test)

export function testRoundTripComplex() {
    const input = 'application{name<s64>(GBLN Test)version<s16>(1.0.0)features{parsing<b>(true)serialization<b>(true)validation<b>(true)}supported_types<s16>[int float string bool null array object]limits{max_string<u16>(1024)max_int<u64>(9223372036854775807)}}';
    const value = parse(input);
    const gbln = toString(value);
    const result = parse(gbln);

    assert.strictEqual(result.application.name, 'GBLN Test');
    assert.strictEqual(result.application.version, '1.0.0');
    assert.strictEqual(result.application.features.parsing, true);
    assert.strictEqual(result.application.supported_types.length, 7);
    assert.strictEqual(result.application.limits.max_string, 1024);
}

// Unicode Test (1 test)

export function testUnicodeStrings() {
    const input = 'greetings{english<s16>(Hello)german<s16>(Hallo)japanese<s32>(こんにちは)emoji<s32>(Hello 👋 World 🌍)}';
    const value = parse(input);
    const gbln = toString(value);
    const result = parse(gbln);

    assert.strictEqual(result.greetings.english, 'Hello');
    assert.strictEqual(result.greetings.german, 'Hallo');
    assert.strictEqual(result.greetings.japanese, 'こんにちは');
    assert.strictEqual(result.greetings.emoji, 'Hello 👋 World 🌍');
}

// Test Runner

const tests = {
    'Parse simple object': testParseSimpleObject,
    'Parse nested objects': testParseNestedObjects,
    'Parse empty object': testParseEmptyObject,
    'Parse simple array': testParseSimpleArray,
    'Parse object array': testParseObjectArray,
    'Parse empty array': testParseEmptyArray,
    'Create simple object': testCreateSimpleObject,
    'Create nested objects': testCreateNestedObjects,
    'Create simple array': testCreateSimpleArray,
    'Create object array': testCreateObjectArray,
    'Mixed types': testMixedTypes,
    'Pretty printing': testPrettyPrinting,
    'Round-trip complex': testRoundTripComplex,
    'Unicode strings': testUnicodeStrings
};

let passed = 0;
let failed = 0;

console.log('🧪 GBLN JavaScript Objects & Arrays Tests\n');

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
