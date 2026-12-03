# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

package GBLN::ValueConversion;

use strict;
use warnings;
use GBLN::FfiWrapper;
use Carp qw(croak);
use Encode qw(decode_utf8 encode_utf8);
use Scalar::Util qw(blessed looks_like_number);

our $VERSION = '0.1.0';

# Convert GBLN Value to Perl value
# Uses gbln_value_type() for efficient type detection (Ticket #005B)
sub to_perl {
    my ($value_ptr) = @_;

    croak 'Null pointer passed to to_perl' unless defined $value_ptr;

    my $ffi = GBLN::FfiWrapper::get_ffi();

    # Use gbln_value_type() instead of trying all accessors
    # This is much more efficient - O(1) instead of O(n) type checks
    my $value_type = GBLN::FfiWrapper::gbln_value_type($value_ptr);

    # Handle each type based on discriminant
    if ($value_type == GBLN::FfiWrapper::GBLN_TYPE_NULL) {
        return undef;
    }

    elsif ($value_type == GBLN::FfiWrapper::GBLN_TYPE_BOOL) {
        my $ok = 0;
        my $result = GBLN::FfiWrapper::gbln_value_as_bool($value_ptr, \$ok);
        if ($ok) {
            return $result ? 1 : 0;
        }
        croak 'Failed to extract bool value';
    }

    # Signed integers
    elsif ($value_type == GBLN::FfiWrapper::GBLN_TYPE_I8) {
        my $ok = 0;
        my $result = GBLN::FfiWrapper::gbln_value_as_i8($value_ptr, \$ok);
        return int($result) if $ok;
        croak 'Failed to extract i8 value';
    }

    elsif ($value_type == GBLN::FfiWrapper::GBLN_TYPE_I16) {
        my $ok = 0;
        my $result = GBLN::FfiWrapper::gbln_value_as_i16($value_ptr, \$ok);
        return int($result) if $ok;
        croak 'Failed to extract i16 value';
    }

    elsif ($value_type == GBLN::FfiWrapper::GBLN_TYPE_I32) {
        my $ok = 0;
        my $result = GBLN::FfiWrapper::gbln_value_as_i32($value_ptr, \$ok);
        return int($result) if $ok;
        croak 'Failed to extract i32 value';
    }

    elsif ($value_type == GBLN::FfiWrapper::GBLN_TYPE_I64) {
        my $ok = 0;
        my $result = GBLN::FfiWrapper::gbln_value_as_i64($value_ptr, \$ok);
        return int($result) if $ok;
        croak 'Failed to extract i64 value';
    }

    # Unsigned integers
    elsif ($value_type == GBLN::FfiWrapper::GBLN_TYPE_U8) {
        my $ok = 0;
        my $result = GBLN::FfiWrapper::gbln_value_as_u8($value_ptr, \$ok);
        return int($result) if $ok;
        croak 'Failed to extract u8 value';
    }

    elsif ($value_type == GBLN::FfiWrapper::GBLN_TYPE_U16) {
        my $ok = 0;
        my $result = GBLN::FfiWrapper::gbln_value_as_u16($value_ptr, \$ok);
        return int($result) if $ok;
        croak 'Failed to extract u16 value';
    }

    elsif ($value_type == GBLN::FfiWrapper::GBLN_TYPE_U32) {
        my $ok = 0;
        my $result = GBLN::FfiWrapper::gbln_value_as_u32($value_ptr, \$ok);
        return int($result) if $ok;
        croak 'Failed to extract u32 value';
    }

    elsif ($value_type == GBLN::FfiWrapper::GBLN_TYPE_U64) {
        my $ok = 0;
        my $result = GBLN::FfiWrapper::gbln_value_as_u64($value_ptr, \$ok);
        return int($result) if $ok;
        croak 'Failed to extract u64 value';
    }

    # Floats
    elsif ($value_type == GBLN::FfiWrapper::GBLN_TYPE_F32) {
        my $ok = 0;
        my $result = GBLN::FfiWrapper::gbln_value_as_f32($value_ptr, \$ok);
        return $result + 0.0 if $ok;  # Force float context
        croak 'Failed to extract f32 value';
    }

    elsif ($value_type == GBLN::FfiWrapper::GBLN_TYPE_F64) {
        my $ok = 0;
        my $result = GBLN::FfiWrapper::gbln_value_as_f64($value_ptr, \$ok);
        return $result + 0.0 if $ok;  # Force float context
        croak 'Failed to extract f64 value';
    }

    # String
    elsif ($value_type == GBLN::FfiWrapper::GBLN_TYPE_STR) {
        my $ok = 0;
        my $str_ptr = GBLN::FfiWrapper::gbln_value_as_string($value_ptr, \$ok);
        if ($ok) {
            # NOTE: Don't free - string is owned by the Value
            # The C library speaks UTF-8 bytes; Perl strings hold characters
            return defined $str_ptr ? decode_utf8($str_ptr) : '';
        }
        croak 'Failed to extract string value';
    }

    # Array
    elsif ($value_type == GBLN::FfiWrapper::GBLN_TYPE_ARRAY) {
        my @result;
        my $array_len = GBLN::FfiWrapper::gbln_array_len($value_ptr);

        for my $i (0 .. $array_len - 1) {
            my $elem = GBLN::FfiWrapper::gbln_array_get($value_ptr, $i);
            if ($elem) {
                push @result, to_perl($elem);
            }
        }

        return \@result;
    }

    # Object - Use gbln_object_keys() from Ticket #005B
    elsif ($value_type == GBLN::FfiWrapper::GBLN_TYPE_OBJECT) {
        my %result;
        my $count = 0;

        # Get all keys from object
        my $keys_ptr = GBLN::FfiWrapper::gbln_object_keys($value_ptr, \$count);

        if (!$keys_ptr && $count > 0) {
            croak 'Failed to get object keys';
        }

        # Read the C array of $count strings, then each value by its key
        my $keys = $count
            ? GBLN::FfiWrapper::get_ffi()->cast('opaque', "string[$count]", $keys_ptr)
            : [];
        for my $key (map { decode_utf8($_) } grep { defined } @$keys) {

            # Get value for this key
            my $val = GBLN::FfiWrapper::gbln_object_get($value_ptr, encode_utf8($key));
            if ($val) {
                $result{$key} = to_perl($val);
            } else {
                # Key exists but value is null
                $result{$key} = undef;
            }
        }

        # Free keys array
        GBLN::FfiWrapper::gbln_keys_free($keys_ptr, $count) if $keys_ptr;

        return \%result;
    }

    else {
        croak "Unknown value type: $value_type";
    }
}

