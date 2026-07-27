using Xunit;
using GBLN;

namespace GBLN.Tests;

/// <summary>
/// FFI (Foreign Function Interface) Tests for GBLN C# Binding (BETA v0.9.0 Certification #900)
///
/// This template covers 4 tests:
/// - Library loading (1): Verify C library loads correctly
/// - FFI calls (2): Direct calls to C functions via P/Invoke
/// - Error handling (1): FFI errors and exceptions
///
/// C# uses P/Invoke (Platform Invocation Services) to call C library functions.
/// The GBLN C# binding loads libgbln.so (Linux), libgbln.dylib (macOS), or gbln.dll (Windows).
///
/// Based on C# FFI patterns for P/Invoke bindings.
/// </summary>
public class FfiTests
{
    // ========================================
    // Library Loading Test (1 test)
    // ========================================

    [Fact]
    public void LoadLibrary_ViaPInvoke_LoadsSuccessfully()
    {
        // The library should already be loaded when GBLN namespace is initialized
        // This test verifies it loaded successfully by calling a function

        const string gbln = "test<i32>(42)";
        var result = Parser.Parse(gbln);

        Assert.NotNull(result);
        Assert.Equal(42L, result);
    }

    // ========================================
    // FFI Calls Tests (2 tests)
    // ========================================

    [Fact]
    public void FfiCall_ParseViaCLibrary_ReturnsCorrectData()
    {
        // Arrange
        const string gbln = @"user{
            id<u32>(12345)
            name<s64>(Alice)
        }";

        // Act: This call goes through P/Invoke to C FFI
        var result = Parser.Parse(gbln);

        // Assert
        Assert.NotNull(result);
        var dict = Assert.IsType<Dictionary<string, object?>>(result);
        Assert.Equal(12345L, dict["id"]);
        Assert.Equal("Alice", dict["name"]);
    }

    [Fact]
    public void FfiCall_SerialiseViaCLibrary_ReturnsCorrectGbln()
    {
        // Arrange
        var user = new Dictionary<string, object?>
        {
            ["id"] = 12345L,
            ["name"] = "Alice"
        };

        // Act: Serialise via C FFI
        var gbln = Serialiser.Serialise(user);

        // Assert
        Assert.NotNull(gbln);
        Assert.NotEmpty(gbln);
        Assert.Contains("id", gbln);
        Assert.Contains("12345", gbln);
        Assert.Contains("Alice", gbln);
    }

    // ========================================
    // Error Handling Test (1 test)
    // ========================================

    [Fact]
    public void FfiErrorHandling_InvalidInput_ThrowsException()
    {
        // Test that FFI errors are properly caught and converted to C# exceptions

        // Invalid GBLN should throw exception from C library
        Assert.Throws<ParseException>(() => Parser.Parse("invalid{syntax"));

        // Malformed type hint
        Assert.Throws<ParseException>(() => Parser.Parse("value<invalid>(42)"));

        // Out of range value
        Assert.Throws<ParseException>(() => Parser.Parse("value<i8>(999)")); // 999 exceeds i8 range
    }
}
