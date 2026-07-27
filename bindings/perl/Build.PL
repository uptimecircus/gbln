# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

use strict;
use warnings;
use Module::Build;

my $builder = Module::Build->new(
    module_name        => 'GBLN',
    license            => 'apache_2_0',
    dist_author        => 'GBLN Contributors <hello@gbln.dev>',
    dist_version_from  => 'lib/GBLN.pm',
    dist_abstract      => 'Perl bindings for GBLN (Goblin Bounded Lean Notation)',

    requires => {
        'perl'           => '5.010',
        'FFI::Platypus'  => '2.00',
        'Carp'           => 0,
        'Encode'         => 0,
        'File::Spec'     => 0,
        'File::Basename' => 0,
        'Cwd'            => 0,
        'Scalar::Util'   => 0,
    },

    build_requires => {
        'Module::Build' => '0.40',
    },

    test_requires => {
        'Test::More'      => '0.96',
        'Test::Exception' => 0,
    },

    configure_requires => {
        'Module::Build' => '0.40',
    },

    meta_merge => {
        resources => {
            repository => 'https://github.com/gbln-org/gbln-perl',
            bugtracker => 'https://github.com/gbln-org/gbln-perl/issues',
            homepage   => 'https://gbln.dev',
        },
    },

    add_to_cleanup => [
        'GBLN-*',
        'MANIFEST.bak',
        'Build',
        '_build',
        'blib',
    ],
);

$builder->create_build_script();
