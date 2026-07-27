# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

use strict;
use warnings;
use Test::More tests => 5;
use Test::Exception;

use GBLN;

# Test simple integer parsing
my $num = GBLN::parse('<i32>(42)');
is($num, 42, 'Parse simple integer');

# Test string parsing
my $str = GBLN::parse('<s32>(Hello)');
is($str, 'Hello', 'Parse simple string');

# Test bool parsing
my $bool_true = GBLN::parse('<b>(t)');
is($bool_true, 1, 'Parse bool true');

# Test null parsing
my $null = GBLN::parse('<n>()');
is($null, undef, 'Parse null');

# Test parse error
dies_ok {
    GBLN::parse('invalid{');
} 'Parse error throws exception';

done_testing();
