#!/bin/bash -norc
dnl	This file is an input file used by the GNU "autoconf" program to
dnl	generate the file "configure", which is run during Tcl installation
dnl	to configure the system for the local environment.

#-----------------------------------------------------------------------
# GBLN Tcl Extension - TEA Configuration
#
# Copyright 2025 Vivian Voss
# SPDX-License-Identifier: Apache-2.0
#-----------------------------------------------------------------------

AC_INIT([gbln], [0.10.2])

#--------------------------------------------------------------------
# Call TEA_INIT as the first TEA_ macro to set up initial vars.
# This will define a ${TEA_PLATFORM} variable == "unix" or "windows".
#--------------------------------------------------------------------

TEA_INIT([3.13])

AC_CONFIG_AUX_DIR(tclconfig)

#--------------------------------------------------------------------
# Load the tclConfig.sh file
#--------------------------------------------------------------------

TEA_PATH_TCLCONFIG
TEA_LOAD_TCLCONFIG

#--------------------------------------------------------------------
# Load the tkConfig.sh file if necessary (we don't use Tk)
#--------------------------------------------------------------------

# TEA_PATH_TKCONFIG
# TEA_LOAD_TKCONFIG

#-----------------------------------------------------------------------
# Handle the --prefix=... option by defaulting to what Tcl gave.
#-----------------------------------------------------------------------

if test "${prefix}" = "NONE"; then
    prefix_default=yes
    if test x"${TCL_PREFIX}" != x; then
	{ echo "configure: WARNING: --prefix defaulting to TCL_PREFIX ${TCL_PREFIX}" 1>&2; echo "configure: WARNING: --prefix defaulting to TCL_PREFIX ${TCL_PREFIX}" 1>&5; }
	prefix=${TCL_PREFIX}
    else
	{ echo "configure: WARNING: --prefix defaulting to /usr/local" 1>&2; echo "configure: WARNING: --prefix defaulting to /usr/local" 1>&5; }
	prefix=/usr/local
    fi
fi
if test "${exec_prefix}" = "NONE" -a x"${prefix_default}" = x"yes" \
    -o x"${exec_prefix_default}" = x"yes" ; then
    if test x"${TCL_EXEC_PREFIX}" != x; then
	{ echo "configure: WARNING: --exec-prefix defaulting to TCL_EXEC_PREFIX ${TCL_EXEC_PREFIX}" 1>&2; echo "configure: WARNING: --exec-prefix defaulting to TCL_EXEC_PREFIX ${TCL_EXEC_PREFIX}" 1>&5; }
	exec_prefix=${TCL_EXEC_PREFIX}
    else
	{ echo "configure: WARNING: --exec-prefix defaulting to ${prefix}" 1>&2; echo "configure: WARNING: --exec-prefix defaulting to ${prefix}" 1>&5; }
	exec_prefix=$prefix
    fi
fi

#-----------------------------------------------------------------------
# Standard compiler checks.
#-----------------------------------------------------------------------

TEA_SETUP_COMPILER

#-----------------------------------------------------------------------
# Specify the C source files to compile in TEA_ADD_SOURCES.
#-----------------------------------------------------------------------

TEA_ADD_SOURCES([generic/gbln.c generic/gbln_commands.c generic/gbln_conversion.c])
TEA_ADD_HEADERS([generic/gbln.h])
# The C FFI: its header, and libgbln (pass its directory as LDFLAGS,
# e.g. LDFLAGS="-L../../core/ffi/libs/macos-arm64")
TEA_ADD_INCLUDES([-I\${srcdir}/../../core/ffi/include])
TEA_ADD_LIBS([-lgbln])
TEA_ADD_CFLAGS([])
TEA_ADD_STUB_SOURCES([])
TEA_ADD_TCL_SOURCES([library/gbln.tcl])

#--------------------------------------------------------------------
# Check for platform-specific settings
#--------------------------------------------------------------------

# libgbln is linked directly; no platform needs -ldl

#--------------------------------------------------------------------
# Choose which headers you need. Extension authors should try very
# hard to only rely on the Tcl public header files.
#--------------------------------------------------------------------

TEA_PUBLIC_TCL_HEADERS
# TEA_PRIVATE_TCL_HEADERS

#--------------------------------------------------------------------
# Check whether --enable-threads or --disable-threads was given.
#--------------------------------------------------------------------

TEA_ENABLE_THREADS

#--------------------------------------------------------------------
# The statement below defines a collection of symbols related to
# building as a shared library instead of a static library.
#--------------------------------------------------------------------

TEA_ENABLE_SHARED

#--------------------------------------------------------------------
# This macro figures out what flags to use with the compiler/linker
# when building shared/static debug/optimized objects.
#--------------------------------------------------------------------

TEA_CONFIG_CFLAGS

#--------------------------------------------------------------------
# Set the default compiler switches based on the --enable-symbols option.
#--------------------------------------------------------------------

TEA_ENABLE_SYMBOLS

#--------------------------------------------------------------------
# This macro generates a line to use when building a library.
#--------------------------------------------------------------------

TEA_MAKE_LIB

#--------------------------------------------------------------------
# Determine the name of the tclsh and/or wish executables in the
# Tcl and Tk build directories or the location they were installed
# into. These paths are used to support running test cases only.
#--------------------------------------------------------------------

TEA_PROG_TCLSH
# TEA_PROG_WISH

#--------------------------------------------------------------------
# Finally, substitute all of the various values into the Makefile.
#--------------------------------------------------------------------

AC_OUTPUT([Makefile pkgIndex.tcl])
