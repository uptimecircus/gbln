# frozen_string_literal: true

# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

# FFI Tests for GBLN Ruby Binding (BETA v0.9.0 Certification #900)
#
# This template covers 4 tests:
# - Library loading (1): Verify C library loads correctly
# - FFI calls (2): Direct calls to C functions via Ruby FFI
# - Error handling (1): FFI errors and exceptions
#
# Ruby uses FFI gem to call C library functions.
# Based on Ruby FFI patterns for dynamic library loading.

require "spec_helper"

RSpec.describe "GBLN FFI Tests", :integration, :requires_c_library do
  # ========================================
  # Library Loading Test (1 test)
  # ========================================

  describe "Load C library via FFI" do
    it "loads library successfully and calls functions" do
      result = GBLN.parse("test<i32>(42)")
      expect(result["test"]).to eq(42)
    end
  end

  # ========================================
  # FFI Calls Tests (2 tests)
  # ========================================

  describe "FFI call: Parse via C library" do
    it "parses GBLN through FFI layer" do
      gbln = <<~GBLN.strip
        user{
          id<u32>(12345)
          name<s64>(Alice)
        }
      GBLN

      result = GBLN.parse(gbln)

      expect(result).to be_a(Hash)
      expect(result["user"]["id"]).to eq(12_345)
      expect(result["user"]["name"]).to eq("Alice")
    end
  end

  describe "FFI call: Serialise via C library" do
    it "serialises data through FFI layer" do
      user = {
        "id" => 12_345,
        "name" => "Alice"
      }

      gbln = GBLN.to_string(user, mini: true)

      expect(gbln).not_to be_empty
      expect(gbln).to include("id")
      expect(gbln).to include("12345")
      expect(gbln).to include("Alice")
    end
  end

  # ========================================
  # Error Handling Test (1 test)
  # ========================================

  describe "FFI error handling" do
    it "converts C library errors to Ruby exceptions for invalid syntax" do
      expect { GBLN.parse("invalid{syntax") }.to raise_error(GBLN::ParseError)
    end

    it "converts C library errors to Ruby exceptions for invalid type" do
      expect { GBLN.parse("value<invalid>(42)") }.to raise_error(GBLN::GblnError)
    end

    it "converts C library errors to Ruby exceptions for out of range" do
      expect { GBLN.parse("value<i8>(999)") }.to raise_error(GBLN::GblnError)
    end
  end
end
