# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

package GBLN::Parser;

use strict;
use warnings;
use GBLN::FfiWrapper;
use GBLN::ValueConversion;
use Carp qw(croak);
use Encode qw(encode_utf8);

our $VERSION = '0.1.0';

# Parse GBLN string to Perl value
sub parse {
    my ($gbln_string) = @_;

    croak 'Input must be a string' unless defined $gbln_string;
    croak 'Input must be a string' if ref $gbln_string;

    my $ffi = GBLN::FfiWrapper::get_ffi();

    # Convert Perl string to C string (UTF-8)
    my $c_input = encode_utf8($gbln_string);

    # Prepare output pointer
    my $value_ptr;

    # Call C function
    my $error_code = GBLN::FfiWrapper::gbln_parse($c_input, \$value_ptr);

    # Check for errors
    if ($error_code != GBLN::FfiWrapper::GBLN_OK) {
        # Get error message
        my $error_msg_ptr = GBLN::FfiWrapper::gbln_last_error_message();
        my $error_msg = 'Parse failed';

        if ($error_msg_ptr) {
            # FFI::Platypus handles c_char_p conversion automatically
            # But we have opaque, so we need to cast
            $error_msg = $ffi->cast('opaque', 'string', $error_msg_ptr) // 'Parse failed';
        }

        # Get suggestion if available
        my $suggestion_ptr = GBLN::FfiWrapper::gbln_last_error_suggestion();
        my $suggestion;

        if ($suggestion_ptr) {
            $suggestion = $ffi->cast('opaque', 'string', $suggestion_ptr);
        }

        # Free error strings
        GBLN::FfiWrapper::gbln_string_free($error_msg_ptr) if $error_msg_ptr;
        GBLN::FfiWrapper::gbln_string_free($suggestion_ptr) if $suggestion_ptr;

        # Build error message
        my $full_error = "Parse error: $error_msg";
        $full_error .= "\n\nSuggestion: $suggestion" if $suggestion;

        croak $full_error;
    }

    croak 'Parse returned null pointer' unless $value_ptr;

    # Convert to Perl
    my $perl_value = GBLN::ValueConversion::to_perl($value_ptr);

    # Free C value
    GBLN::FfiWrapper::gbln_value_free($value_ptr);

    return $perl_value;
}

# Parse GBLN file to Perl value
sub parse_file {
    my ($file_path) = @_;

    croak 'Path must be a string' unless defined $file_path;
    croak 'Path must be a string' if ref $file_path;
    croak "File not found: $file_path" unless -e $file_path;
    croak "Not a file: $file_path" unless -f $file_path;
    croak "File not readable: $file_path" unless -r $file_path;

    # Read file content
    open my $fh, '<:utf8', $file_path
        or croak "Cannot open file $file_path: $!";

    my $content = do { local $/; <$fh> };
    close $fh;

    return parse($content);
}

1;

__END__

=head1 NAME

GBLN::Parser - Parse GBLN strings and files

=head1 SYNOPSIS

    use GBLN::Parser;

    # Parse string
    my $data = GBLN::Parser::parse('user{name<s32>(Alice)age<i8>(25)}');
    print $data->{name};  # "Alice"

    # Parse file
    my $config = GBLN::Parser::parse_file('config.gbln');

=head1 DESCRIPTION

Provides functions to parse GBLN-formatted strings and files into Perl
data structures (hash refs, array refs, scalars).

=head1 FUNCTIONS

=head2 parse($gbln_string)

Parse GBLN string to Perl value.

Returns hash ref for objects, array ref for arrays, scalars for primitives.

Throws exception on parse error with detailed message and suggestion.

=head2 parse_file($file_path)

Parse GBLN file to Perl value.

Reads file as UTF-8 and parses content.

Throws exception if file doesn't exist, isn't readable, or parse fails.

=head1 EXAMPLES

    # Simple value
    my $num = GBLN::Parser::parse('<i32>(42)');

    # Object
    my $user = GBLN::Parser::parse('user{id<u32>(123)name<s32>(Alice)}');

    # Array
    my $tags = GBLN::Parser::parse('tags<s16>[rust perl python]');

    # Nested structure
    my $data = GBLN::Parser::parse('
        response{
            status<u16>(200)
            data{
                users[
                    {id<u32>(1)name<s32>(Alice)}
                    {id<u32>(2)name<s32>(Bob)}
                ]
            }
        }
    ');

=head1 SEE ALSO

L<GBLN::Serialiser>, L<GBLN>

=head1 COPYRIGHT

Copyright (c) 2025 Vivian Burkhard Voss

=head1 LICENSE

Apache-2.0

=cut
