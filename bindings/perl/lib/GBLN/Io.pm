# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

package GBLN::Io;

use strict;
use warnings;
use GBLN::FfiWrapper;
use GBLN::Config;
use GBLN::ValueConversion;
use Carp qw(croak);
use Encode qw(encode_utf8);

our $VERSION = '0.1.0';

# Write GBLN value to I/O format file
sub write_io {
    my ($value, $path, $config) = @_;

    croak 'Value cannot be undefined' unless defined $value;
    croak 'Path must be a string' unless defined $path && !ref $path;

    my $ffi = GBLN::FfiWrapper::get_ffi();

    # Convert Perl → GBLN
    my $gbln_ptr = GBLN::ValueConversion::to_c($value);

    # Create C config
    my $c_config;
    if (defined $config) {
        croak 'Config must be a GBLN::Config object'
            unless ref $config && $config->isa('GBLN::Config');

        $c_config = GBLN::FfiWrapper::gbln_config_new(
            $config->mini_mode,
            $config->compress,
            $config->compression_level,
            $config->indent,
            $config->strip_comments,
        );
    } else {
        # Default I/O config
        $c_config = GBLN::FfiWrapper::gbln_config_new_io();
    }

    # Convert path to UTF-8
    my $path_bytes = encode_utf8($path);

    # Call C FFI
    my $err = GBLN::FfiWrapper::gbln_write_io($gbln_ptr, $path_bytes, $c_config);

    # Free resources
    GBLN::FfiWrapper::gbln_value_free($gbln_ptr);
    GBLN::FfiWrapper::gbln_config_free($c_config);

    if ($err != GBLN::FfiWrapper::GBLN_OK) {
        # Get error message
        my $msg_ptr = GBLN::FfiWrapper::gbln_last_error_message();
        my $msg = 'I/O error';

        if ($msg_ptr) {
            $msg = $ffi->cast('opaque', 'string', $msg_ptr) // "I/O error (code $err)";
            GBLN::FfiWrapper::gbln_string_free($msg_ptr);
        }

        croak "I/O error: $msg";
    }
}

# Read GBLN file from I/O format
sub read_io {
    my ($path) = @_;

    croak 'Path must be a string' unless defined $path && !ref $path;
    croak "File not found: $path" unless -e $path;
    croak "Not a file: $path" unless -f $path;
    croak "File not readable: $path" unless -r $path;

    my $ffi = GBLN::FfiWrapper::get_ffi();

    # Convert path to UTF-8
    my $path_bytes = encode_utf8($path);

    # Prepare output pointer
    my $out_value;

    # Call C FFI
    my $err = GBLN::FfiWrapper::gbln_read_io($path_bytes, \$out_value);

    if ($err != GBLN::FfiWrapper::GBLN_OK) {
        # Get error message
        my $msg_ptr = GBLN::FfiWrapper::gbln_last_error_message();
        my $msg = 'I/O error';

        if ($msg_ptr) {
            $msg = $ffi->cast('opaque', 'string', $msg_ptr) // "I/O error (code $err)";
            GBLN::FfiWrapper::gbln_string_free($msg_ptr);
        }

        croak "I/O error: $msg";
    }

    croak 'Read returned null pointer' unless $out_value;

    # Convert to Perl
    my $perl_value = GBLN::ValueConversion::to_perl($out_value);

    # Free C value
    GBLN::FfiWrapper::gbln_value_free($out_value);

    return $perl_value;
}

1;

__END__

=head1 NAME

GBLN::Io - GBLN I/O format functions

=head1 SYNOPSIS

    use GBLN::Io;
    use GBLN::Config;

    my $data = { user => { id => 123, name => 'Alice' } };

    # Write with default I/O config (MINI + XZ compressed)
    GBLN::Io::write_io($data, 'config.io.gbln.xz');

    # Write with custom config
    my $config = GBLN::Config->new(compress => 0);
    GBLN::Io::write_io($data, 'config.io.gbln', $config);

    # Read (auto-detects compression)
    my $restored = GBLN::Io::read_io('config.io.gbln.xz');

=head1 DESCRIPTION

Provides write_io and read_io for creating and reading GBLN I/O format files.

File extensions:

=over 4

=item * C<.io.gbln.xz> - MINI GBLN + XZ compression (compress=1)

=item * C<.io.gbln> - MINI GBLN without compression (compress=0)

=item * C<.gbln> - Pretty-printed source format (mini_mode=0)

=back

=head1 FUNCTIONS

=head2 write_io($value, $path, $config)

Write GBLN value to I/O format file.

Parameters:

=over 4

=item * C<$value> - Perl hash ref, array ref, or scalar

=item * C<$path> - File path (string)

=item * C<$config> - L<GBLN::Config> object (optional, defaults to I/O format)

=back

=head2 read_io($path)

Read GBLN file from I/O format.

Automatically detects XZ compression and decompresses if needed.

Returns Perl hash ref, array ref, or scalar.

=head1 EXAMPLES

    use GBLN::Io;
    use GBLN::Config;
    use GBLN::Parser;

    # Parse GBLN string
    my $value = GBLN::Parser::parse('user{id<u32>(12345)name<s64>(Alice)}');

    # Write with default config (MINI + XZ)
    GBLN::Io::write_io($value, 'config.io.gbln.xz');

    # Write with custom config (no compression)
    my $config = GBLN::Config->new(compress => 0);
    GBLN::Io::write_io($value, 'config.io.gbln', $config);

    # Read (auto-detects compression)
    my $restored = GBLN::Io::read_io('config.io.gbln.xz');

=head1 SEE ALSO

L<GBLN::Config>, L<GBLN::Parser>, L<GBLN>

=head1 COPYRIGHT

Copyright (c) 2025 Vivian Burkhard Voss

=head1 LICENSE

Apache-2.0

=cut
