# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

package GBLN::FfiWrapper;

use strict;
use warnings;
use FFI::Platypus 2.00;
use File::Spec;
use File::Basename qw(dirname);
use Cwd qw(abs_path);
use Carp qw(croak);

our $VERSION = '0.1.0';

# Error codes from gbln.h
use constant {
    GBLN_OK                     => 0,
    GBLN_ERROR_UNEXPECTED_CHAR  => 1,
    GBLN_ERROR_UNTERMINATED_STRING => 2,
    GBLN_ERROR_UNEXPECTED_TOKEN => 3,
    GBLN_ERROR_UNEXPECTED_EOF   => 4,
    GBLN_ERROR_INVALID_SYNTAX   => 5,
    GBLN_ERROR_INT_OUT_OF_RANGE => 6,
    GBLN_ERROR_STRING_TOO_LONG  => 7,
    GBLN_ERROR_TYPE_MISMATCH    => 8,
    GBLN_ERROR_INVALID_TYPE_HINT => 9,
    GBLN_ERROR_DUPLICATE_KEY    => 10,
    GBLN_ERROR_NULL_POINTER     => 11,
    GBLN_ERROR_IO               => 12,
};

# Value type enum
use constant {
    GBLN_TYPE_I8     => 0,
    GBLN_TYPE_I16    => 1,
    GBLN_TYPE_I32    => 2,
    GBLN_TYPE_I64    => 3,
    GBLN_TYPE_U8     => 4,
    GBLN_TYPE_U16    => 5,
    GBLN_TYPE_U32    => 6,
    GBLN_TYPE_U64    => 7,
    GBLN_TYPE_F32    => 8,
    GBLN_TYPE_F64    => 9,
    GBLN_TYPE_STR    => 10,
    GBLN_TYPE_BOOL   => 11,
    GBLN_TYPE_NULL   => 12,
    GBLN_TYPE_OBJECT => 13,
    GBLN_TYPE_ARRAY  => 14,
};

# Singleton FFI instance
my $ffi;

sub new {
    my ($class) = @_;
    return bless {}, $class;
}

# Get or initialise FFI instance
sub get_ffi {
    return $ffi if defined $ffi;

    $ffi = FFI::Platypus->new(
        api => 2,
        lib => _find_library(),
    );

    # Define opaque types
    $ffi->type('opaque' => 'gbln_value_ptr');
    $ffi->type('opaque' => 'gbln_config_ptr');

    _attach_functions($ffi);

    return $ffi;
}

# Find libgbln library
# Search order matches Python implementation:
# 1. GBLN_LIBRARY_PATH environment variable
# 2. Alongside package (bundled)
# 3. core/ffi/libs/{platform}/ (pre-built committed libraries)
# 4. System library paths
sub _find_library {
    my ($lib_dir, $lib_name) = _get_platform_library();

    # 1. Try environment variable first
    if (my $env_path = $ENV{GBLN_LIBRARY_PATH}) {
        return $env_path if -f $env_path;
    }

    # 2. Try alongside package (bundled in distribution)
    my $package_dir = dirname(abs_path(__FILE__));
    my $lib_path = File::Spec->catfile($package_dir, $lib_name);
    return $lib_path if -f $lib_path;

    # 3. Try core/ffi/libs/{platform}/ (pre-built committed libraries)
    # lib/GBLN/FfiWrapper.pm -> lib/ -> bindings/perl/ -> bindings/ -> GBLN/ (root)
    if (defined $lib_dir) {
        # $package_dir is lib/GBLN/, need 4 more parent calls to reach root
        my $root = $package_dir;
        $root = dirname($root) for 1..4;  # Up to GBLN/ root

        my $libs_base = File::Spec->catdir($root, 'core', 'ffi', 'libs');
        $lib_path = File::Spec->catfile($libs_base, $lib_dir, $lib_name);
        return $lib_path if -f $lib_path;
    }

    # 4. Try system paths (let FFI::Platypus handle)
    for my $name ('gbln', 'libgbln') {
        # FFI::Platypus will search system paths
        eval {
            FFI::Platypus->new(api => 2, lib => $name);
            return $name;
        };
    }

    # Not found - provide helpful error
    _library_not_found_error();
}

