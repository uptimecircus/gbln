# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

package GBLN::Serialiser;

use strict;
use warnings;
use GBLN::FfiWrapper;
use GBLN::ValueConversion;
use Carp qw(croak);
use Encode qw(decode_utf8);

our $VERSION = '0.1.0';

# Serialise Perl value to GBLN string
sub to_string {
    my ($value, %opts) = @_;
    my $mini = exists $opts{mini} ? $opts{mini} : 1;

    my $ffi = GBLN::FfiWrapper::get_ffi();

    # Convert Perl → GBLN
    my $gbln_ptr = GBLN::ValueConversion::to_c($value);

    # Call appropriate C function
    my $c_str_ptr = $mini
        ? GBLN::FfiWrapper::gbln_to_string($gbln_ptr)
        : GBLN::FfiWrapper::gbln_to_string_pretty($gbln_ptr);

    # Free GBLN value
    GBLN::FfiWrapper::gbln_value_free($gbln_ptr);

    croak 'Serialisation failed (null pointer returned)' unless $c_str_ptr;

    # Convert to Perl string
    my $result = $ffi->cast('opaque', 'string', $c_str_ptr);

    # Free C string
    GBLN::FfiWrapper::gbln_string_free($c_str_ptr);

    croak 'Serialisation returned null string' unless defined $result;

    # The C library writes UTF-8 bytes; return Perl characters
    return decode_utf8($result);
}

# Serialise Perl value to pretty-printed GBLN string
sub to_string_pretty {
    my ($value) = @_;
    return to_string($value, mini => 0);
}

1;

__END__

=head1 NAME

GBLN::Serialiser - Serialise Perl values to GBLN strings

=head1 SYNOPSIS

    use GBLN::Serialiser;

    my $data = { user => { id => 123, name => 'Alice' } };

    # MINI GBLN (no whitespace)
    my $gbln = GBLN::Serialiser::to_string($data);
    print $gbln;  # user{id<i8>(123)name<s64>(Alice)}

    # Pretty-printed
    my $pretty = GBLN::Serialiser::to_string_pretty($data);

=head1 DESCRIPTION

Serialises Perl data structures (hash refs, array refs, scalars) to
GBLN-formatted strings. Supports both MINI mode (compact) and pretty mode.

=head1 FUNCTIONS

=head2 to_string($value, mini => 1)

Serialise Perl value to GBLN string.

Parameters:

=over 4

=item * C<$value> - Perl hash ref, array ref, or scalar

=item * C<mini> - Use MINI GBLN format (default: 1)

=back

Returns GBLN-formatted string.

=head2 to_string_pretty($value)

Serialise Perl value to pretty-printed GBLN string with 2-space indentation.

Equivalent to C<to_string($value, mini =E<gt> 0)>.

=head1 EXAMPLES

    # Simple value
    my $num = GBLN::Serialiser::to_string(42);
    # <i8>(42)

    # Object
    my $user = { id => 123, name => 'Alice', active => 1 };
    my $gbln = GBLN::Serialiser::to_string($user);
    # user{id<i8>(123)name<s64>(Alice)active<i8>(1)}

    # Array
    my $tags = ['rust', 'perl', 'python'];
    my $gbln = GBLN::Serialiser::to_string($tags);
    # [<s64>(rust)<s64>(perl)<s64>(python)]

    # Pretty format
    my $pretty = GBLN::Serialiser::to_string_pretty({
        server => { host => 'localhost', port => 8080 }
    });
    # server{
    #   host<s64>(localhost)
    #   port<u16>(8080)
    # }

=head1 SEE ALSO

L<GBLN::Parser>, L<GBLN>

=head1 COPYRIGHT

Copyright (c) 2025 Vivian Burkhard Voss

=head1 LICENSE

Apache-2.0

=cut
