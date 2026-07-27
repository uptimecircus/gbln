#!/usr/bin/env perl

# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

use strict;
use warnings;
use Test::More tests => 4;
use Test::Exception;

use GBLN;

# FFI Tests (4 tests)

subtest 'Load library' => sub {
    plan tests => 1;
    my $result = GBLN::parse('test<i32>(42)');
    is($result->{test}, 42, 'library loaded');
};

subtest 'FFI call: Parse' => sub {
    plan tests => 3;
    my $gbln = 'user{id<u32>(12345)name<s64>(Alice)}';
    my $result = GBLN::parse($gbln);

    ok(ref($result) eq 'HASH', 'parsed to hash');
    is($result->{user}{id}, 12345, 'id');
    is($result->{user}{name}, 'Alice', 'name');
};

subtest 'FFI call: Serialise' => sub {
    plan tests => 4;
    my $user = {
        id => 12345,
        name => 'Alice'
    };

    my $gbln = GBLN::to_string($user);

    ok(defined $gbln, 'output defined');
    ok(length($gbln) > 0, 'output not empty');
    like($gbln, qr/id/, 'contains id');
    like($gbln, qr/Alice/, 'contains Alice');
};

subtest 'FFI error handling' => sub {
    plan tests => 3;
    dies_ok { GBLN::parse('invalid{syntax') } 'invalid syntax';
    dies_ok { GBLN::parse('value<invalid>(42)') } 'invalid type';
    dies_ok { GBLN::parse('value<i8>(999)') } 'out of range';
};

done_testing();
