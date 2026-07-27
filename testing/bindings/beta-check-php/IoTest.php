<?php

// Copyright (c) 2025 Vivian Burkhard Voss
// SPDX-License-Identifier: Apache-2.0

declare(strict_types=1);

namespace GBLN\Tests;

use GBLN\Parser;
use GBLN\Serialiser;
use GBLN\Io;
use GBLN\Config;
use GBLN\Exceptions\IOException;
use PHPUnit\Framework\TestCase;

final class IoTest extends TestCase
{
    private string $tempDir;

    protected function setUp(): void
    {
        $this->tempDir = sys_get_temp_dir() . '/gbln_test_' . uniqid();
        mkdir($this->tempDir);
    }

    protected function tearDown(): void
    {
        if (is_dir($this->tempDir)) {
            array_map('unlink', glob("$this->tempDir/*.*"));
            rmdir($this->tempDir);
        }
    }

    public function testWriteAndReadFile(): void
    {
        $testFile = $this->tempDir . '/test.gbln';
        $user = [
            'id' => 12345,
            'name' => 'Alice Johnson',
            'age' => 30,
            'active' => true
        ];

        Io::writeFile($testFile, $user);
        $this->assertFileExists($testFile);

        $readData = Io::readFile($testFile);
        $this->assertSame(12345, $readData['id']);
        $this->assertSame('Alice Johnson', $readData['name']);
        $this->assertSame(30, $readData['age']);
        $this->assertTrue($readData['active']);
    }

    public function testWriteFileWithConfig(): void
    {
        $testFile = $this->tempDir . '/test.gbln';
        $data = ['value' => 42, 'text' => 'Hello World'];

        $prettyConfig = new Config(miniMode: false, indent: 2);
        Io::writeFile($testFile, $data, $prettyConfig);

        $content = file_get_contents($testFile);
        $this->assertStringContainsString("\n", $content);

        $readData = Io::readFile($testFile);
        $this->assertSame(42, $readData['value']);
    }

    public function testWriteAndReadXzFile(): void
    {
        $testFileXz = $this->tempDir . '/test.gbln.xz';

        $employees = [];
        for ($i = 1; $i <= 10; $i++) {
            $employees["emp$i"] = [
                'id' => $i,
                'name' => "Employee $i",
                'salary' => 50000 + ($i * 1000)
            ];
        }
        $root = ['employees' => $employees];

        $config = new Config(compress: true);
        Io::writeFile($testFileXz, $root, $config);
        $this->assertFileExists($testFileXz);

        $compressedSize = filesize($testFileXz);
        $this->assertGreaterThan(0, $compressedSize);

        $readData = Io::readFile($testFileXz, $config);
        $this->assertCount(10, $readData['employees']);
        $this->assertSame(1, $readData['employees']['emp1']['id']);
    }

    public function testXzCompressionRatio(): void
    {
        $uncompressedPath = $this->tempDir . '/large.gbln';
        $compressedPath = $this->tempDir . '/large.gbln.xz';

        $largeData = [];
        for ($i = 0; $i < 100; $i++) {
            $largeData["record$i"] = [
                'id' => $i,
                'name' => "Name $i",
                'description' => str_repeat('This is a longer description text that repeats. ', 10)
            ];
        }
        $root = ['data' => $largeData];

        $uncompressedConfig = new Config(compress: false);
        Io::writeFile($uncompressedPath, $root, $uncompressedConfig);

        $compressedConfig = new Config(compress: true);
        Io::writeFile($compressedPath, $root, $compressedConfig);

        $uncompressedSize = filesize($uncompressedPath);
        $compressedSize = filesize($compressedPath);

        $this->assertLessThan($uncompressedSize, $compressedSize);
        $this->assertLessThan($uncompressedSize / 2, $compressedSize);
    }

    public function testErrorFileNotFound(): void
    {
        $nonExistent = $this->tempDir . '/does_not_exist.gbln';

        $this->expectException(IOException::class);
        Io::readFile($nonExistent);
    }

    public function testErrorInvalidContent(): void
    {
        $testFile = $this->tempDir . '/invalid.gbln';
        file_put_contents($testFile, 'invalid{syntax');

        $this->expectException(\Exception::class);
        Io::readFile($testFile);
    }
}