# Get platform-specific library directory and name
sub _get_platform_library {
    my $os = $^O;
    my $arch = _get_architecture();

    my ($lib_dir, $lib_name);

    if ($os eq 'linux') {
        if ($arch eq 'x86_64' || $arch eq 'amd64') {
            $lib_dir = 'linux-x64';
            $lib_name = 'libgbln.so';
        } elsif ($arch eq 'aarch64' || $arch eq 'arm64') {
            $lib_dir = 'linux-arm64';
            $lib_name = 'libgbln.so';
        } else {
            $lib_dir = undef;
            $lib_name = 'libgbln.so';
        }
    } elsif ($os eq 'darwin') {
        if ($arch eq 'arm64') {
            $lib_dir = 'macos-arm64';
            $lib_name = 'libgbln.dylib';
        } elsif ($arch eq 'x86_64' || $arch eq 'amd64') {
            $lib_dir = 'macos-x64';
            $lib_name = 'libgbln.dylib';
        } else {
            $lib_dir = undef;
            $lib_name = 'libgbln.dylib';
        }
    } elsif ($os eq 'MSWin32' || $os eq 'cygwin') {
        if ($arch eq 'x86_64' || $arch eq 'amd64') {
            $lib_dir = 'windows-x64';
            $lib_name = 'gbln.dll';
        } else {
            $lib_dir = undef;
            $lib_name = 'gbln.dll';
        }
    } elsif ($os eq 'freebsd') {
        if ($arch eq 'amd64' || $arch eq 'x86_64') {
            $lib_dir = 'freebsd-x64';
            $lib_name = 'libgbln.so';
        } elsif ($arch eq 'arm64' || $arch eq 'aarch64') {
            $lib_dir = 'freebsd-arm64';
            $lib_name = 'libgbln.so';
        } else {
            $lib_dir = undef;
            $lib_name = 'libgbln.so';
        }
    } else {
        # Android or other
        $lib_dir = undef;
        $lib_name = 'libgbln.so';
    }

    return ($lib_dir, $lib_name);
}

# Get system architecture
sub _get_architecture {
    # Try POSIX::uname first. A return inside eval leaves only the eval
    # block, so take the machine name as the eval's value.
    my $machine = eval {
        require POSIX;
        (POSIX::uname())[4];
    };
    return lc($machine) if $machine;

    # Fallback to Config
    require Config;
    return lc($Config::Config{archname} || $Config::Config{myarchname} || 'unknown');
}

# Library not found error
sub _library_not_found_error {
    my $platform_info = "$^O-" . _get_architecture();

    my @supported_platforms = (
        'FreeBSD (x86_64, arm64)',
        'Linux (x86_64, arm64)',
        'macOS (x86_64, arm64)',
        'Windows (x86_64)',
        'iOS (arm64)',
        'Android (arm64, x86_64)',
    );

    my $error_msg = <<"END_ERROR";
No precompiled binary available for $platform_info

GBLN supports the following platforms:
END_ERROR

    $error_msg .= "  - $_\n" for @supported_platforms;

    $error_msg .= <<"END_MSG";

To build from source for your platform:
  See: https://github.com/gbln-org/gbln-perl#building-from-source

Or file an issue to request official support:
  https://github.com/gbln-org/gbln-perl/issues
END_MSG

    croak $error_msg;
}

