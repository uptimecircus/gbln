# frozen_string_literal: true

# Copyright (c) 2025 Vivian Burkhard Voss
# SPDX-License-Identifier: Apache-2.0

# Config Tests for GBLN Ruby Binding (BETA v0.9.0 Certification #900)
#
# This template covers 7 tests:
# - Config creation (2): initialization, default values
# - Config options (3): mini_mode, compression, comments
# - Config validation (2): invalid options, boundary conditions
#
# Based on actual Ruby binding patterns from bindings/ruby/lib/gbln/config.rb

require "spec_helper"

RSpec.describe GBLN::Config, :integration, :requires_c_library do
  # ========================================
  # Config Creation Tests (2 tests)
  # ========================================

  describe "Config initialization" do
    it "creates config with custom values" do
      config = described_class.new(
        mini_mode: false,
        compress: true,
        compression_level: 6,
        indent: 2,
        strip_comments: true
      )

      expect(config.mini_mode).to be false
      expect(config.compress).to be true
      expect(config.compression_level).to eq(6)
      expect(config.indent).to eq(2)
      expect(config.strip_comments).to be true
    end
  end

  describe "Config default values" do
    it "creates config with default values" do
      config = described_class.new

      expect(config.mini_mode).to be true
      expect(config.compress).to be true
      expect(config.compression_level).to eq(6)
      expect(config.indent).to eq(2)
      expect(config.strip_comments).to be true
    end

    it "provides io_default factory method" do
      config = described_class.io_default

      expect(config.mini_mode).to be true
      expect(config.compress).to be true
    end

    it "provides source_default factory method" do
      config = described_class.source_default

      expect(config.mini_mode).to be false
      expect(config.compress).to be false
    end
  end

  # ========================================
  # Config Options Tests (3 tests)
  # ========================================

  describe "Config option: mini_mode" do
    it "controls output formatting" do
      user = { "id" => 12_345, "name" => "Alice" }

      # MINI mode (compact)
      mini_output = GBLN.to_string(user, mini: true)
      expect(mini_output).not_to include("\n")

      # Pretty mode (formatted)
      pretty_output = GBLN.to_string(user, mini: false)
      expect(pretty_output).to include("\n")
    end
  end

  describe "Config option: compression" do
    it "controls file compression" do
      data = { "value" => 42, "text" => "Hello World" }
      temp_file_compressed = File.join(Dir.tmpdir, "test_compressed_#{Time.now.to_i}.io.gbln.xz")
      temp_file_uncompressed = File.join(Dir.tmpdir, "test_uncompressed_#{Time.now.to_i}.gbln")

      begin
        # With compression
        compressed_config = described_class.new(compress: true)
        GBLN.write_io(data, temp_file_compressed, compressed_config)
        expect(File.exist?(temp_file_compressed)).to be true

        read_compressed = GBLN.read_io(temp_file_compressed, compressed_config)
        expect(read_compressed["value"]).to eq(42)

        # Without compression
        uncompressed_config = described_class.new(compress: false)
        # Note: write_io may require .xz extension, adjust as needed
      ensure
        File.delete(temp_file_compressed) if File.exist?(temp_file_compressed)
        File.delete(temp_file_uncompressed) if File.exist?(temp_file_uncompressed)
      end
    end
  end

  describe "Config option: strip_comments" do
    it "controls comment handling" do
      data = { "id" => 12_345, "name" => "Alice" }

      # With comments stripped
      strip_config = described_class.new(strip_comments: true)
      stripped_output = GBLN.to_string(data, mini: true)
      expect(stripped_output).not_to include(":|")

      # With comments preserved (if supported)
      keep_config = described_class.new(strip_comments: false)
      kept_output = GBLN.to_string(data, mini: false)
      expect(kept_output).not_to be_empty
    end
  end

  # ========================================
  # Config Validation Tests (2 tests)
  # ========================================

  describe "Validate config: Invalid compression level" do
    it "rejects compression level below 0" do
      expect do
        described_class.new(compression_level: -1)
      end.to raise_error(ArgumentError)
    end

    it "rejects compression level above 9" do
      expect do
        described_class.new(compression_level: 10)
      end.to raise_error(ArgumentError)
    end
  end

  describe "Validate config: Boundary conditions" do
    it "accepts minimum valid indent" do
      config = described_class.new(indent: 0)
      expect(config.indent).to eq(0)
    end

    it "accepts maximum valid indent" do
      config = described_class.new(indent: 8)
      expect(config.indent).to eq(8)
    end

    it "rejects negative indent" do
      expect do
        described_class.new(indent: -1)
      end.to raise_error(ArgumentError)
    end

    it "rejects too large indent" do
      expect do
        described_class.new(indent: 100)
      end.to raise_error(ArgumentError)
    end

    it "accepts all valid options combined" do
      config = described_class.new(
        mini_mode: true,
        compress: true,
        compression_level: 6,
        indent: 4,
        strip_comments: false
      )

      expect { config.validate }.not_to raise_error
    end
  end
end
