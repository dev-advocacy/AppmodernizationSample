# Azure Blob Storage Photo Gallery - Setup Guide

## ?? Table of Contents
- [Overview](#overview)
- [Prerequisites](#prerequisites)
- [Installation Steps](#installation-steps)
- [Configuration](#configuration)
- [Running the Application](#running-the-application)
- [Features](#features)
- [Troubleshooting](#troubleshooting)
- [Deployment to Azure](#deployment-to-azure)

---

## ?? Overview

This is an Azure Blob Storage Photo Gallery web application built with **ASP.NET Core MVC** targeting **.NET 10**. The application allows you to:
- Upload multiple images to Azure Blob Storage
- View images in thumbnail (159x159) or original size
- Open images in a full-screen modal viewer
- Delete individual images or all images at once

---

## ?? Prerequisites

### Required Software

1. **.NET 10 SDK**
   - Download from: https://dotnet.microsoft.com/download/dotnet/10.0
   - Verify installation: `dotnet --version` (should show 10.x.x)

2. **Visual Studio 2026 (or later)**
- Download from: https://visualstudio.microsoft.com/downloads/
- OR **Visual Studio Code** with C# extension
- OR **JetBrains Rider 2024.3+**

3. **Azurite (Azure Storage Emulator for .NET 10)**
   - **Option A - Standalone:** Download from https://github.com/Azure/Azurite/releases
   - **Option B - NPM:** `npm install -g azurite`
   - **Option C - Visual Studio:** Install "Azure Development" workload (includes Azurite)
   - **Option D - Docker:** `docker run -p 10000:10000 -p 10001:10001 mcr.microsoft.com/azure-storage/azurite`

4. **Git** (optional, for cloning)
   - Download from: https://git-scm.com/downloads

### System Requirements
- **OS:** Windows 10/11, macOS 11+, or Linux (Ubuntu 20.04+, Debian 11+, etc.)
- **RAM:** Minimum 4 GB (8 GB recommended)
- **Disk Space:** At least 2 GB free space

---

## ?? Installation Steps

### Step 1: Get the Project

**Option A - Clone from GitHub:**
```bash
git clone https://github.com/Azure-Samples/storage-blobs-dotnet-webapp.git
cd storage-blobs-dotnet-webapp
git checkout upgrade-to-NET10
```

**Option B - Download ZIP:**
1. Download the repository as ZIP
2. Extract to your preferred location
3. Navigate to the project folder

### Step 2: Restore NuGet Packages

Open a terminal in the project directory and run:
```bash
cd WebApp-Storage-DotNet
dotnet restore
```

### Step 3: Build the Project

```bash
dotnet build
```

If successful, you should see:
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

---

## ?? Configuration

### For Local Development (Using Azurite)

1. **Start Azurite Storage Emulator**

   **If using Standalone Azurite:**
   ```bash
   azurite --silent --location ./azurite-data --debug ./azurite-data/debug.log
   ```

   **If using NPM Azurite:**
   ```bash
   azurite
   ```

   **If using Docker:**
   ```bash
   docker run -p 10000:10000 -p 10001:10001 -p 10002:10002 mcr.microsoft.com/azure-storage/azurite
   ```

   **If using Visual Studio:**
   - Azurite starts automatically when you run the project

2. **Verify Configuration File**

   The `appsettings.json` file should already contain:
   ```json
   {
     "StorageConnectionString": "UseDevelopmentStorage=true",
     "Logging": {
       "LogLevel": {
         "Default": "Information",
         "Microsoft.AspNetCore": "Warning"
       }
     },
     "AllowedHosts": "*"
   }
   ```

   `"UseDevelopmentStorage=true"` tells the app to use Azurite (local emulator).

### For Production (Using Azure Storage Account)

1. **Create an Azure Storage Account**
   - Go to https://portal.azure.com
   - Create a new Storage Account
   - Copy the **Connection String** from "Access keys" section

2. **Update appsettings.json**

   Replace `"UseDevelopmentStorage=true"` with your connection string:
   ```json
   {
     "StorageConnectionString": "DefaultEndpointsProtocol=https;AccountName=YOUR_ACCOUNT_NAME;AccountKey=YOUR_ACCOUNT_KEY;EndpointSuffix=core.windows.net"
   }
   ```

   **SECURITY WARNING:** Never commit real connection strings to source control!

3. **Use User Secrets (Recommended for Production)**

   ```bash
   cd WebApp-Storage-DotNet
   dotnet user-secrets init
   dotnet user-secrets set "StorageConnectionString" "YOUR_CONNECTION_STRING_HERE"
   ```

---

## ?? Running the Application

### Option 1: Visual Studio

1. Open `WebApp-Storage-DotNet.sln`
2. Make sure Azurite is running (or Visual Studio will start it)
3. Press **F5** to run with debugging
   - OR **Ctrl+F5** to run without debugging
4. Browser will open automatically at `https://localhost:5001` or `http://localhost:5000`

### Option 2: Command Line

```bash
cd WebApp-Storage-DotNet
dotnet run
```

Then open your browser to:
- **HTTPS:** https://localhost:5001
- **HTTP:** http://localhost:5000

### Option 3: Visual Studio Code

1. Open the workspace folder in VS Code
2. Install the C# extension if not already installed
3. Press **F5** to start debugging
4. Select ".NET Core" when prompted

---

## ? Features

### 1. Upload Images
- Click **"Select Files"** button
- Choose one or multiple image files
- Click **"Upload"** to upload to Azure Blob Storage
- Supports files up to **256 MB**

### 2. View Images

**Thumbnail View (Default):**
- Images displayed at 159x159 pixels
- Grid layout with consistent sizing

**Original Size View:**
- Click **"?? Afficher en Taille Originale"** button
- Images displayed in their original dimensions
- Button changes to **"?? Afficher en Miniature"** to switch back

**Full-Screen Modal:**
- Click on any image to open in full-screen modal
- Close with **X** button, **Escape key**, or click outside image

### 3. Delete Images

**Delete Single Image:**
- Click the **trash icon** on any image
- Image deleted from Azure Blob Storage

**Delete All Images:**
- Click **"Delete All Files"** button
- Removes all images from storage

---

## ?? Troubleshooting

### Issue: "Unable to connect to the remote server"

**Solution:**
- Make sure Azurite is running
- Check if port 10000 (Blob service) is available
- Try restarting Azurite

### Issue: "The application failed to start"

**Solution:**
- Verify .NET 10 SDK is installed: `dotnet --version`
- Run `dotnet restore` to restore packages
- Check for port conflicts (5000, 5001)

### Issue: "Cannot find StorageConnectionString"

**Solution:**
- Verify `appsettings.json` exists and contains `StorageConnectionString`
- Check for typos in the configuration key name
- Ensure the file is in the project root directory

### Issue: Images don't appear after upload

**Solution:**
- Open browser developer tools (F12)
- Check Console for JavaScript errors
- Verify Azurite is running and accessible
- Check Network tab for failed requests

### Issue: "Blob container not found"

**Solution:**
- The container `webappstoragedotnet-imagecontainer` is created automatically
- If using Azure Storage, ensure the storage account is accessible
- Check firewall settings if using Azure

### Issue: Toggle button doesn't work

**Solution:**
- Clear browser cache (Ctrl+Shift+Delete)
- Do a hard refresh (Ctrl+F5)
- Verify `wwwroot/css/site.css` contains the `.thumb.original-size` class
- Check browser console for JavaScript errors

### Issue: "Request body too large"

**Solution:**
- The app is configured for 256 MB max file size
- If uploading larger files, modify `Program.cs`:
  ```csharp
  options.Limits.MaxRequestBodySize = 536870912; // 512 MB
  options.MultipartBodyLengthLimit = 536870912;
  ```

---

## ?? Deployment to Azure

### Deploy to Azure App Service

1. **Create an Azure App Service**
   ```bash
   az webapp create --resource-group myResourceGroup --plan myAppServicePlan --name myPhotoGallery --runtime "DOTNET|10.0"
   ```

2. **Configure App Settings**
   ```bash
   az webapp config appsettings set --resource-group myResourceGroup --name myPhotoGallery --settings StorageConnectionString="YOUR_CONNECTION_STRING"
   ```

3. **Deploy using Visual Studio**
   - Right-click project ? **Publish**
   - Select **Azure** ? **Azure App Service**
   - Sign in and select your App Service
   - Click **Publish**

4. **Deploy using CLI**
   ```bash
   dotnet publish -c Release
   cd bin/Release/net10.0/publish
   zip -r publish.zip .
   az webapp deployment source config-zip --resource-group myResourceGroup --name myPhotoGallery --src publish.zip
   ```

### Deploy using Docker

1. **Create Dockerfile** (already exists in project root)
2. **Build Docker Image**
   ```bash
   docker build -t photo-gallery .
   ```
3. **Run Container**
   ```bash
   docker run -d -p 8080:8080 -e StorageConnectionString="YOUR_CONNECTION_STRING" photo-gallery
   ```

---

## ?? Dependencies (NuGet Packages)

The project uses the following packages:

| Package | Version | Purpose |
|---------|---------|---------|
| Azure.Storage.Blobs | 12.26.0 | Azure Blob Storage client library |
| Azure.Core | 1.50.0 | Azure SDK core functionality |
| Azure.Storage.Common | 12.25.0 | Common Azure Storage utilities |
| Newtonsoft.Json | 13.0.4 | JSON serialization |
| Microsoft.Bcl.AsyncInterfaces | 10.0.1 | Async support for .NET 10 |
| System.Memory.Data | 10.0.1 | Memory management |

All dependencies are automatically restored with `dotnet restore`.

---

## ?? Security Best Practices

1. **Never commit connection strings to source control**
2. **Use Azure Key Vault for production secrets**
3. **Enable HTTPS only in production**
4. **Implement authentication/authorization for production use**
5. **Use Managed Identity when deploying to Azure**
6. **Validate and sanitize file uploads**
7. **Implement rate limiting for uploads**

---

## ?? Project Structure

```
storage-blobs-dotnet-webapp/
??? WebApp-Storage-DotNet/
?   ??? Controllers/
?   ?   ??? HomeController.cs          # Main controller
?   ??? Views/
?   ?   ??? Home/
?   ?   ?   ??? Index.cshtml            # Main gallery view
?   ?   ??? Shared/
?   ?       ??? _Layout.cshtml          # Layout template
?   ??? wwwroot/
?   ?   ??? css/
?   ?   ?   ??? site.css                # Main stylesheet
?   ?   ??? images/
?   ?   ?   ??? deleteImage.png         # Delete icon
?   ?   ??? lib/                        # Client libraries
?   ??? appsettings.json                # Configuration
?   ??? Program.cs                      # Application entry point
?   ??? WebApp-Storage-DotNet.csproj    # Project file
??? README.md
```

---

## ?? Support & Resources

- **Azure Storage Documentation:** https://docs.microsoft.com/azure/storage/
- **.NET 10 Documentation:** https://learn.microsoft.com/dotnet/
- **Azure Blob Storage .NET SDK:** https://docs.microsoft.com/dotnet/api/azure.storage.blobs
- **Azurite Documentation:** https://github.com/Azure/Azurite
- **Report Issues:** https://github.com/Azure-Samples/storage-blobs-dotnet-webapp/issues

---

## ?? License

This project is licensed under the MIT License. See LICENSE file for details.

---

## ?? You're Ready!

If you followed all the steps, you should now have:
- ? .NET 10 SDK installed
- ? Azurite running
- ? Project built successfully
- ? Application running locally
- ? Ability to upload, view, and delete images

**Happy coding! ??**
