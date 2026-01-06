using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Diagnosers;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApp_Storage_DotNet.Benchmarks
{
    [MemoryDiagnoser]
    public class ImageLoadingBenchmarks
    {
        private BlobContainerClient _containerClient;
        private const string ContainerName = "webappstoragedotnet-imagecontainer";
        private const string ConnectionString = "UseDevelopmentStorage=true";
        [GlobalSetup]
        public async Task Setup()
        {
            // Initialize the blob container client
            var blobServiceClient = new BlobServiceClient(ConnectionString);
            _containerClient = blobServiceClient.GetBlobContainerClient(ContainerName);
            await _containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);
            // Ensure we have some test blobs for realistic benchmarking
            await EnsureTestBlobsExist();
        }

        private async Task EnsureTestBlobsExist()
        {
            // Create a few test blobs if they don't exist (simulating images)
            for (int i = 0; i < 5; i++)
            {
                var blobName = $"test-image-{i}.jpg";
                var blobClient = _containerClient.GetBlobClient(blobName);
                if (!await blobClient.ExistsAsync())
                {
                    // Create a small test blob (1KB of dummy data)
                    byte[] testData = new byte[1024];
                    new Random(42).NextBytes(testData);
                    await blobClient.UploadAsync(new BinaryData(testData), overwrite: true);
                }
            }
        }

        [Benchmark(Baseline = true)]
        public async Task<List<Uri>> GetAllBlobs_Sequential()
        {
            // Current implementation - sequential enumeration
            List<Uri> allBlobs = new List<Uri>();
            foreach (BlobItem blob in _containerClient.GetBlobs())
            {
                if (blob.Properties.BlobType == BlobType.Block)
                {
                    allBlobs.Add(_containerClient.GetBlobClient(blob.Name).Uri);
                }
            }

            return allBlobs;
        }

        [Benchmark]
        public async Task<List<Uri>> GetAllBlobs_WithPagination()
        {
            // Optimized - using async pagination
            List<Uri> allBlobs = new List<Uri>();
            await foreach (BlobItem blob in _containerClient.GetBlobsAsync())
            {
                if (blob.Properties.BlobType == BlobType.Block)
                {
                    allBlobs.Add(_containerClient.GetBlobClient(blob.Name).Uri);
                }
            }

            return allBlobs;
        }

        [Benchmark]
        public async Task<List<Uri>> GetAllBlobs_Parallel()
        {
            // Optimized - using parallel processing with async pagination
            var allBlobs = new List<Uri>();
            var blobItems = new List<BlobItem>();
            await foreach (BlobItem blob in _containerClient.GetBlobsAsync())
            {
                if (blob.Properties.BlobType == BlobType.Block)
                {
                    blobItems.Add(blob);
                }
            }

            // Process URIs in parallel
            var tasks = blobItems.Select(blob => Task.Run(() => _containerClient.GetBlobClient(blob.Name).Uri));
            allBlobs.AddRange(await Task.WhenAll(tasks));
            return allBlobs;
        }
    }
}