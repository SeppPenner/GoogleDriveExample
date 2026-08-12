// --------------------------------------------------------------------------------------------------------------------
// <copyright file="UploadProgressChangedEventArgsTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="UploadProgressChangedEventArgs" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace GoogleDriveExample.Tests;

/// <summary>
/// A class to test the <see cref="UploadProgressChangedEventArgs"/> class.
/// </summary>
[TestClass]
public class UploadProgressChangedEventArgsTests
{
    /// <summary>
    /// Checks whether the upload status given to the constructor is what GetStatus returns.
    /// </summary>
    [TestMethod]
    public void GetStatusReturnsTheUploadStatusGivenToTheConstructor()
    {
        var eventArgs = new UploadProgressChangedEventArgs(UploadStatus.Uploading, 512);

        Assert.AreEqual(UploadStatus.Uploading, eventArgs.GetStatus());
    }

    /// <summary>
    /// Checks whether the byte count given to the constructor is what GetSentBytes returns.
    /// </summary>
    [TestMethod]
    public void GetSentBytesReturnsTheByteCountGivenToTheConstructor()
    {
        var eventArgs = new UploadProgressChangedEventArgs(UploadStatus.Uploading, 512);

        Assert.AreEqual(512L, eventArgs.GetSentBytes());
    }

    /// <summary>
    /// Checks whether the file name stays empty as long as nobody sets it. The constructor does not ask for it,
    /// the service fills the property while it uploads.
    /// </summary>
    [TestMethod]
    public void FileNameIsEmptyUntilItIsSet()
    {
        var eventArgs = new UploadProgressChangedEventArgs(UploadStatus.Starting, 0);

        Assert.AreEqual(string.Empty, eventArgs.FileName);
    }

    /// <summary>
    /// Checks whether the arguments can be handled as <see cref="EventArgs"/>. The service raises its events as
    /// plain <see cref="EventHandler"/>s, so every subscriber casts them back itself.
    /// </summary>
    [TestMethod]
    public void UploadProgressChangedEventArgsAreEventArgs()
    {
        var eventArgs = new UploadProgressChangedEventArgs(UploadStatus.Uploading, 512);

        Assert.IsInstanceOfType<EventArgs>(eventArgs);
    }
}
