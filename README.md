---
languages:
- csharp
products:
- azure
- azure-storage
page_type: sample
---

# .NET Photo Gallery Web Application Sample with Azure Blob Storage

This sample application creates a web photo gallery that allows you to host and view images through a .NET web frontend. The code sample also includes functionality for deleting images. At the end, you have the option of deploying the application to Azure.

![Azure Blob Storage Photo Gallery Web Application Sample .NET](./images/photo-gallery.png)

## Technologies used
- **ASP.NET Core MVC** (.NET 10)
- **Azure.Storage.Blobs** (latest SDK v12)
- **Azurite** (Azure Storage Emulator)
- **Azure Web Apps**
- **Bootstrap** for responsive UI

This Azure Blob Storage Photo Gallery Web Application uses ASP.NET Core MVC targeting .NET 10. The sample uses the asynchronous programming model to demonstrate how to call the Storage Service using the Azure Storage .NET client library's asynchronous APIs.

## ? Features

### Image Management
- ? Upload multiple images simultaneously (up to 256 MB per file)
- ? View images in thumbnail mode (159x159 pixels)
- ? Toggle to view images in original size
- ? Full-screen modal viewer for individual images
- ? Delete individual images
- ? Delete all images at once

### Technical Features
- ? Asynchronous upload and deletion
- ? Responsive design using Bootstrap
- ? Client-side file validation
- ? Large file upload support (256 MB limit)
- ? Azure Blob Storage integration
- ? Local development with Azurite emulator

## ?? Quick Start

### Prerequisites

