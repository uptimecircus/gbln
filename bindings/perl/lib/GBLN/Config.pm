# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

package GBLN::Config;

use strict;
use warnings;
use Carp qw(croak);

our $VERSION = '0.1.0';

# Create new configuration object
sub new {
    my ($class, %args) = @_;

    my $self = {
        mini_mode         => $args{mini_mode} // 1,
        compress          => $args{compress} // 1,
        compression_level => $args{compression_level} // 6,
        indent            => $args{indent} // 2,
        strip_comments    => $args{strip_comments} // 1,
    };

    # Validate
    if ($self->{compression_level} < 0 || $self->{compression_level} > 9) {
        croak "compression_level must be 0-9, got $self->{compression_level}";
    }

    if ($self->{indent} < 0) {
        croak "indent must be >= 0, got $self->{indent}";
    }

    return bless $self, $class;
}

# Getters
sub mini_mode         { $_[0]->{mini_mode} }
sub compress          { $_[0]->{compress} }
sub compression_level { $_[0]->{compression_level} }
sub indent            { $_[0]->{indent} }
sub strip_comments    { $_[0]->{strip_comments} }

1;

__END__

=head1 NAME

GBLN::Config - Configuration for GBLN I/O operations

=head1 SYNOPSIS

    use GBLN::Config;

    # Default I/O config (MINI + XZ compressed)
    my $config = GBLN::Config->new();

    # Custom config
    my $config = GBLN::Config->new(
        mini_mode         => 1,
        compress          => 1,
        compression_level => 6,
        indent            => 2,
        strip_comments    => 1,
    );

=head1 DESCRIPTION

Configuration object for controlling GBLN serialisation and I/O behaviour.

=head1 CONSTRUCTOR

=head2 new(%options)

Create new configuration object.

Options:

=over 4

=item * C<mini_mode> - Use MINI GBLN format (no whitespace). Default: 1

=item * C<compress> - Enable XZ compression. Default: 1

=item * C<compression_level> - XZ compression level (0-9). Default: 6

=item * C<indent> - Indentation width for pretty format. Default: 2

=item * C<strip_comments> - Remove comments in I/O files. Default: 1

=back

=head1 METHODS

=head2 mini_mode()

Get mini_mode setting.

=head2 compress()

Get compress setting.

=head2 compression_level()

Get compression_level setting.

=head2 indent()

Get indent setting.

=head2 strip_comments()

Get strip_comments setting.

=head1 EXAMPLES

    # No compression
    my $config = GBLN::Config->new(compress => 0);
    GBLN::Io::write_io($data, 'output.io.gbln', $config);

    # Pretty format with 4-space indentation
    my $config = GBLN::Config->new(
        mini_mode => 0,
        indent    => 4,
    );

=head1 SEE ALSO

L<GBLN::Io>, L<GBLN>

=head1 COPYRIGHT

Copyright (c) 2025 Vivian Burkhard Voss

=head1 LICENSE

Apache-2.0

=cut
