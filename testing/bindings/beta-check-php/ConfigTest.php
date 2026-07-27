<?php

// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

declare(strict_types=1);

namespace GBLN\Tests;

use GBLN\Config;
use GBLN\Serialiser;
use GBLN\Parser;
use PHPUnit\Framework\TestCase;

final class ConfigTest extends TestCase
{
    public function testCreateConfigWithCustomValues(): void
    {
        $config = new Config(
            miniMode: false,
            compress: true,
            compressionLevel: 6,
            indent: 2,
            stripComments: true
        );

        $this->assertFalse($config->miniMode);
        $this->assertTrue($config->compress);
        $this->assertSame(6, $config->compressionLevel);
        $this->assertSame(2, $config->indent);
        $this->assertTrue($config->stripComments);
    }

    public function testCreateConfigWithDefaults(): void
    {
        $config = new Config();

        $this->assertTrue($config->miniMode);
        $this->assertTrue($config->compress);
        $this->assertSame(6, $config->compressionLevel);
        $this->assertSame(2, $config->indent);
        $this->assertTrue($config->stripComments);
    }

    public function testConfigMiniMode(): void
    {
        $data = ['id' => 12345, 'name' => 'Alice'];

        $miniConfig = new Config(miniMode: true);
        $miniOutput = Serialiser::toString($data, $miniConfig);
        $this->assertStringNotContainsString("\n", $miniOutput);

        $prettyConfig = new Config(miniMode: false, indent: 2);
        $prettyOutput = Serialiser::toString($data, $prettyConfig);
        $this->assertStringContainsString("\n", $prettyOutput);
    }

    public function testConfigCompression(): void
    {
        $config = new Config(compress: true, compressionLevel: 9);
        $this->assertTrue($config->compress);
        $this->assertSame(9, $config->compressionLevel);

        $uncompressed = new Config(compress: false);
        $this->assertFalse($uncompressed->compress);
    }

    public function testConfigStripComments(): void
    {
        $data = ['id' => 12345];

        $stripConfig = new Config(stripComments: true);
        $output = Serialiser::toString($data, $stripConfig);
        $this->assertStringNotContainsString(':|', $output);
    }

    public function testConfigInvalidCompressionLevel(): void
    {
        $this->expectException(\InvalidArgumentException::class);
        new Config(compressionLevel: -1);
    }

    public function testConfigBoundaryConditions(): void
    {
        $minIndent = new Config(indent: 0);
        $this->assertSame(0, $minIndent->indent);

        $maxIndent = new Config(indent: 8);
        $this->assertSame(8, $maxIndent->indent);

        $this->expectException(\InvalidArgumentException::class);
        new Config(indent: -1);
    }
}
