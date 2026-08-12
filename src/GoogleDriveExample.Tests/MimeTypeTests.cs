// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MimeTypeTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the MIME type lookup of the <see cref="CustomGDriveService" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace GoogleDriveExample.Tests;

/// <summary>
/// A class to test the MIME type lookup of the <see cref="CustomGDriveService"/> class. It is the only part of the
/// service that needs no authenticated <see cref="Google.Apis.Drive.v3.DriveService"/>.
/// </summary>
[TestClass]
public class MimeTypeTests
{
    /// <summary>
    /// The MIME type the lookup falls back to.
    /// </summary>
    private const string DefaultMimeType = "application/unknown";

    /// <summary>
    /// Checks whether a file name without an extension returns the default MIME type.
    /// </summary>
    [TestMethod]
    public void GetMimeTypeReturnsTheDefaultForAFileWithoutExtension()
    {
        Assert.AreEqual(DefaultMimeType, CustomGDriveService.GetMimeType("Test"));
    }

    /// <summary>
    /// Checks whether an empty file name returns the default MIME type instead of reading the
    /// HKEY_CLASSES_ROOT key itself, which is what an empty sub key name would open.
    /// </summary>
    [TestMethod]
    public void GetMimeTypeReturnsTheDefaultForAnEmptyFileName()
    {
        Assert.AreEqual(DefaultMimeType, CustomGDriveService.GetMimeType(string.Empty));
    }

    /// <summary>
    /// Checks whether an extension that no program has registered returns the default MIME type.
    /// </summary>
    [TestMethod]
    public void GetMimeTypeReturnsTheDefaultForAnUnknownExtension()
    {
        Assert.AreEqual(DefaultMimeType, CustomGDriveService.GetMimeType("Test.thisisnoextension"));
    }

    /// <summary>
    /// Checks whether the spelling of the extension does not matter.
    /// </summary>
    [TestMethod]
    public void GetMimeTypeIgnoresTheCaseOfTheExtension()
    {
        Assert.AreEqual(CustomGDriveService.GetMimeType("Test.tif"), CustomGDriveService.GetMimeType("Test.TIF"));
    }

    /// <summary>
    /// Checks whether the extension is lowercased with the invariant culture. In a culture with a dotless i, such
    /// as Turkish, a culture aware ToLower turns the I of .TIF into ı and the registry key .tıf does not exist.
    /// The test only proves that on a machine that has a MIME type registered for .tif, everywhere else both
    /// calls return the default.
    /// </summary>
    [TestMethod]
    public void GetMimeTypeIgnoresTheCultureOfTheCurrentThread()
    {
        var currentCulture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");
            Assert.AreEqual(CustomGDriveService.GetMimeType("Test.tif"), CustomGDriveService.GetMimeType("Test.TIF"));
        }
        finally
        {
            CultureInfo.CurrentCulture = currentCulture;
        }
    }
}