# Convert Perl value to GBLN Value
# Uses gbln_value_new_*() constructors from Ticket #005B
sub to_c {
    my ($value) = @_;

    my $ffi = GBLN::FfiWrapper::get_ffi();

    # undef → Null
    if (!defined $value) {
        return GBLN::FfiWrapper::gbln_value_new_null();
    }

    # Hash ref → Object
    elsif (ref $value eq 'HASH') {
        # Create empty object
        my $obj = GBLN::FfiWrapper::gbln_value_new_object();
        croak 'Failed to create object' unless $obj;

        # Insert each key-value pair
        for my $key (keys %$value) {
            croak "Object keys must be strings" unless defined $key && !ref $key;

            # Convert value recursively
            my $gbln_val = eval { to_c($value->{$key}) };
            if ($@) {
                # Free object if value conversion fails
                GBLN::FfiWrapper::gbln_value_free($obj);
                die $@;
            }

            # Insert into object (ownership of gbln_val transfers to obj)
            my $err = GBLN::FfiWrapper::gbln_object_insert($obj, $key, $gbln_val);

            if ($err != GBLN::FfiWrapper::GBLN_OK) {
                # If insert failed, gbln_val was NOT transferred, so free it
                GBLN::FfiWrapper::gbln_value_free($gbln_val);
                # Also free the object
                GBLN::FfiWrapper::gbln_value_free($obj);

                if ($err == GBLN::FfiWrapper::GBLN_ERROR_DUPLICATE_KEY) {
                    croak "Duplicate key: $key";
                } else {
                    croak "Failed to insert key '$key': error code $err";
                }
            }
        }

        return $obj;
    }

    # Array ref → Array
    elsif (ref $value eq 'ARRAY') {
        # Create empty array
        my $arr = GBLN::FfiWrapper::gbln_value_new_array();
        croak 'Failed to create array' unless $arr;

        # Push each element
        for my $item (@$value) {
            # Convert element recursively
            my $gbln_item = eval { to_c($item) };
            if ($@) {
                # Free array if item conversion fails
                GBLN::FfiWrapper::gbln_value_free($arr);
                die $@;
            }

            # Push to array (ownership of gbln_item transfers to arr)
            my $err = GBLN::FfiWrapper::gbln_array_push($arr, $gbln_item);

            if ($err != GBLN::FfiWrapper::GBLN_OK) {
                # If push failed, gbln_item was NOT transferred, so free it
                GBLN::FfiWrapper::gbln_value_free($gbln_item);
                # Also free the array
                GBLN::FfiWrapper::gbln_value_free($arr);
                croak "Failed to push array element: error code $err";
            }
        }

        return $arr;
    }

    # Scalar (string, number, or bool)
    elsif (!ref $value) {
        # Check if it's a number
        if (looks_like_number($value)) {
            # Check if it's an integer or float
            if ($value =~ /^-?\d+$/) {
                # Integer → auto-select appropriate size
                return _integer_to_gbln($value, $ffi);
            } else {
                # Float → use f64 for precision
                return GBLN::FfiWrapper::gbln_value_new_f64($value);
            }
        }

        # Boolean check (1/0 or explicit true/false)
        elsif ($value eq 'true' || $value eq 'false' ||
               $value eq '1' || $value eq '0') {
            my $bool_val = ($value eq 'true' || $value eq '1') ? 1 : 0;
            return GBLN::FfiWrapper::gbln_value_new_bool($bool_val);
        }

        # String → auto-select size based on length
        else {
            return _string_to_gbln($value, $ffi);
        }
    }

    else {
        croak "Unsupported Perl type: " . ref($value);
    }
}