1. **.NET 10 SDK** - [Download here](https://dotnet.microsoft.com/download/dotnet/10.0)
2. **Azurite** - Azure Storage Emulator
   - Install via npm: `npm install -g azurite`
   - OR use Docker: `docker run -p 10000:10000 mcr.microsoft.com/azure-storage/azurite`
   - OR use Visual Studio with Azure Development workload
3. **Visual Studio 2026** (17.12+) or **VS Code** or **Rider**

### Running this sample locally

1. **Clone the repository:**
   ```bash
   git clone https://github.com/Azure-Samples/storage-blobs-dotnet-webapp.git
   cd storage-blobs-dotnet-webapp
   git checkout upgrade-to-NET10
   ```

2. **Start Azurite** (Azure Storage Emulator):
   ```bash
   azurite
   ```
   OR if Visual Studio with Azure workload is installed, it will start automatically.

3. **Restore packages and build:**
   ```bash
   cd WebApp-Storage-DotNet
   dotnet restore
   dotnet build
   ```

4. **Run the application:**
   ```bash
   dotnet run
   ```
   OR open `WebApp-Storage-DotNet.sln` in Visual Studio and press **F5**.

5. **Open your browser:**
   - Navigate to `https://localhost:5001` or `http://localhost:5000`

6. **Upload and manage images:**
   - Click "Select Files" to choose images
   - Click "Upload" to upload to local storage
   - Use the toggle button to switch between thumbnail and original size view
   - Click on any image to view in full-screen modal
   - Delete individual images or all at once

?? **For detailed setup instructions, see [SETUP_GUIDE.md](SETUP_GUIDE.md)**

## Running this sample

### Configuration

The application uses `appsettings.json` for configuration. By default, it uses the local Azurite emulator:

```json
{
  "StorageConnectionString": "UseDevelopmentStorage=true"
}
```

This configuration automatically connects to Azurite running on default ports.

## Deploy this sample to Azure

### Option 1: Using Visual Studio

1. Right-click the project in Solution Explorer
2. Select **Publish...**
3. Choose **Azure** ? **Azure App Service (Linux)** or **Azure App Service (Windows)**
4. Sign in to your Azure account
5. Create a new App Service or select an existing one
6. Click **Publish**

### Option 2: Using Azure CLI

1. **Create an Azure Storage Account:**
   ```bash
   az storage account create --name mystorageaccount --resource-group myResourceGroup --location eastus --sku Standard_LRS
   ```

2. **Get the connection string:**
   ```bash
   az storage account show-connection-string --name mystorageaccount --resource-group myResourceGroup
   ```

3. **Create an App Service:**
   ```bash
   az webapp create --resource-group myResourceGroup --plan myAppServicePlan --name myPhotoGallery --runtime "DOTNET|10.0"
   ```

4. **Configure the connection string:**
   ```bash
   az webapp config appsettings set --resource-group myResourceGroup --name myPhotoGallery --settings StorageConnectionString="YOUR_CONNECTION_STRING_HERE"
   ```

5. **Deploy the application:**
   ```bash
   dotnet publish -c Release
   cd bin/Release/net10.0/publish
   zip -r publish.zip .
   az webapp deployment source config-zip --resource-group myResourceGroup --name myPhotoGallery --src publish.zip
   ```

### Option 3: Using Docker

1. **Build the Docker image:**
   ```bash
   docker build -t photo-gallery .
   ```

2. **Run locally:**
   ```bash
   docker run -p 8080:8080 -e StorageConnectionString="YOUR_CONNECTION_STRING" photo-gallery
   ```

3. **Push to Azure Container Registry and deploy to Azure App Service**

### Important: Configure Azure Storage for Production

When deploying to Azure, you **must** update the connection string to use a real Azure Storage Account:

1. Go to the [Azure Portal](https://portal.azure.com)
2. Create or select a Storage Account
3. Go to **Access keys** and copy a connection string
4. Configure your App Service with the connection string:
   - Go to your App Service ? **Configuration** ? **Application settings**
   - Add/Update `StorageConnectionString` with your connection string

**Security Best Practice:** Use **Managed Identity** instead of connection strings in production:
```csharp
// In Program.cs, use DefaultAzureCredential
var blobServiceClient = new BlobServiceClient(
    new Uri($"https://{accountName}.blob.core.windows.net"),
    new DefaultAzureCredential()
);
```

## ?? More Information

### Documentation
- [What is a Storage Account](https://docs.microsoft.com/azure/storage/common/storage-account-overview)
- [Azure Blob Storage documentation](https://docs.microsoft.com/azure/storage/blobs/)
- [Quickstart: Azure Blob storage client library for .NET](https://docs.microsoft.com/azure/storage/blobs/storage-quickstart-blobs-dotnet)
- [Azure Storage Blobs client library for .NET](https://docs.microsoft.com/dotnet/api/overview/azure/storage.blobs-readme)

### API References
- [Azure.Storage.Blobs Namespace](https://docs.microsoft.com/dotnet/api/azure.storage.blobs)
- [BlobServiceClient Class](https://docs.microsoft.com/dotnet/api/azure.storage.blobs.blobserviceclient)
- [BlobContainerClient Class](https://docs.microsoft.com/dotnet/api/azure.storage.blobs.blobcontainerclient)
- [BlobClient Class](https://docs.microsoft.com/dotnet/api/azure.storage.blobs.blobclient)

### Additional Resources
- [Azurite - Azure Storage Emulator](https://github.com/Azure/Azurite)
- [Azure Storage Explorer](https://azure.microsoft.com/features/storage-explorer/)
- [Best practices for using Azure Blob Storage](https://docs.microsoft.com/azure/storage/blobs/storage-blobs-introduction)
- [Deploy ASP.NET Core apps to Azure App Service](https://docs.microsoft.com/aspnet/core/host-and-deploy/azure-apps/)

### Troubleshooting
- [Troubleshoot Azure Blob Storage](https://docs.microsoft.com/azure/storage/common/storage-monitoring-diagnosing-troubleshooting)
- [Common issues with Azurite](https://github.com/Azure/Azurite/wiki/Troubleshooting)

## ?? Contributing

This project welcomes contributions and suggestions. Most contributions require you to agree to a Contributor License Agreement (CLA) declaring that you have the right to, and actually do, grant us the rights to use your contribution.

## ?? License

This project is licensed under the MIT License - see the LICENSE file for details.

## ?? Support

If you encounter any issues:
1. Check the [SETUP_GUIDE.md](SETUP_GUIDE.md) for detailed troubleshooting
2. Search [existing issues](https://github.com/Azure-Samples/storage-blobs-dotnet-webapp/issues)
3. Create a [new issue](https://github.com/Azure-Samples/storage-blobs-dotnet-webapp/issues/new) if needed

## ?? Project Status

**Current Version:** .NET 10 (upgrade-to-NET10 branch)
**Status:** Active Development

### Recent Updates
- ? Upgraded from .NET Framework 4.5 to .NET 10
- ? Migrated from classic Azure Storage SDK to modern Azure.Storage.Blobs v12
- ? Added toggle feature for viewing images in original size
- ? Added full-screen modal image viewer
- ? Modernized UI with improved responsive design
- ? Replaced Azure Storage Emulator with Azurite
- ? Enhanced file upload limits (up to 256 MB)
