// Copyright (c) 2026 Vivian Voss
// SPDX-License-Identifier: Apache-2.0

using Xunit;

namespace GBLN.Tests;

/// <summary>
/// A GBLN document is a dictionary of named records. Many tests read a
/// document of one record and examine its value.
/// </summary>
internal static class TestDocument
{
    /// <summary>
    /// The value of a document's only record; fails if the document does not
    /// hold exactly one record.
    /// </summary>
    internal static object? SingleRecord(object? document)
    {
        var records = Assert.IsType<Dictionary<string, object?>>(document);
        return Assert.Single(records).Value;
    }
}
