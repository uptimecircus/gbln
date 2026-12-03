# all.tcl --
#
#	GBLN Tcl Extension - Test Suite Runner
#
#	Copyright 2025 Vivian Voss
#	SPDX-License-Identifier: Apache-2.0

package require Tcl 8.6-
package require tcltest 2.5

namespace import ::tcltest::*

configure {*}$argv -testdir [file dirname [file normalize [info script]]]

runAllTests
