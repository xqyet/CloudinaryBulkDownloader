using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using System.Net;

string cloudName = " ";
string apiKey = " ";
string apiSecret = " ";

string downloadRoot = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
    "Downloads",
    "CloudinaryBackup"
);

Directory.CreateDirectory(downloadRoot);

var account = new Account(
    cloudName,
    apiKey,
    apiSecret);

var cloudinary = new Cloudinary(account);

Console.WriteLine("Retrieving Cloudinary videos...");
Console.WriteLine();

string? nextCursor = null;
int totalDownloaded = 0;

using var httpClient = new HttpClient();

do
{
    var parameters = new ListResourcesParams
    {
        ResourceType = ResourceType.Video,
        MaxResults = 500
    };

    if (!string.IsNullOrWhiteSpace(nextCursor))
        parameters.NextCursor = nextCursor;

    var result = await cloudinary.ListResourcesAsync(parameters);

    if (result.Error != null)
    {
        Console.WriteLine("Cloudinary API error:");
        Console.WriteLine(result.Error.Message);
        Console.ReadKey();
        return;
    }

    if (result.Resources == null || result.Resources.Length == 0)
    {
        Console.WriteLine("No video resources found on this page.");
        break;
    }

    foreach (var resource in result.Resources)
    {
        try
        {
            string publicId = resource.PublicId;

            string extension = Path.GetExtension(resource.Url.AbsolutePath);

            if (string.IsNullOrWhiteSpace(extension))
            {
                extension = ".mp4";
            }

            string fileName =
                publicId.Replace("/", "_") + extension;

            string outputPath =
                Path.Combine(downloadRoot, fileName);

            Console.WriteLine($"Downloading: {publicId}");

            byte[] bytes =
                await httpClient.GetByteArrayAsync(resource.SecureUrl);

            await File.WriteAllBytesAsync(outputPath, bytes);

            totalDownloaded++;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed: {resource.PublicId}");
            Console.WriteLine(ex.Message);
        }
    }

    nextCursor = result.NextCursor;

} while (!string.IsNullOrWhiteSpace(nextCursor));

Console.WriteLine();
Console.WriteLine($"Finished. Downloaded {totalDownloaded} videos.");
Console.WriteLine($"Location: {downloadRoot}");
Console.ReadKey();