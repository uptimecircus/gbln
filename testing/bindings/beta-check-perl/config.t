#!/usr/bin/env perl

# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

use strict;
use warnings;
use Test::More tests => 7;
use Test::Exception;

use GBLN;
use GBLN::Config;

# Config Tests (7 tests)

subtest 'Create config with custom values' => sub {
    plan tests => 5;
    my $config = GBLN::Config->new(
        mini_mode => 0,
        compress => 1,
        compression_level => 6,
        indent => 2,
        strip_comments => 1
    );

    is($config->{mini_mode}, 0, 'mini_mode');
    is($config->{compress}, 1, 'compress');
    is($config->{compression_level}, 6, 'compression_level');
    is($config->{indent}, 2, 'indent');
    is($config->{strip_comments}, 1, 'strip_comments');
};

subtest 'Create config with defaults' => sub {
    plan tests => 5;
    my $config = GBLN::Config->new();

    is($config->{mini_mode}, 1, 'default mini_mode');
    is($config->{compress}, 1, 'default compress');
    is($config->{compression_level}, 6, 'default compression_level');
    is($config->{indent}, 2, 'default indent');
    is($config->{strip_comments}, 1, 'default strip_comments');
};

subtest 'Config mini_mode' => sub {
    plan tests => 2;
    my $data = { id => 12345, name => 'Alice' };

    my $mini_config = GBLN::Config->new(mini_mode => 1);
    my $mini_output = GBLN::to_string($data, $mini_config);
    unlike($mini_output, qr/\n/, 'mini has no newlines');

    my $pretty_config = GBLN::Config->new(mini_mode => 0, indent => 2);
    my $pretty_output = GBLN::to_string($data, $pretty_config);
    like($pretty_output, qr/\n/, 'pretty has newlines');
};

subtest 'Config compression' => sub {
    plan tests => 2;
    my $config = GBLN::Config->new(compress => 1, compression_level => 9);
    is($config->{compress}, 1, 'compress enabled');
    is($config->{compression_level}, 9, 'level 9');
};

subtest 'Config strip_comments' => sub {
    plan tests => 1;
    my $data = { id => 12345 };
    my $config = GBLN::Config->new(strip_comments => 1);
    my $output = GBLN::to_string($data, $config);
    unlike($output, qr/:\|/, 'no comment markers');
};

subtest 'Config invalid compression_level' => sub {
    plan tests => 2;
    dies_ok { GBLN::Config->new(compression_level => -1) } 'negative level';
    dies_ok { GBLN::Config->new(compression_level => 10) } 'level too high';
};

subtest 'Config boundary conditions' => sub {
    plan tests => 4;

    my $min_indent = GBLN::Config->new(indent => 0);
    is($min_indent->{indent}, 0, 'min indent');

    my $max_indent = GBLN::Config->new(indent => 8);
    is($max_indent->{indent}, 8, 'max indent');

    dies_ok { GBLN::Config->new(indent => -1) } 'negative indent';
    dies_ok { GBLN::Config->new(indent => 100) } 'indent too large';
};

done_testing();
