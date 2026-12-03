# gbln.tcl --
#
#	GBLN Tcl Extension - Pure Tcl Helper Library
#
#	Copyright 2025 Vivian Voss
#	SPDX-License-Identifier: Apache-2.0
#
#	Provides convenience wrappers and utilities for GBLN operations.

package require gbln
package provide gbln 0.10.2

namespace eval ::gbln {
    namespace export parse parse_file to_string to_string_pretty \
                     write_io read_io config
}

# Convenience wrapper for parsing with error handling
proc ::gbln::safe_parse {gbln_string} {
    if {[catch {::gbln::parse $gbln_string} result]} {
        return -code error "GBLN parse error: $result"
    }
    return $result
}

# Convenience wrapper for file parsing with error handling
proc ::gbln::safe_parse_file {file_path} {
    if {[catch {::gbln::parse_file $file_path} result]} {
        return -code error "GBLN parse_file error: $result"
    }
    return $result
}

# Write to file with compression (simplified interface)
proc ::gbln::write_compressed {value file_path} {
    return [::gbln::write_io $value $file_path -compression 1]
}

# Read from file with compression (simplified interface)
proc ::gbln::read_compressed {file_path} {
    return [::gbln::read_io $file_path -compression 1]
}

# Round-trip test helper
proc ::gbln::round_trip {value} {
    set gbln_str [::gbln::to_string $value]
    return [::gbln::parse $gbln_str]
}

# Pretty-print helper
proc ::gbln::format {gbln_string} {
    set value [::gbln::parse $gbln_string]
    return [::gbln::to_string_pretty $value]
}

# Validate GBLN string (returns 1 if valid, 0 otherwise)
proc ::gbln::validate {gbln_string} {
    if {[catch {::gbln::parse $gbln_string}]} {
        return 0
    }
    return 1
}

# Get value at path in nested structure
# Example: ::gbln::get_path $data {user name}
proc ::gbln::get_path {data path} {
    set current $data
    foreach key $path {
        if {[dict exists $current $key]} {
            set current [dict get $current $key]
        } else {
            return -code error "Key not found: $key"
        }
    }
    return $current
}

# Set value at path in nested structure
# Example: ::gbln::set_path data {user name} "Alice"
proc ::gbln::set_path {data_var path value} {
    upvar 1 $data_var data

    if {[llength $path] == 0} {
        return -code error "Path cannot be empty"
    }

    if {[llength $path] == 1} {
        dict set data [lindex $path 0] $value
        return
    }

    # Navigate to parent
    set parent_path [lrange $path 0 end-1]
    set key [lindex $path end]

    set parent $data
    foreach p $parent_path {
        if {![dict exists $parent $p]} {
            dict set parent $p [dict create]
        }
        set parent [dict get $parent $p]
    }

    dict set parent $key $value

    # Update original data
    set temp $data
    foreach p [lreverse $parent_path] {
        dict set temp $p $parent
        set parent $temp
    }
    set data $parent
}
