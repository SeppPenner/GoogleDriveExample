GoogleDriveExample
====================================

GoogleDriveExample is an assembly/ library on how to work with the Google.Apis.Drive.v3.dll.

[![Build status](https://ci.appveyor.com/api/projects/status/qmem8i9v5no63wfg?svg=true)](https://ci.appveyor.com/project/SeppPenner/googledriveexample)
[![GitHub issues](https://img.shields.io/github/issues/SeppPenner/GoogleDriveExample.svg)](https://github.com/SeppPenner/GoogleDriveExample/issues)
[![GitHub forks](https://img.shields.io/github/forks/SeppPenner/GoogleDriveExample.svg)](https://github.com/SeppPenner/GoogleDriveExample/network)
[![GitHub stars](https://img.shields.io/github/stars/SeppPenner/GoogleDriveExample.svg)](https://github.com/SeppPenner/GoogleDriveExample/stargazers)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://raw.githubusercontent.com/SeppPenner/GoogleDriveExample/master/License.txt)
[![Known Vulnerabilities](https://snyk.io/test/github/SeppPenner/GoogleDriveExample/badge.svg)](https://snyk.io/test/github/SeppPenner/GoogleDriveExample)
[![Blogger](https://img.shields.io/badge/Follow_me_on-blogger-orange)](https://franzhuber23.blogspot.de/)
[![Patreon](https://img.shields.io/badge/Patreon-F96854?logo=patreon&logoColor=white)](https://patreon.com/SeppPennerOpenSourceDevelopment)
[![PayPal](https://img.shields.io/badge/PayPal-00457C?logo=paypal&logoColor=white)](https://paypal.me/th070795)

## Basic usage
```csharp
public void Test()
{
    ICustomGDriveService service = new CustomGDriveService();

    // Both events are plain EventHandlers, so the arguments are cast by the subscriber.
    service.OnUploadProgressChanged += (sender, eventArgs) =>
    {
        var progress = (UploadProgressChangedEventArgs)eventArgs;
        Console.WriteLine($"{progress.FileName}: {progress.GetSentBytes()} bytes sent, {progress.GetStatus()}.");
    };

    service.OnUploadSuccessful += (sender, eventArgs) =>
    {
        var finished = (UploadFinishedEventArgs)eventArgs;
        Console.WriteLine($"{finished.GetStatus()} was uploaded.");
    };

    // Opens the consent screen in the browser on the first call and stores the token afterwards.
    var driveService = service.GetDriveService(clientId, clientSecret, userName);

    Console.WriteLine($"{service.GetQuotaUsed(driveService)} of {service.GetQuotaTotal(driveService)} bytes are used.");

    // Everybody who gets the returned link can read the uploaded file.
    var rootFolderId = service.GetRootFolderId(driveService);
    var link = service.UploadToGDrive(driveService, @"C:\Temp\Test.txt", rootFolderId);
    Console.WriteLine(link);
}
```

## Interface ICustomGDriveService
```csharp
namespace GoogleDriveExample.Interfaces;

/// <summary>
///     The Google <see cref="CustomGDriveService" /> interface.
/// </summary>
public interface ICustomGDriveService
{
    /// <summary>
    ///     Called when the upload process is changed.
    /// </summary>
    event EventHandler? OnUploadProgressChanged;

    /// <summary>
    ///     Called when the upload process is finished.
    /// </summary>
    event EventHandler? OnUploadSuccessful;

    /// <summary>
    ///     Gets the used quota of the account.
    /// </summary>
    /// <param name="service">The <see cref="DriveService" /> that is needed.</param>
    /// <returns>The used quota of the account.</returns>
    long GetQuotaUsed(DriveService service);

    /// <summary>
    ///     Gets the total quota (is 15 GB) of the account.
    /// </summary>
    /// <param name="service">The <see cref="DriveService" /> that is needed.</param>
    /// <returns>The total quota of the account.</returns>
    long GetQuotaTotal(DriveService service);

    /// <summary>
    ///     Uploads a file to GDrive with "everyone that has the link can read the file" rights.
    /// </summary>
    /// <param name="service">The <see cref="DriveService" /> that is needed.</param>
    /// <param name="uploadFile">The File that should be uploaded.</param>
    /// <param name="parent">The parent folder.</param>
    /// <returns>The download link to the file.</returns>
    string UploadToGDrive(DriveService service, string uploadFile, string parent);

    /// <summary>
    ///     Gets the root folder id of the account.
    /// </summary>
    /// <param name="service">The <see cref="DriveService" /> that is needed.</param>
    /// <returns>The root folder id for the account.</returns>
    string GetRootFolderId(DriveService service);

    /// <summary>
    ///     Gets the <see cref="DriveService" /> needed in the methods above.
    /// </summary>
    /// <param name="clientId">The client id that needs to be set inside the Google account (API-Key).</param>
    /// <param name="clientSecret">The client secret/ password.</param>
    /// <param name="userName">The client username.</param>
    /// <returns>The <see cref="DriveService" /> needed to authenticate the above methods.</returns>
    DriveService GetDriveService(string clientId, string clientSecret, string userName);
}
```

Change history
--------------

See the [Changelog](https://github.com/SeppPenner/GoogleDriveExample/blob/master/Changelog.md).