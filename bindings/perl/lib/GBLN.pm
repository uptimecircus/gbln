# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

package GBLN;

use strict;
use warnings;
use GBLN::Parser;
use GBLN::Serialiser;
use GBLN::Io;
use GBLN::Config;

our $VERSION = '0.1.0';

# Re-export main functions
sub parse         { GBLN::Parser::parse(@_) }
sub parse_file    { GBLN::Parser::parse_file(@_) }
sub to_string     { GBLN::Serialiser::to_string(@_) }
sub to_string_pretty { GBLN::Serialiser::to_string_pretty(@_) }
sub write_io      { GBLN::Io::write_io(@_) }
sub read_io       { GBLN::Io::read_io(@_) }

1;

__END__

=head1 NAME

GBLN - Perl bindings for GBLN (Goblin Bounded Lean Notation)

=head1 SYNOPSIS

    use GBLN;

    # Parse GBLN string
    my $data = GBLN::parse('user{id<u32>(123)name<s32>(Alice)age<i8>(25)}');
    print $data->{name};  # "Alice"

    # Parse file
    my $config = GBLN::parse_file('config.gbln');

    # Serialise to GBLN
    my $gbln = GBLN::to_string({ user => { name => 'Alice', age => 25 } });

    # Pretty format
    my $pretty = GBLN::to_string_pretty($data);

    # I/O format (XZ compressed)
    GBLN::write_io($data, 'output.io.gbln.xz');
    my $restored = GBLN::read_io('output.io.gbln.xz');

=head1 DESCRIPTION

GBLN (Goblin Bounded Lean Notation) is a type-safe, LLM-native serialisation format.

Uses 86% fewer tokens than JSON in AI contexts whilst providing parse-time type validation.

Key Features:

=over 4

=item * Type-safe with inline type hints

=item * 86% fewer tokens than JSON for LLM contexts

=item * Parse-time validation (catch errors before runtime)

=item * Memory-bounded (predictable resource usage)

=item * Human-readable text format

=item * Git-friendly diffs

=back

=head1 FUNCTIONS

=head2 parse($gbln_string)

Parse GBLN string to Perl data structure.

Returns hash ref for objects, array ref for arrays, scalars for primitives.

    my $data = GBLN::parse('user{id<u32>(123)name<s32>(Alice)}');

=head2 parse_file($path)

Parse GBLN file to Perl data structure.

    my $config = GBLN::parse_file('config.gbln');

=head2 to_string($value, mini => 1)

Serialise Perl data to GBLN string.

    my $gbln = GBLN::to_string({ name => 'Alice', age => 25 });
    # user{name<s64>(Alice)age<i8>(25)}

=head2 to_string_pretty($value)

Serialise Perl data to pretty-printed GBLN string.

    my $pretty = GBLN::to_string_pretty({ name => 'Alice' });
    # user{
    #   name<s64>(Alice)
    # }

=head2 write_io($value, $path, $config)

Write value to I/O format (.io.gbln.xz).

    use GBLN::Config;

    my $config = GBLN::Config->new(compress => 1);
    GBLN::write_io($data, 'output.io.gbln.xz', $config);

=head2 read_io($path)

Read value from I/O format.

    my $data = GBLN::read_io('config.io.gbln.xz');

=head1 TYPE SYSTEM

GBLN provides type-safe serialisation with inline type hints:

=head2 Integers

=over 4

=item * C<i8>, C<i16>, C<i32>, C<i64> - Signed integers

=item * C<u8>, C<u16>, C<u32>, C<u64> - Unsigned integers

=back

=head2 Floats

=over 4

=item * C<f32> - 32-bit float

=item * C<f64> - 64-bit float

=back

=head2 Strings

=over 4

=item * C<s2>, C<s4>, C<s8>, C<s16>, C<s32>, C<s64>, C<s128>, C<s256>, C<s512>, C<s1024>

=item * Number indicates maximum character count (UTF-8 aware)

=back

=head2 Other Types

=over 4

=item * C<b> - Boolean (true/false or t/f)

=item * C<n> - Null

=back

=head1 EXAMPLES

=head2 Configuration File

    :| Application Configuration
    app{
        name<s32>(My Application)
        version<s16>(1.0.0)
        port<u16>(8080)
        debug<b>(f)
        workers<u8>(4)
    }

=head2 API Response

    response{
        status<u16>(200)
        message<s64>(Success)
        data{
            user{
                id<u32>(12345)
                name<s64>(Alice Johnson)
                role<s16>(admin)
            }
        }
    }

=head2 Array Data

    users[
        {id<u32>(1)name<s32>(Alice)age<i8>(25)}
        {id<u32>(2)name<s32>(Bob)age<i8>(30)}
    ]

=head1 PLATFORM SUPPORT

Supports all major platforms:

=over 4

=item * Linux (x86_64, ARM64)

=item * FreeBSD (x86_64, ARM64)

=item * macOS (x86_64, ARM64)

=item * Windows (x86_64)

=item * Android (ARM64, x86_64)

=back

Pre-compiled libraries included. No build tools required.

=head1 SEE ALSO

=over 4

=item * L<GBLN::Parser> - Parse GBLN strings and files

=item * L<GBLN::Serialiser> - Serialise to GBLN strings

=item * L<GBLN::Io> - I/O format functions

=item * L<GBLN::Config> - Configuration object

=item * Website: L<https://gbln.dev>

=item * GitHub: L<https://github.com/gbln-org/gbln-perl>

=back

=head1 AUTHOR

GBLN Contributors <hello@gbln.dev>

=head1 COPYRIGHT

Copyright (c) 2025 Vivian Burkhard Voss

=head1 LICENSE

Apache License 2.0

See L<https://www.apache.org/licenses/LICENSE-2.0>

=cut
