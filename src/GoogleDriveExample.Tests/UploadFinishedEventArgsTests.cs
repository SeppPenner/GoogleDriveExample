// --------------------------------------------------------------------------------------------------------------------
// <copyright file="UploadFinishedEventArgsTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="UploadFinishedEventArgs" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace GoogleDriveExample.Tests;

/// <summary>
/// A class to test the <see cref="UploadFinishedEventArgs"/> class.
/// </summary>
[TestClass]
public class UploadFinishedEventArgsTests
{
    /// <summary>
    /// Checks whether the file name given to the constructor is what GetStatus returns. The method is called
    /// GetStatus although it returns the name of the uploaded file.
    /// </summary>
    [TestMethod]
    public void GetStatusReturnsTheFileNameGivenToTheConstructor()
    {
        var eventArgs = new UploadFinishedEventArgs("Test.txt");

        Assert.AreEqual("Test.txt", eventArgs.GetStatus());
    }

    /// <summary>
    /// Checks whether the arguments can be handled as <see cref="EventArgs"/>. The service raises its events as
    /// plain <see cref="EventHandler"/>s, so every subscriber casts them back itself.
    /// </summary>
    [TestMethod]
    public void UploadFinishedEventArgsAreEventArgs()
    {
        var eventArgs = new UploadFinishedEventArgs("Test.txt");

        Assert.IsInstanceOfType<EventArgs>(eventArgs);
    }
}
