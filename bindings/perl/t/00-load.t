# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

use strict;
use warnings;
use Test::More tests => 8;

# Test module loading
BEGIN {
    use_ok('GBLN::FfiWrapper')      or BAIL_OUT('Failed to load GBLN::FfiWrapper');
    use_ok('GBLN::ValueConversion') or BAIL_OUT('Failed to load GBLN::ValueConversion');
    use_ok('GBLN::Parser')          or BAIL_OUT('Failed to load GBLN::Parser');
    use_ok('GBLN::Serialiser')      or BAIL_OUT('Failed to load GBLN::Serialiser');
    use_ok('GBLN::Config')          or BAIL_OUT('Failed to load GBLN::Config');
    use_ok('GBLN::Io')              or BAIL_OUT('Failed to load GBLN::Io');
    use_ok('GBLN')                  or BAIL_OUT('Failed to load GBLN');
}

# Test FFI library loading
my $ffi = GBLN::FfiWrapper::get_ffi();
ok(defined $ffi, 'FFI library loaded successfully');

done_testing();
