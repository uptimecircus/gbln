#!/usr/bin/env perl

# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

use strict;
use warnings;
use Test::More tests => 24;
use Test::Exception;

use GBLN;

# Parse Tests for GBLN Perl Binding (BETA v0.9.0 Certification #900)
# 24 tests: primitives (15), errors (4), UTF-8 (3), validation (1), general function (1)

# ========================================
# Primitive Type Tests (15 tests)
# ========================================

subtest 'Parse i8' => sub {
    plan tests => 4;
    my $result = GBLN::parse('value<i8>(42)');
    is($result->{value}, 42, 'i8 positive');

    $result = GBLN::parse('value<i8>(-42)');
    is($result->{value}, -42, 'i8 negative');

    $result = GBLN::parse('value<i8>(-128)');
    is($result->{value}, -128, 'i8 min');

    $result = GBLN::parse('value<i8>(127)');
    is($result->{value}, 127, 'i8 max');
};

subtest 'Parse i16' => sub {
    plan tests => 3;
    my $result = GBLN::parse('value<i16>(1000)');
    is($result->{value}, 1000, 'i16 value');

    $result = GBLN::parse('value<i16>(-32768)');
    is($result->{value}, -32768, 'i16 min');

    $result = GBLN::parse('value<i16>(32767)');
    is($result->{value}, 32767, 'i16 max');
};

subtest 'Parse i32' => sub {
    plan tests => 3;
    my $result = GBLN::parse('value<i32>(100000)');
    is($result->{value}, 100000, 'i32 value');

    $result = GBLN::parse('value<i32>(-2147483648)');
    is($result->{value}, -2147483648, 'i32 min');

    $result = GBLN::parse('value<i32>(2147483647)');
    is($result->{value}, 2147483647, 'i32 max');
};

subtest 'Parse i64' => sub {
    plan tests => 2;
    my $result = GBLN::parse('value<i64>(9223372036854775807)');
    ok(defined $result->{value}, 'i64 positive');

    $result = GBLN::parse('value<i64>(-9223372036854775808)');
    ok(defined $result->{value}, 'i64 negative');
};

subtest 'Parse u8' => sub {
    plan tests => 2;
    my $result = GBLN::parse('value<u8>(255)');
    is($result->{value}, 255, 'u8 max');

    $result = GBLN::parse('value<u8>(0)');
    is($result->{value}, 0, 'u8 zero');
};

subtest 'Parse u16' => sub {
    plan tests => 1;
    my $result = GBLN::parse('value<u16>(65535)');
    is($result->{value}, 65535, 'u16 max');
};

subtest 'Parse u32' => sub {
    plan tests => 1;
    my $result = GBLN::parse('value<u32>(4294967295)');
    is($result->{value}, 4294967295, 'u32 max');
};

subtest 'Parse u64' => sub {
    plan tests => 1;
    my $result = GBLN::parse('value<u64>(18446744073709551615)');
    ok(defined $result->{value}, 'u64 value');
};

subtest 'Parse f32' => sub {
    plan tests => 2;
    my $result = GBLN::parse('value<f32>(3.14159)');
    cmp_ok(abs($result->{value} - 3.14159), '<', 0.00001, 'f32 positive');

    $result = GBLN::parse('value<f32>(-2.71828)');
    cmp_ok(abs($result->{value} - (-2.71828)), '<', 0.00001, 'f32 negative');
};

subtest 'Parse f64' => sub {
    plan tests => 1;
    my $result = GBLN::parse('value<f64>(2.718281828459045)');
    cmp_ok(abs($result->{value} - 2.718281828459045), '<', 0.000000000001, 'f64 value');
};

subtest 'Parse boolean true' => sub {
    plan tests => 2;
    my $result = GBLN::parse('value<b>(t)');
    ok($result->{value}, 'bool t');

    $result = GBLN::parse('value<b>(true)');
    ok($result->{value}, 'bool true');
};

subtest 'Parse boolean false' => sub {
    plan tests => 2;
    my $result = GBLN::parse('value<b>(f)');
    ok(!$result->{value}, 'bool f');

    $result = GBLN::parse('value<b>(false)');
    ok(!$result->{value}, 'bool false');
};

subtest 'Parse null' => sub {
    plan tests => 2;
    my $result = GBLN::parse('value<n>(null)');
    is($result->{value}, undef, 'null keyword');

    $result = GBLN::parse('value<n>()');
    is($result->{value}, undef, 'null empty');
};

