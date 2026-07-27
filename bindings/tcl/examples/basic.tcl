#!/usr/bin/env tclsh
#
# GBLN Tcl Binding - Basic Example
#
# Copyright 2025 Vivian Voss
# SPDX-License-Identifier: Apache-2.0

package require gbln

puts "=== GBLN Tcl Binding - Basic Example ===\n"

# Example 1: Parse simple value
puts "1. Parse simple integer:"
set age [::gbln::parse {age<i8>(25)}]
puts "   Result: $age\n"

# Example 2: Parse object
puts "2. Parse user object:"
set gbln_user {user{id<u32>(12345)name<s64>(Alice Johnson)age<i8>(25)active<b>(t)}}
set user [::gbln::parse $gbln_user]
puts "   ID: [dict get $user id]"
puts "   Name: [dict get $user name]"
puts "   Age: [dict get $user age]"
puts "   Active: [dict get $user active]\n"

# Example 3: Parse array
puts "3. Parse number array:"
set numbers [::gbln::parse {scores<i32>[95 87 92 88 91]}]
puts "   Scores: $numbers"
puts "   First score: [lindex $numbers 0]"
puts "   Average: [expr {([join $numbers +]) / [llength $numbers]}]\n"

# Example 4: Serialise to GBLN
puts "4. Serialise Tcl dict to GBLN:"
set data [dict create \
    name "Bob Smith" \
    department "Engineering" \
    salary 85000 \
    remote 1]
set gbln_str [::gbln::to_string $data]
puts "   Compact: $gbln_str"
set pretty_str [::gbln::to_string_pretty $data]
puts "   Pretty:\n$pretty_str\n"

# Example 5: Nested structures
puts "5. Parse nested structure:"
set nested {
    company{
        name<s64>(TechCorp)
        employees<u16>(250)
        departments[
            {name<s32>(Engineering)headcount<u8>(50)}
            {name<s32>(Sales)headcount<u8>(30)}
            {name<s32>(Support)headcount<u8>(20)}
        ]
    }
}
set company [::gbln::parse $nested]
puts "   Company: [dict get $company name]"
puts "   Employees: [dict get $company employees]"
set depts [dict get $company departments]
puts "   Departments:"
foreach dept $depts {
    puts "     - [dict get $dept name]: [dict get $dept headcount] people"
}
puts ""

# Example 6: Round-trip conversion
puts "6. Round-trip conversion:"
set original {config{timeout<u16>(30)retries<u8>(3)verbose<b>(t)}}
set parsed [::gbln::parse $original]
set reserialized [::gbln::to_string $parsed]
set reparsed [::gbln::parse $reserialized]
puts "   Original == Reparsed: [expr {[dict get $parsed timeout] == [dict get $reparsed timeout]}]"
puts "   Timeout: [dict get $reparsed timeout] seconds\n"

# Example 7: Type validation
puts "7. Type validation (demonstrating error handling):"
if {[catch {::gbln::parse {age<i8>(999)}} err]} {
    puts "   ✓ Caught range error: Out of range for i8"
} else {
    puts "   ✗ Should have failed validation"
}

if {[catch {::gbln::parse {name<s8>(VeryLongNameHere)}} err]} {
    puts "   ✓ Caught length error: String exceeds s8 limit"
} else {
    puts "   ✗ Should have failed validation"
}
puts ""

puts "=== All examples completed successfully! ==="