# Attach all C FFI functions
sub _attach_functions {
    my ($ffi) = @_;

    # Core parsing functions
    $ffi->attach('gbln_parse' => ['string', 'gbln_value_ptr*'] => 'int');
    $ffi->attach('gbln_value_free' => ['gbln_value_ptr'] => 'void');

    # Serialisation functions
    $ffi->attach('gbln_to_string' => ['gbln_value_ptr'] => 'opaque');
    $ffi->attach('gbln_to_string_pretty' => ['gbln_value_ptr'] => 'opaque');
    $ffi->attach('gbln_string_free' => ['opaque'] => 'void');

    # Error functions
    $ffi->attach('gbln_last_error_message' => [] => 'opaque');
    $ffi->attach('gbln_last_error_suggestion' => [] => 'opaque');

    # Type introspection
    $ffi->attach('gbln_value_type' => ['gbln_value_ptr'] => 'int');

    # Object operations
    $ffi->attach('gbln_object_len' => ['gbln_value_ptr'] => 'size_t');
    $ffi->attach('gbln_object_get' => ['gbln_value_ptr', 'string'] => 'gbln_value_ptr');
    $ffi->attach('gbln_object_keys' => ['gbln_value_ptr', 'size_t*'] => 'opaque');
    $ffi->attach('gbln_keys_free' => ['opaque', 'size_t'] => 'void');
    $ffi->attach('gbln_object_insert' => ['gbln_value_ptr', 'string', 'gbln_value_ptr'] => 'int');

    # Array operations
    $ffi->attach('gbln_array_len' => ['gbln_value_ptr'] => 'size_t');
    $ffi->attach('gbln_array_get' => ['gbln_value_ptr', 'size_t'] => 'gbln_value_ptr');
    $ffi->attach('gbln_array_push' => ['gbln_value_ptr', 'gbln_value_ptr'] => 'int');

    # Value accessors - integers
    $ffi->attach('gbln_value_as_i8' => ['gbln_value_ptr', 'bool*'] => 'sint8');
    $ffi->attach('gbln_value_as_i16' => ['gbln_value_ptr', 'bool*'] => 'sint16');
    $ffi->attach('gbln_value_as_i32' => ['gbln_value_ptr', 'bool*'] => 'sint32');
    $ffi->attach('gbln_value_as_i64' => ['gbln_value_ptr', 'bool*'] => 'sint64');
    $ffi->attach('gbln_value_as_u8' => ['gbln_value_ptr', 'bool*'] => 'uint8');
    $ffi->attach('gbln_value_as_u16' => ['gbln_value_ptr', 'bool*'] => 'uint16');
    $ffi->attach('gbln_value_as_u32' => ['gbln_value_ptr', 'bool*'] => 'uint32');
    $ffi->attach('gbln_value_as_u64' => ['gbln_value_ptr', 'bool*'] => 'uint64');

    # Value accessors - floats
    $ffi->attach('gbln_value_as_f32' => ['gbln_value_ptr', 'bool*'] => 'float');
    $ffi->attach('gbln_value_as_f64' => ['gbln_value_ptr', 'bool*'] => 'double');

    # Value accessors - string, bool, null
    $ffi->attach('gbln_value_as_string' => ['gbln_value_ptr', 'bool*'] => 'string');
    $ffi->attach('gbln_value_as_bool' => ['gbln_value_ptr', 'bool*'] => 'bool');
    $ffi->attach('gbln_value_is_null' => ['gbln_value_ptr'] => 'bool');

    # Value constructors - integers
    $ffi->attach('gbln_value_new_i8' => ['sint8'] => 'gbln_value_ptr');
    $ffi->attach('gbln_value_new_i16' => ['sint16'] => 'gbln_value_ptr');
    $ffi->attach('gbln_value_new_i32' => ['sint32'] => 'gbln_value_ptr');
    $ffi->attach('gbln_value_new_i64' => ['sint64'] => 'gbln_value_ptr');
    $ffi->attach('gbln_value_new_u8' => ['uint8'] => 'gbln_value_ptr');
    $ffi->attach('gbln_value_new_u16' => ['uint16'] => 'gbln_value_ptr');
    $ffi->attach('gbln_value_new_u32' => ['uint32'] => 'gbln_value_ptr');
    $ffi->attach('gbln_value_new_u64' => ['uint64'] => 'gbln_value_ptr');

    # Value constructors - floats
    $ffi->attach('gbln_value_new_f32' => ['float'] => 'gbln_value_ptr');
    $ffi->attach('gbln_value_new_f64' => ['double'] => 'gbln_value_ptr');

    # Value constructors - string, bool, null
    $ffi->attach('gbln_value_new_str' => ['string', 'size_t'] => 'gbln_value_ptr');
    $ffi->attach('gbln_value_new_bool' => ['bool'] => 'gbln_value_ptr');
    $ffi->attach('gbln_value_new_null' => [] => 'gbln_value_ptr');

    # Value constructors - object, array
    $ffi->attach('gbln_value_new_object' => [] => 'gbln_value_ptr');
    $ffi->attach('gbln_value_new_array' => [] => 'gbln_value_ptr');

    # Config functions
    $ffi->attach('gbln_config_new_io' => [] => 'gbln_config_ptr');
    $ffi->attach('gbln_config_new_source' => [] => 'gbln_config_ptr');
    $ffi->attach('gbln_config_new' => ['bool', 'bool', 'uint8', 'size_t', 'bool'] => 'gbln_config_ptr');
    $ffi->attach('gbln_config_free' => ['gbln_config_ptr'] => 'void');

    # Config getters
    $ffi->attach('gbln_config_get_mini_mode' => ['gbln_config_ptr'] => 'bool');
    $ffi->attach('gbln_config_get_compress' => ['gbln_config_ptr'] => 'bool');
    $ffi->attach('gbln_config_get_compression_level' => ['gbln_config_ptr'] => 'uint8');
    $ffi->attach('gbln_config_get_indent' => ['gbln_config_ptr'] => 'size_t');
    $ffi->attach('gbln_config_get_strip_comments' => ['gbln_config_ptr'] => 'bool');

    # Config setters
    $ffi->attach('gbln_config_set_mini_mode' => ['gbln_config_ptr', 'bool'] => 'void');
    $ffi->attach('gbln_config_set_compress' => ['gbln_config_ptr', 'bool'] => 'void');
    $ffi->attach('gbln_config_set_compression_level' => ['gbln_config_ptr', 'uint8'] => 'void');
    $ffi->attach('gbln_config_set_indent' => ['gbln_config_ptr', 'size_t'] => 'void');
    $ffi->attach('gbln_config_set_strip_comments' => ['gbln_config_ptr', 'bool'] => 'void');

    # I/O functions
    $ffi->attach('gbln_write_io' => ['gbln_value_ptr', 'string', 'gbln_config_ptr'] => 'int');
    $ffi->attach('gbln_read_io' => ['string', 'gbln_value_ptr*'] => 'int');
}

1;

__END__

=head1 NAME

GBLN::FfiWrapper - FFI wrapper for libgbln C library

=head1 SYNOPSIS

    use GBLN::FfiWrapper;
    my $ffi = GBLN::FfiWrapper::get_ffi();

=head1 DESCRIPTION

Internal FFI wrapper for libgbln. Handles platform-specific library loading
and function attachment. Not intended for direct use.

=head1 FUNCTIONS

=head2 get_ffi()

Returns singleton FFI::Platypus instance with all C functions attached.

=head1 PLATFORM SUPPORT

Supports all 8 platforms:

=over 4

=item * Linux (x86_64, ARM64)

=item * FreeBSD (x86_64, ARM64)

=item * macOS (x86_64, ARM64)

=item * Windows (x86_64)

=item * Android (ARM64, x86_64)

=back

=head1 SEE ALSO

L<FFI::Platypus>, L<GBLN>

=head1 COPYRIGHT

Copyright (c) 2025 Vivian Burkhard Voss

=head1 LICENSE

Apache-2.0

=cut
