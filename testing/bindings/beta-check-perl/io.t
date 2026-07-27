#!/usr/bin/env perl

# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

use strict;
use warnings;
use Test::More tests => 6;
use Test::Exception;
use File::Temp qw(tempdir);
use File::Spec;

use GBLN;
use GBLN::Io;

# I/O Tests (6 tests)

my $temp_dir = tempdir(CLEANUP => 1);

subtest 'Write and read file' => sub {
    plan tests => 4;
    my $test_file = File::Spec->catfile($temp_dir, 'test.gbln');

    my $user = {
        id => 12345,
        name => 'Alice Johnson',
        age => 30,
        active => 1
    };

    GBLN::Io::write_file($test_file, $user);
    ok(-e $test_file, 'file exists');

    my $read_data = GBLN::Io::read_file($test_file);
    is($read_data->{id}, 12345, 'id');
    is($read_data->{name}, 'Alice Johnson', 'name');
    is($read_data->{age}, 30, 'age');
};

subtest 'Write file with config' => sub {
    plan tests => 3;
    my $test_file = File::Spec->catfile($temp_dir, 'test_pretty.gbln');
    my $data = { value => 42, text => 'Hello World' };

    my $config = GBLN::Config->new(mini_mode => 0, indent => 2);
    GBLN::Io::write_file($test_file, $data, $config);

    ok(-e $test_file, 'file exists');

    open my $fh, '<', $test_file or die "Cannot read $test_file: $!";
    my $content = do { local $/; <$fh> };
    close $fh;

    like($content, qr/\n/, 'has newlines');

    my $read_data = GBLN::Io::read_file($test_file);
    is($read_data->{value}, 42, 'value');
};

subtest 'Write and read XZ file' => sub {
    plan tests => 4;
    my $test_file_xz = File::Spec->catfile($temp_dir, 'test.gbln.xz');

    my %employees;
    for my $i (1..10) {
        $employees{"emp$i"} = {
            id => $i,
            name => "Employee $i",
            salary => 50000 + ($i * 1000)
        };
    }
    my $root = { employees => \%employees };

    my $config = GBLN::Config->new(compress => 1);
    GBLN::Io::write_file($test_file_xz, $root, $config);
    ok(-e $test_file_xz, 'xz file exists');

    my $compressed_size = -s $test_file_xz;
    ok($compressed_size > 0, 'file has size');

    my $read_data = GBLN::Io::read_file($test_file_xz, $config);
    is(scalar keys %{$read_data->{employees}}, 10, 'employee count');
    is($read_data->{employees}{emp1}{id}, 1, 'emp1 id');
};

subtest 'XZ compression ratio' => sub {
    plan tests => 2;
    my $uncompressed_path = File::Spec->catfile($temp_dir, 'large.gbln');
    my $compressed_path = File::Spec->catfile($temp_dir, 'large.gbln.xz');

    my %large_data;
    for my $i (0..99) {
        $large_data{"record$i"} = {
            id => $i,
            name => "Name $i",
            description => ('This is a longer description text that repeats. ' x 10)
        };
    }
    my $root = { data => \%large_data };

    my $uncompressed_config = GBLN::Config->new(compress => 0);
    GBLN::Io::write_file($uncompressed_path, $root, $uncompressed_config);

    my $compressed_config = GBLN::Config->new(compress => 1);
    GBLN::Io::write_file($compressed_path, $root, $compressed_config);

    my $uncompressed_size = -s $uncompressed_path;
    my $compressed_size = -s $compressed_path;

    ok($compressed_size < $uncompressed_size, 'compressed smaller');
    ok($compressed_size < ($uncompressed_size / 2), 'at least 50% compression');
};

subtest 'Error: File not found' => sub {
    plan tests => 2;
    my $non_existent = File::Spec->catfile($temp_dir, 'does_not_exist.gbln');

    dies_ok { GBLN::Io::read_file($non_existent) } 'file not found';

    my $non_existent_xz = File::Spec->catfile($temp_dir, 'does_not_exist.gbln.xz');
    my $config = GBLN::Config->new(compress => 1);
    dies_ok { GBLN::Io::read_file($non_existent_xz, $config) } 'xz file not found';
};

subtest 'Error: Invalid content' => sub {
    plan tests => 2;
    my $test_file = File::Spec->catfile($temp_dir, 'invalid.gbln');

    open my $fh, '>', $test_file or die "Cannot write $test_file: $!";
    print $fh 'invalid{syntax';
    close $fh;

    dies_ok { GBLN::Io::read_file($test_file) } 'invalid gbln';

    my $test_file_xz = File::Spec->catfile($temp_dir, 'corrupted.gbln.xz');
    open $fh, '>', $test_file_xz or die "Cannot write $test_file_xz: $!";
    binmode $fh;
    print $fh "\x01\x02\x03\x04";
    close $fh;

    my $config = GBLN::Config->new(compress => 1);
    dies_ok { GBLN::Io::read_file($test_file_xz, $config) } 'corrupted xz';
};

done_testing();