subtest 'Parse string' => sub {
    plan tests => 3;
    my $result = GBLN::parse('name<s16>(Alice)');
    is($result->{name}, 'Alice', 's16');

    $result = GBLN::parse('description<s64>(This is a longer description)');
    is($result->{description}, 'This is a longer description', 's64');

    $result = GBLN::parse('empty<s8>()');
    is($result->{empty}, '', 'empty string');
};

subtest 'Parse string with spaces' => sub {
    plan tests => 1;
    my $result = GBLN::parse('message<s64>(Hello World from GBLN)');
    is($result->{message}, 'Hello World from GBLN', 'string with spaces');
};

# ========================================
# Error Handling Tests (4 tests)
# ========================================

subtest 'Error: Invalid syntax' => sub {
    plan tests => 2;
    dies_ok { GBLN::parse('invalid{syntax') } 'missing brace';
    dies_ok { GBLN::parse('missing<i32>') } 'missing value';
};

subtest 'Error: Type mismatch' => sub {
    plan tests => 2;
    dies_ok { GBLN::parse('value<i32>(not_a_number)') } 'string in int';
    dies_ok { GBLN::parse('value<b>(123)') } 'int in bool';
};

subtest 'Error: Out of range' => sub {
    plan tests => 2;
    dies_ok { GBLN::parse('value<i8>(999)') } 'i8 overflow';
    dies_ok { GBLN::parse('value<u8>(-1)') } 'unsigned negative';
};

subtest 'Error: Malformed' => sub {
    plan tests => 2;
    dies_ok { GBLN::parse('value<i32>(42') } 'missing paren';
    dies_ok { GBLN::parse('value<i32>42)') } 'missing open paren';
};

# ========================================
# UTF-8 Support Tests (3 tests)
# ========================================

subtest 'UTF-8: Unicode' => sub {
    plan tests => 2;
    my $result = GBLN::parse('city<s16>(北京)');
    is($result->{city}, '北京', 'Chinese chars');

    $result = GBLN::parse('city<s16>(München)');
    is($result->{city}, 'München', 'German umlauts');
};

subtest 'UTF-8: Emoji' => sub {
    plan tests => 1;
    my $result = GBLN::parse('greeting<s32>(Hello 👋 World 🌍)');
    is($result->{greeting}, 'Hello 👋 World 🌍', 'emoji');
};

subtest 'UTF-8: Multibyte' => sub {
    plan tests => 1;
    my $result = GBLN::parse('mixed<s64>(ASCII + UTF-8: café, naïve, 日本語)');
    is($result->{mixed}, 'ASCII + UTF-8: café, naïve, 日本語', 'mixed');
};

# ========================================
# Type Validation Test (1 test)
# ========================================

subtest 'Type validation' => sub {
    plan tests => 2;
    dies_ok { GBLN::parse('value<i8>(3.14)') } 'float in int';
    dies_ok { GBLN::parse('value<f32>(text)') } 'text in float';
};

# ========================================
# MANDATORY: General Function Test (1 test)
# ========================================

subtest 'MANDATORY: General Function Test' => sub {
    plan tests => 13;

    my $input_gbln = 'user{id<u32>(12345)name<s64>(Alice Johnson)age<i8>(30)active<b>(true)scores<u8>[95 87 92]}';

    # Step 1: Parse
    my $data = GBLN::parse($input_gbln);
    ok(ref($data) eq 'HASH', 'parsed to hash');

    # Step 2: Access
    ok(ref($data->{user}) eq 'HASH', 'user is hash');
    is($data->{user}{id}, 12345, 'id correct');
    is($data->{user}{name}, 'Alice Johnson', 'name correct');
    is($data->{user}{age}, 30, 'age correct');
    ok($data->{user}{active}, 'active true');

    ok(ref($data->{user}{scores}) eq 'ARRAY', 'scores is array');
    is(scalar @{$data->{user}{scores}}, 3, 'scores length');
    is($data->{user}{scores}[0], 95, 'score 0');
    is($data->{user}{scores}[1], 87, 'score 1');
    is($data->{user}{scores}[2], 92, 'score 2');

    # Step 3-5: Round-trip
    my $output = GBLN::to_string($data);
    ok(defined $output && length($output) > 0, 'serialized');
    my $reparsed = GBLN::parse($output);
    is($reparsed->{user}{id}, 12345, 'round-trip preserved data');
};

done_testing();
