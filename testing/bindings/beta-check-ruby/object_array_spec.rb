# frozen_string_literal: true

# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

# Object and Array Tests for GBLN Ruby Binding (BETA v0.9.0 Certification #900)
#
# This template covers 13 tests:
# - Object parsing (4): nested objects, empty objects, complex structures
# - Array parsing (4): typed arrays, mixed arrays, empty arrays, nested arrays
# - Object creation (2): programmatic object construction
# - Array creation (2): programmatic array construction
# - Round-trip tests (1): object/array serialization and reparsing
#
# Based on actual Ruby binding test patterns from bindings/ruby/spec/gbln/integration_spec.rb

require "spec_helper"

RSpec.describe "GBLN Object and Array Tests", :integration, :requires_c_library do
  # ========================================
  # Object Parsing Tests (4 tests)
  # ========================================

  describe "Parse nested object" do
    it "parses deeply nested object structure" do
      gbln = <<~GBLN.strip
        user{
          id<u32>(12345)
          profile{
            name<s64>(Alice Johnson)
            age<i8>(30)
            location{
              city<s32>(San Francisco)
              country<s16>(USA)
            }
          }
        }
      GBLN

      data = GBLN.parse(gbln)
      expect(data["user"]["id"]).to eq(12_345)

      profile = data["user"]["profile"]
      expect(profile["name"]).to eq("Alice Johnson")
      expect(profile["age"]).to eq(30)

      location = profile["location"]
      expect(location["city"]).to eq("San Francisco")
      expect(location["country"]).to eq("USA")
    end
  end

  describe "Parse empty object" do
    it "parses object with no fields" do
      data = GBLN.parse("empty{}")
      expect(data["empty"]).to be_a(Hash)
      expect(data["empty"]).to be_empty
    end
  end

  describe "Parse complex object structure" do
    it "parses object with mixed nested structures" do
      gbln = <<~GBLN.strip
        company{
          name<s64>(Tech Corp)
          employees<u16>(150)
          active<b>(true)
          departments{
            engineering<u8>(80)
            sales<u8>(40)
            hr<u8>(30)
          }
          ceo{
            name<s32>(John Doe)
            age<i8>(45)
          }
        }
      GBLN

      data = GBLN.parse(gbln)
      expect(data["company"]["name"]).to eq("Tech Corp")
      expect(data["company"]["employees"]).to eq(150)
      expect(data["company"]["active"]).to be true

      departments = data["company"]["departments"]
      expect(departments["engineering"]).to eq(80)
      expect(departments["sales"]).to eq(40)
      expect(departments["hr"]).to eq(30)

      ceo = data["company"]["ceo"]
      expect(ceo["name"]).to eq("John Doe")
      expect(ceo["age"]).to eq(45)
    end
  end

  describe "Parse object with all primitive types" do
    it "parses object containing every primitive type" do
      gbln = <<~GBLN.strip
        data{
          int8<i8>(-42)
          uint32<u32>(4294967295)
          float<f32>(3.14)
          text<s32>(Hello World)
          flag<b>(true)
          nothing<n>(null)
        }
      GBLN

      data = GBLN.parse(gbln)
      expect(data["data"]["int8"]).to eq(-42)
      expect(data["data"]["uint32"]).to eq(4_294_967_295)
      expect(data["data"]["float"]).to be_within(0.01).of(3.14)
      expect(data["data"]["text"]).to eq("Hello World")
      expect(data["data"]["flag"]).to be true
      expect(data["data"]["nothing"]).to be_nil
    end
  end

  # ========================================
  # Array Parsing Tests (4 tests)
  # ========================================

  describe "Parse typed array" do
    it "parses homogeneous array" do
      data = GBLN.parse("numbers<u8>[1 2 3 4 5]")
      numbers = data["numbers"]

      expect(numbers).to be_a(Array)
      expect(numbers.size).to eq(5)
      expect(numbers[0]).to eq(1)
      expect(numbers[1]).to eq(2)
      expect(numbers[2]).to eq(3)
      expect(numbers[3]).to eq(4)
      expect(numbers[4]).to eq(5)
    end
  end

  describe "Parse mixed array" do
    it "parses heterogeneous array" do
      data = GBLN.parse("mixed[<i32>(42) <s16>(hello) <b>(true) <n>(null)]")
      mixed = data["mixed"]

      expect(mixed).to be_a(Array)
      expect(mixed.size).to eq(4)
      expect(mixed[0]).to eq(42)
      expect(mixed[1]).to eq("hello")
      expect(mixed[2]).to be true
      expect(mixed[3]).to be_nil
    end
  end

  describe "Parse empty array" do
    it "parses array with no elements" do
      data = GBLN.parse("empty<i32>[]")
      expect(data["empty"]).to be_a(Array)
      expect(data["empty"]).to be_empty
    end
  end

  describe "Parse nested arrays" do
    it "parses object containing multiple arrays" do
      gbln = <<~GBLN.strip
        matrix{
          row1<i32>[1 2 3]
          row2<i32>[4 5 6]
          row3<i32>[7 8 9]
        }
      GBLN

      data = GBLN.parse(gbln)
      matrix = data["matrix"]

      row1 = matrix["row1"]
      expect(row1.size).to eq(3)
      expect(row1[0]).to eq(1)
      expect(row1[1]).to eq(2)
      expect(row1[2]).to eq(3)

      row2 = matrix["row2"]
      expect(row2.size).to eq(3)
      expect(row2[0]).to eq(4)
      expect(row2[1]).to eq(5)
      expect(row2[2]).to eq(6)
    end
  end

  # ========================================
  # Object Creation Tests (2 tests)
  # ========================================

  describe "Create object programmatically" do
    it "creates and round-trips Ruby hash" do
      user = {
        "id" => 12_345,
        "name" => "Alice Johnson",
        "age" => 30,
        "active" => true
      }

      # Serialize to GBLN
      gbln = GBLN.to_string(user, mini: true)
      expect(gbln).not_to be_empty

      # Parse back
      reparsed = GBLN.parse(gbln)
      expect(reparsed["id"]).to eq(12_345)
      expect(reparsed["name"]).to eq("Alice Johnson")
      expect(reparsed["age"]).to eq(30)
      expect(reparsed["active"]).to be true
    end
  end

  describe "Create nested object programmatically" do
    it "creates and round-trips nested Ruby hash" do
      profile = {
        "name" => "Alice",
        "location" => {
          "city" => "San Francisco",
          "country" => "USA"
        }
      }

      # Serialize to GBLN
      gbln = GBLN.to_string(profile, mini: true)
      expect(gbln).not_to be_empty

      # Parse back
      reparsed = GBLN.parse(gbln)
      location = reparsed["location"]
      expect(location["city"]).to eq("San Francisco")
      expect(location["country"]).to eq("USA")
    end
  end

  # ========================================
  # Array Creation Tests (2 tests)
  # ========================================

  describe "Create array programmatically" do
    it "creates and round-trips Ruby array" do
      numbers = [1, 2, 3, 4, 5]

      # Serialize to GBLN
      gbln = GBLN.to_string(numbers, mini: true)
      expect(gbln).not_to be_empty

      # Parse back
      reparsed = GBLN.parse(gbln)
      expect(reparsed).to be_a(Array)
      expect(reparsed.size).to eq(5)
      expect(reparsed[0]).to eq(1)
      expect(reparsed[4]).to eq(5)
    end
  end

  describe "Create mixed array programmatically" do
    it "creates and round-trips mixed Ruby array" do
      mixed = [42, "hello", true, nil]

      # Serialize to GBLN
      gbln = GBLN.to_string(mixed, mini: true)
      expect(gbln).not_to be_empty

      # Parse back
      reparsed = GBLN.parse(gbln)
      expect(reparsed.size).to eq(4)
      expect(reparsed[0]).to eq(42)
      expect(reparsed[1]).to eq("hello")
      expect(reparsed[2]).to be true
      expect(reparsed[3]).to be_nil
    end
  end

  # ========================================
  # Round-Trip Test (1 test)
  # ========================================

  describe "Round-trip: Complex object with arrays" do
    it "preserves data through parse-serialize-parse cycle" do
      input_gbln = <<~GBLN.strip
        company{
          name<s64>(Tech Corp)
          employees<u16>(150)
          departments[
            {
              name<s32>(Engineering)
              headcount<u8>(80)
            }
            {
              name<s32>(Sales)
              headcount<u8>(40)
            }
          ]
        }
      GBLN

      # Parse
      data = GBLN.parse(input_gbln)
      expect(data["company"]["name"]).to eq("Tech Corp")
      expect(data["company"]["employees"]).to eq(150)

      departments = data["company"]["departments"]
      expect(departments.size).to eq(2)

      dept1 = departments[0]
      expect(dept1["name"]).to eq("Engineering")
      expect(dept1["headcount"]).to eq(80)

      # Serialize
      output_gbln = GBLN.to_string(data, mini: true)
      expect(output_gbln).not_to be_empty

      # Reparse
      reparsed = GBLN.parse(output_gbln)
      expect(reparsed["company"]["name"]).to eq("Tech Corp")
      expect(reparsed["company"]["employees"]).to eq(150)

      reparsed_depts = reparsed["company"]["departments"]
      expect(reparsed_depts.size).to eq(2)
    end
  end
end
