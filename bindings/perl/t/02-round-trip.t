#!/usr/bin/env perl
# Copyright 2026 Vivian Voss. Licensed under the Apache License, Version 2.0.
# SPDX-License-Identifier: Apache-2.0
use strict;
use warnings;
use utf8;
use Test::More tests => 7;
use File::Temp qw(tempdir);
use GBLN;

my $data = GBLN::parse('user{name<s32>(Alice) city<s8>(北京) age<i8>(25) tags<s8>[a b]}');
is($data->{user}{name}, 'Alice', 'object keys are read');
is($data->{user}{city}, '北京', 'strings arrive as Perl characters');
is(length $data->{user}{city}, 2, 'two characters, not six bytes');
is_deeply($data->{user}{tags}, ['a', 'b'], 'typed array items');

my $again = GBLN::parse(GBLN::to_string($data));
is($again->{user}{city}, '北京', 'written and read back unchanged');

my $path = tempdir(CLEANUP => 1) . '/round.io.gbln.xz';
GBLN::write_io($data, $path);
my $io = GBLN::read_io($path);
is($io->{user}{city}, '北京', 'I/O file read back unchanged');

is_deeply(GBLN::parse(''), {}, 'the empty document is an empty hash (GBLN 1.0.1)');
