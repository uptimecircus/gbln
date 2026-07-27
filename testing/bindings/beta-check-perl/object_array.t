#!/usr/bin/env perl

# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

use strict;
use warnings;
use Test::More tests => 13;

use GBLN;

# Object and Array Tests (13 tests)

subtest 'Parse nested object' => sub {
    plan tests => 5;
    my $gbln = 'user{id<u32>(12345)profile{name<s64>(Alice Johnson)age<i8>(30)location{city<s32>(San Francisco)country<s16>(USA)}}}';
    my $data = GBLN::parse($gbln);

    is($data->{user}{id}, 12345, 'user id');
    is($data->{user}{profile}{name}, 'Alice Johnson', 'profile name');
    is($data->{user}{profile}{age}, 30, 'profile age');
    is($data->{user}{profile}{location}{city}, 'San Francisco', 'location city');
    is($data->{user}{profile}{location}{country}, 'USA', 'location country');
};

subtest 'Parse empty object' => sub {
    plan tests => 2;
    my $data = GBLN::parse('empty{}');
    ok(ref($data->{empty}) eq 'HASH', 'empty is hash');
    is(scalar keys %{$data->{empty}}, 0, 'empty has no keys');
};

subtest 'Parse complex object' => sub {
    plan tests => 5;
    my $gbln = 'company{name<s64>(Tech Corp)employees<u16>(150)active<b>(true)departments{engineering<u8>(80)sales<u8>(40)}ceo{name<s32>(John Doe)age<i8>(45)}}';
    my $data = GBLN::parse($gbln);

    is($data->{company}{name}, 'Tech Corp', 'company name');
    is($data->{company}{employees}, 150, 'employees');
    ok($data->{company}{active}, 'active');
    is($data->{company}{departments}{engineering}, 80, 'engineering');
    is($data->{company}{ceo}{name}, 'John Doe', 'ceo name');
};

subtest 'Parse object all types' => sub {
    plan tests => 6;
    my $gbln = 'data{int8<i8>(-42)uint32<u32>(4294967295)float<f32>(3.14)text<s32>(Hello World)flag<b>(true)nothing<n>(null)}';
    my $data = GBLN::parse($gbln);

    is($data->{data}{int8}, -42, 'int8');
    is($data->{data}{uint32}, 4294967295, 'uint32');
    cmp_ok(abs($data->{data}{float} - 3.14), '<', 0.01, 'float');
    is($data->{data}{text}, 'Hello World', 'text');
    ok($data->{data}{flag}, 'flag');
    is($data->{data}{nothing}, undef, 'nothing');
};

subtest 'Parse typed array' => sub {
    plan tests => 6;
    my $data = GBLN::parse('numbers<u8>[1 2 3 4 5]');
    ok(ref($data->{numbers}) eq 'ARRAY', 'is array');
    is(scalar @{$data->{numbers}}, 5, 'length 5');
    is($data->{numbers}[0], 1, 'elem 0');
    is($data->{numbers}[1], 2, 'elem 1');
    is($data->{numbers}[2], 3, 'elem 2');
    is($data->{numbers}[4], 5, 'elem 4');
};

subtest 'Parse mixed array' => sub {
    plan tests => 5;
    my $data = GBLN::parse('mixed[<i32>(42) <s16>(hello) <b>(true) <n>(null)]');
    is(scalar @{$data->{mixed}}, 4, 'length 4');
    is($data->{mixed}[0], 42, 'int');
    is($data->{mixed}[1], 'hello', 'string');
    ok($data->{mixed}[2], 'bool');
    is($data->{mixed}[3], undef, 'null');
};

subtest 'Parse empty array' => sub {
    plan tests => 2;
    my $data = GBLN::parse('empty<i32>[]');
    ok(ref($data->{empty}) eq 'ARRAY', 'is array');
    is(scalar @{$data->{empty}}, 0, 'length 0');
};

subtest 'Parse nested arrays' => sub {
    plan tests => 5;
    my $gbln = 'matrix{row1<i32>[1 2 3]row2<i32>[4 5 6]}';
    my $data = GBLN::parse($gbln);

    is(scalar @{$data->{matrix}{row1}}, 3, 'row1 length');
    is($data->{matrix}{row1}[0], 1, 'row1[0]');
    is($data->{matrix}{row1}[2], 3, 'row1[2]');
    is($data->{matrix}{row2}[0], 4, 'row2[0]');
    is($data->{matrix}{row2}[2], 6, 'row2[2]');
};

subtest 'Create object programmatically' => sub {
    plan tests => 4;
    my $user = {
        id => 12345,
        name => 'Alice Johnson',
        age => 30,
        active => 1
    };

    my $gbln = GBLN::to_string($user);
    ok(defined $gbln && length($gbln) > 0, 'serialized');

    my $reparsed = GBLN::parse($gbln);
    is($reparsed->{id}, 12345, 'id');
    is($reparsed->{name}, 'Alice Johnson', 'name');
    is($reparsed->{age}, 30, 'age');
};

subtest 'Create nested object' => sub {
    plan tests => 2;
    my $profile = {
        name => 'Alice',
        location => {
            city => 'San Francisco',
            country => 'USA'
        }
    };

    my $gbln = GBLN::to_string($profile);
    my $reparsed = GBLN::parse($gbln);
    is($reparsed->{location}{city}, 'San Francisco', 'city');
    is($reparsed->{location}{country}, 'USA', 'country');
};

subtest 'Create array' => sub {
    plan tests => 3;
    my $numbers = [1, 2, 3, 4, 5];
    my $gbln = GBLN::to_string($numbers);
    my $reparsed = GBLN::parse($gbln);

    is(scalar @$reparsed, 5, 'length');
    is($reparsed->[0], 1, 'first');
    is($reparsed->[4], 5, 'last');
};

subtest 'Create mixed array' => sub {
    plan tests => 5;
    my $mixed = [42, 'hello', 1, undef];
    my $gbln = GBLN::to_string($mixed);
    my $reparsed = GBLN::parse($gbln);

    is(scalar @$reparsed, 4, 'length');
    is($reparsed->[0], 42, 'int');
    is($reparsed->[1], 'hello', 'string');
    ok($reparsed->[2], 'bool');
    is($reparsed->[3], undef, 'null');
};

subtest 'Round-trip complex' => sub {
    plan tests => 3;
    my $gbln = 'company{name<s64>(Tech Corp)employees<u16>(150)departments[{name<s32>(Engineering)headcount<u8>(80)}{name<s32>(Sales)headcount<u8>(40)}]}';
    my $data = GBLN::parse($gbln);

    is($data->{company}{name}, 'Tech Corp', 'name');
    is(scalar @{$data->{company}{departments}}, 2, 'departments count');

    my $output = GBLN::to_string($data);
    my $reparsed = GBLN::parse($output);
    is($reparsed->{company}{name}, 'Tech Corp', 'round-trip name');
};

done_testing();