# Helper: Convert integer to appropriate GBLN type
sub _integer_to_gbln {
    my ($value, $ffi) = @_;

    # Select smallest type that fits the value
    if ($value >= -128 && $value <= 127) {
        return GBLN::FfiWrapper::gbln_value_new_i8($value);
    }
    elsif ($value >= -32768 && $value <= 32767) {
        return GBLN::FfiWrapper::gbln_value_new_i16($value);
    }
    elsif ($value >= -2147483648 && $value <= 2147483647) {
        return GBLN::FfiWrapper::gbln_value_new_i32($value);
    }
    elsif ($value >= -9223372036854775808 && $value <= 9223372036854775807) {
        return GBLN::FfiWrapper::gbln_value_new_i64($value);
    }
    # Try unsigned if value is positive
    elsif ($value >= 0 && $value <= 255) {
        return GBLN::FfiWrapper::gbln_value_new_u8($value);
    }
    elsif ($value >= 0 && $value <= 65535) {
        return GBLN::FfiWrapper::gbln_value_new_u16($value);
    }
    elsif ($value >= 0 && $value <= 4294967295) {
        return GBLN::FfiWrapper::gbln_value_new_u32($value);
    }
    elsif ($value >= 0 && $value <= 18446744073709551615) {
        return GBLN::FfiWrapper::gbln_value_new_u64($value);
    }
    else {
        croak "Integer value out of range: $value";
    }
}

# Helper: Convert string to GBLN with appropriate size
sub _string_to_gbln {
    my ($value, $ffi) = @_;

    # UTF-8 character count (not bytes)
    my $char_count = length($value);

    # Select smallest string type that fits
    my $max_len;
    if ($char_count <= 64) {
        $max_len = 64;
    }
    elsif ($char_count <= 256) {
        $max_len = 256;
    }
    elsif ($char_count <= 1024) {
        $max_len = 1024;
    }
    else {
        # GBLN 1.0.1 allows any s<n>: beyond 1024, the exact count
        $max_len = $char_count;
    }

    # The C library takes UTF-8 bytes; the bound counts characters
    my $result = GBLN::FfiWrapper::gbln_value_new_str(encode_utf8($value), $max_len);

    croak 'Failed to create string value' unless $result;

    return $result;
}

1;

__END__

=head1 NAME

GBLN::ValueConversion - Bidirectional conversion between Perl and GBLN values

=head1 SYNOPSIS

    use GBLN::ValueConversion;

    # Perl → GBLN
    my $gbln_ptr = GBLN::ValueConversion::to_c({ name => 'Alice', age => 25 });

    # GBLN → Perl
    my $perl_value = GBLN::ValueConversion::to_perl($gbln_ptr);

=head1 DESCRIPTION

Converts between Perl data structures (hash refs, array refs, scalars) and
GBLN C value pointers. Handles automatic type detection and memory management.

=head1 FUNCTIONS

=head2 to_perl($value_ptr)

Convert GBLN Value pointer to Perl value.

Returns hash ref for objects, array ref for arrays, scalars for primitives.

=head2 to_c($value)

Convert Perl value to GBLN Value pointer.

Automatically selects appropriate integer/string types based on value ranges.

Caller must free returned pointer with C<gbln_value_free()> when done.

=head1 TYPE MAPPING

=over 4

=item * Perl C<undef> ↔ GBLN Null

=item * Perl numbers ↔ GBLN integers (auto-sized) or floats

=item * Perl strings ↔ GBLN strings (auto-sized)

=item * Perl 1/0 ↔ GBLN Bool

=item * Perl hash ref ↔ GBLN Object

=item * Perl array ref ↔ GBLN Array

=back

=head1 SEE ALSO

L<GBLN::FfiWrapper>, L<GBLN>

=head1 COPYRIGHT

Copyright (c) 2025 Vivian Burkhard Voss

=head1 LICENSE

Apache-2.0

=cut
