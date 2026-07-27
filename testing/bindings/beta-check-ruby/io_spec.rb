# frozen_string_literal: true

# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

# I/O Tests for GBLN Ruby Binding (BETA v0.9.0 Certification #900)
#
# This template covers 6 tests:
# - File operations (2): Read/write GBLN files
# - XZ compression (2): Read/write XZ-compressed GBLN files
# - Error handling (2): File not found, invalid paths, corrupted files
#
# Ruby uses File and Tempfile for file operations.
# Based on Ruby I/O patterns with automatic cleanup.

require "spec_helper"
require "tempfile"
require "tmpdir"

RSpec.describe "GBLN I/O Tests", :integration, :requires_c_library do
  let(:temp_dir) { Dir.mktmpdir("gbln_test_") }

  after do
    FileUtils.rm_rf(temp_dir) if File.exist?(temp_dir)
  end

  # ========================================
  # File Operations Tests (2 tests)
  # ========================================

  describe "Write and read GBLN file" do
    it "preserves data through file write and read" do
      test_file = File.join(temp_dir, "test.gbln")

      user = {
        "id" => 12_345,
        "name" => "Alice Johnson",
        "age" => 30,
        "active" => true
      }

      # Write to file
      File.write(test_file, GBLN.to_string(user, mini: false))
      expect(File.exist?(test_file)).to be true

      # Read from file
      read_data = GBLN.parse_file(test_file)

      expect(read_data["id"]).to eq(12_345)
      expect(read_data["name"]).to eq("Alice Johnson")
      expect(read_data["age"]).to eq(30)
      expect(read_data["active"]).to be true
    end
  end

  describe "Write and read GBLN file with formatting" do
    it "writes formatted GBLN and reads back correctly" do
      test_file = File.join(temp_dir, "test.gbln")

      data = {
        "value" => 42,
        "text" => "Hello World"
      }

      # Write with pretty formatting
      pretty_output = GBLN.to_string(data, mini: false)
      File.write(test_file, pretty_output)
      expect(File.exist?(test_file)).to be true

      # Verify file content is formatted
      content = File.read(test_file)
      expect(content).to include("\n")

      # Read back
      read_data = GBLN.parse_file(test_file)
      expect(read_data["value"]).to eq(42)
      expect(read_data["text"]).to eq("Hello World")
    end
  end

  # ========================================
  # XZ Compression Tests (2 tests)
  # ========================================

  describe "Write and read XZ-compressed GBLN file" do
    it "handles XZ compression for I/O files" do
      test_file_xz = File.join(temp_dir, "test.io.gbln.xz")

      # Create test data with 10 employees
      employees = {}
      (1..10).each do |i|
        employees["emp#{i}"] = {
          "id" => i,
          "name" => "Employee #{i}",
          "salary" => 50_000 + (i * 1000)
        }
      end

      root = { "employees" => employees }

      # Write XZ-compressed file
      GBLN.write_io(root, test_file_xz)
      expect(File.exist?(test_file_xz)).to be true

      # Verify file is compressed
      compressed_size = File.size(test_file_xz)
      expect(compressed_size).to be > 0

      # Read XZ-compressed file
      read_data = GBLN.read_io(test_file_xz)

      read_employees = read_data["employees"]
      expect(read_employees.size).to eq(10)

      emp1 = read_employees["emp1"]
      expect(emp1["id"]).to eq(1)
      expect(emp1["name"]).to eq("Employee 1")
    end
  end

  describe "XZ compression reduces file size" do
    it "achieves significant compression ratio" do
      uncompressed_path = File.join(temp_dir, "large.gbln")
      compressed_path = File.join(temp_dir, "large.io.gbln.xz")

      # Create large test data
      large_data = {}
      (0...100).each do |i|
        long_desc = "This is a longer description text that repeats. " * 10
        large_data["record#{i}"] = {
          "id" => i,
          "name" => "Name #{i}",
          "description" => long_desc
        }
      end

      root = { "data" => large_data }

      # Write uncompressed
      File.write(uncompressed_path, GBLN.to_string(root, mini: true))

      # Write compressed
      GBLN.write_io(root, compressed_path)

      uncompressed_size = File.size(uncompressed_path)
      compressed_size = File.size(compressed_path)

      # Compressed should be significantly smaller
      expect(compressed_size).to be < uncompressed_size
      expect(compressed_size).to be < (uncompressed_size / 2)
    end
  end

  # ========================================
  # Error Handling Tests (2 tests)
  # ========================================

  describe "Error: File not found" do
    it "raises IOError for non-existent file" do
      non_existent = File.join(temp_dir, "does_not_exist.gbln")

      expect { GBLN.parse_file(non_existent) }.to raise_error(GBLN::IOError)
    end

    it "raises IOError for non-existent XZ file" do
      non_existent_xz = File.join(temp_dir, "does_not_exist.io.gbln.xz")

      expect { GBLN.read_io(non_existent_xz) }.to raise_error(GBLN::IOError)
    end
  end

  describe "Error: Invalid file content" do
    it "raises ParseError for invalid GBLN content" do
      test_file = File.join(temp_dir, "invalid.gbln")

      File.write(test_file, "invalid{syntax")

      expect { GBLN.parse_file(test_file) }.to raise_error(GBLN::ParseError)
    end

    it "raises error for corrupted XZ file" do
      test_file_xz = File.join(temp_dir, "corrupted.gbln.xz")

      File.write(test_file_xz, "\x01\x02\x03\x04", mode: "wb")

      expect { GBLN.read_io(test_file_xz) }.to raise_error(GBLN::GblnError)
    end
  end
end
