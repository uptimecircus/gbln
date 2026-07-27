# frozen_string_literal: true

# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

# Parse Tests for GBLN Ruby Binding (BETA v0.9.0 Certification #900)
#
# This template covers 24 parse tests:
# - Primitive types (15): i8, i16, i32, i64, u8, u16, u32, u64, f32, f64, bool (t/f/true/false), null, string
# - Error handling (4): invalid syntax, type mismatch, out of range, malformed input
# - UTF-8 support (3): Unicode characters, emojis, multi-byte sequences
# - Type validation (1): Type hint enforcement
# - General Function Test (1): MANDATORY round-trip test
#
# Based on actual Ruby binding test patterns from bindings/ruby/spec/gbln/integration_spec.rb
# Ruby uses Integer for all int types and Float for floats, symbols as hash keys.

require "spec_helper"

RSpec.describe "GBLN Parse Tests", :integration, :requires_c_library do
  # ========================================
  # Primitive Type Tests (15 tests)
  # ========================================

  describe "Parse i8 (signed 8-bit integer)" do
    it "parses positive i8 value" do
      result = GBLN.parse("value<i8>(42)")
      expect(result["value"]).to eq(42)
    end

    it "parses negative i8 value" do
      result = GBLN.parse("value<i8>(-42)")
      expect(result["value"]).to eq(-42)
    end

    it "parses i8 boundary values" do
      result_min = GBLN.parse("value<i8>(-128)")
      expect(result_min["value"]).to eq(-128)

      result_max = GBLN.parse("value<i8>(127)")
      expect(result_max["value"]).to eq(127)
    end
  end

  describe "Parse i16 (signed 16-bit integer)" do
    it "parses i16 value" do
      result = GBLN.parse("value<i16>(1000)")
      expect(result["value"]).to eq(1000)
    end

    it "parses i16 boundary values" do
      result_min = GBLN.parse("value<i16>(-32768)")
      expect(result_min["value"]).to eq(-32768)

      result_max = GBLN.parse("value<i16>(32767)")
      expect(result_max["value"]).to eq(32767)
    end
  end

  describe "Parse i32 (signed 32-bit integer)" do
    it "parses i32 value" do
      result = GBLN.parse("value<i32>(100000)")
      expect(result["value"]).to eq(100_000)
    end

    it "parses i32 boundary values" do
      result_min = GBLN.parse("value<i32>(-2147483648)")
      expect(result_min["value"]).to eq(-2_147_483_648)

      result_max = GBLN.parse("value<i32>(2147483647)")
      expect(result_max["value"]).to eq(2_147_483_647)
    end
  end

  describe "Parse i64 (signed 64-bit integer)" do
    it "parses i64 value" do
      result = GBLN.parse("value<i64>(9223372036854775807)")
      expect(result["value"]).to eq(9_223_372_036_854_775_807)
    end

    it "parses negative large i64 value" do
      result = GBLN.parse("value<i64>(-9223372036854775808)")
      expect(result["value"]).to eq(-9_223_372_036_854_775_808)
    end
  end

  describe "Parse u8 (unsigned 8-bit integer)" do
    it "parses u8 value" do
      result = GBLN.parse("value<u8>(255)")
      expect(result["value"]).to eq(255)
    end

    it "parses u8 zero" do
      result = GBLN.parse("value<u8>(0)")
      expect(result["value"]).to eq(0)
    end
  end

  describe "Parse u16 (unsigned 16-bit integer)" do
    it "parses u16 value" do
      result = GBLN.parse("value<u16>(65535)")
      expect(result["value"]).to eq(65_535)
    end
  end

  describe "Parse u32 (unsigned 32-bit integer)" do
    it "parses u32 value" do
      result = GBLN.parse("value<u32>(4294967295)")
      expect(result["value"]).to eq(4_294_967_295)
    end
  end

  describe "Parse u64 (unsigned 64-bit integer)" do
    it "parses u64 value" do
      result = GBLN.parse("value<u64>(18446744073709551615)")
      expect(result["value"]).to be_a(Integer)
      expect(result["value"]).to be > 0
    end
  end

  describe "Parse f32 (32-bit float)" do
    it "parses f32 value" do
      result = GBLN.parse("value<f32>(3.14159)")
      expect(result["value"]).to be_within(0.00001).of(3.14159)
    end

    it "parses negative f32 value" do
      result = GBLN.parse("value<f32>(-2.71828)")
      expect(result["value"]).to be_within(0.00001).of(-2.71828)
    end
  end

  describe "Parse f64 (64-bit float)" do
    it "parses f64 value" do
      result = GBLN.parse("value<f64>(2.718281828459045)")
      expect(result["value"]).to be_within(0.000000000001).of(2.718281828459045)
    end
  end

  describe "Parse boolean true variants" do
    it "parses 't' as true" do
      result = GBLN.parse("value<b>(t)")
      expect(result["value"]).to be true
    end

    it "parses 'true' as true" do
      result = GBLN.parse("value<b>(true)")
      expect(result["value"]).to be true
    end
  end

  describe "Parse boolean false variants" do
    it "parses 'f' as false" do
      result = GBLN.parse("value<b>(f)")
      expect(result["value"]).to be false
    end

    it "parses 'false' as false" do
      result = GBLN.parse("value<b>(false)")
      expect(result["value"]).to be false
    end
  end

  describe "Parse null value" do
    it "parses null keyword" do
      result = GBLN.parse("value<n>(null)")
      expect(result["value"]).to be_nil
    end

    it "parses empty null" do
      result = GBLN.parse("value<n>()")
      expect(result["value"]).to be_nil
    end
  end

  describe "Parse string types" do
    it "parses s16 string" do
      result = GBLN.parse("name<s16>(Alice)")
      expect(result["name"]).to eq("Alice")
    end

    it "parses s64 string" do
      result = GBLN.parse("description<s64>(This is a longer description)")
      expect(result["description"]).to eq("This is a longer description")
    end

    it "parses empty string" do
      result = GBLN.parse("empty<s8>()")
      expect(result["empty"]).to eq("")
    end
  end

  describe "Parse string with spaces" do
    it "parses string containing spaces" do
      result = GBLN.parse("message<s64>(Hello World from GBLN)")
      expect(result["message"]).to eq("Hello World from GBLN")
    end
  end

  # ========================================
  # Error Handling Tests (4 tests)
  # ========================================

  describe "Error: Invalid syntax" do
    it "raises ParseError for missing closing brace" do
      expect { GBLN.parse("invalid{syntax") }.to raise_error(GBLN::ParseError)
    end

    it "raises ParseError for missing value" do
      expect { GBLN.parse("missing<i32>") }.to raise_error(GBLN::ParseError)
    end
  end

  describe "Error: Type mismatch" do
    it "raises error for non-integer in integer type" do
      expect { GBLN.parse("value<i32>(not_a_number)") }.to raise_error(GBLN::GblnError)
    end

    it "raises error for integer in boolean type" do
      expect { GBLN.parse("value<b>(123)") }.to raise_error(GBLN::GblnError)
    end
  end

  describe "Error: Value out of range" do
    it "raises error for i8 overflow" do
      expect { GBLN.parse("value<i8>(999)") }.to raise_error(GBLN::GblnError) # 999 > 127
    end

    it "raises error for negative unsigned value" do
      expect { GBLN.parse("value<u8>(-1)") }.to raise_error(GBLN::GblnError)
    end
  end

  describe "Error: Malformed input" do
    it "raises error for missing closing paren" do
      expect { GBLN.parse("value<i32>(42") }.to raise_error(GBLN::ParseError)
    end

    it "raises error for missing opening paren" do
      expect { GBLN.parse("value<i32>42)") }.to raise_error(GBLN::ParseError)
    end
  end

  # ========================================
  # UTF-8 Support Tests (3 tests)
  # ========================================

  describe "UTF-8: Unicode characters" do
    it "parses Chinese characters" do
      result = GBLN.parse("city<s16>(北京)")
      expect(result["city"]).to eq("北京")
    end

    it "parses German umlauts" do
      result = GBLN.parse("city<s16>(München)")
      expect(result["city"]).to eq("München")
    end
  end

  describe "UTF-8: Emoji support" do
    it "parses emoji characters" do
      result = GBLN.parse("greeting<s32>(Hello 👋 World 🌍)")
      expect(result["greeting"]).to eq("Hello 👋 World 🌍")
    end
  end

  describe "UTF-8: Multi-byte sequences" do
    it "parses mixed ASCII and UTF-8" do
      result = GBLN.parse("mixed<s64>(ASCII + UTF-8: café, naïve, 日本語)")
      expect(result["mixed"]).to eq("ASCII + UTF-8: café, naïve, 日本語")
    end
  end

  # ========================================
  # Type Validation Test (1 test)
  # ========================================

  describe "Type validation: Enforce type hints" do
    it "rejects float in integer type" do
      expect { GBLN.parse("value<i8>(3.14)") }.to raise_error(GBLN::GblnError)
    end

    it "rejects string in float type" do
      expect { GBLN.parse("value<f32>(text)") }.to raise_error(GBLN::GblnError)
    end
  end

  # ========================================
  # MANDATORY: General Function Test (1 test)
  # ========================================

  describe "MANDATORY: General Function Test (BETA Certification #900)" do
    it "performs complete round-trip with complex data" do
      input_gbln = <<~GBLN.strip
        user{
          id<u32>(12345)
          name<s64>(Alice Johnson)
          age<i8>(30)
          active<b>(true)
          scores<u8>[95 87 92]
        }
      GBLN

      # Step 1: Parse GBLN input
      data = GBLN.parse(input_gbln)
      expect(data).to be_a(Hash)

      # Step 2: Access parsed data
      expect(data["user"]).to be_a(Hash)
      expect(data["user"]["id"]).to eq(12_345)
      expect(data["user"]["name"]).to eq("Alice Johnson")
      expect(data["user"]["age"]).to eq(30)
      expect(data["user"]["active"]).to be true

      expect(data["user"]["scores"]).to be_a(Array)
      expect(data["user"]["scores"].size).to eq(3)
      expect(data["user"]["scores"][0]).to eq(95)
      expect(data["user"]["scores"][1]).to eq(87)
      expect(data["user"]["scores"][2]).to eq(92)

      # Step 3: Serialize back to GBLN
      output_gbln = GBLN.to_string(data, mini: true)
      expect(output_gbln).not_to be_empty

      # Step 4: Parse again
      reparsed_data = GBLN.parse(output_gbln)
      expect(reparsed_data).to be_a(Hash)

      # Step 5: Verify data integrity (round-trip)
      expect(reparsed_data["user"]["id"]).to eq(12_345)
      expect(reparsed_data["user"]["name"]).to eq("Alice Johnson")
      expect(reparsed_data["user"]["age"]).to eq(30)
      expect(reparsed_data["user"]["active"]).to be true

      reparsed_scores = reparsed_data["user"]["scores"]
      expect(reparsed_scores.size).to eq(3)
      expect(reparsed_scores[0]).to eq(95)
      expect(reparsed_scores[1]).to eq(87)
      expect(reparsed_scores[2]).to eq(92)
    end
  end
end
