using System;
using System.Threading.Tasks;
using Azure;
using Azure.Search.Documents;
using Azure.Search.Documents.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using AISupportWebApp.Models;

namespace AISupportWebApp.Services
{
    public class SearchService
    {
        private readonly SearchClient _searchClient;
        private readonly ILogger<SearchService> _logger;

        public SearchService(IConfiguration configuration, ILogger<SearchService> logger)
        {
            _logger = logger;
            var serviceName = configuration["AzureSearch:ServiceName"];
            var indexName = configuration["AzureSearch:IndexName"];
            var apiKey = configuration["AzureSearch:QueryApiKey"]; // use Query key for search-only

            if (string.IsNullOrWhiteSpace(serviceName) || string.IsNullOrWhiteSpace(indexName) || string.IsNullOrWhiteSpace(apiKey))
                throw new InvalidOperationException("AzureSearch configuration missing (ServiceName / IndexName / QueryApiKey).");

            var endpoint = new Uri($"https://{serviceName}.search.windows.net");
            _searchClient = new SearchClient(endpoint, indexName, new AzureKeyCredential(apiKey));
        }

        public async Task<SearchResults<KnowledgeBaseIndex>> SearchAsync(string query, int pageSize = 10, int page = 1)
        {
            if (query is null) query = string.Empty;
            var options = new SearchOptions
            {
                Size = pageSize,
                Skip = (page - 1) * pageSize,
                IncludeTotalCount = true
            };

            // adjust searchable fields, filters, facets etc. here if needed
            return await _searchClient.SearchAsync<KnowledgeBaseIndex>(query, options);
        }

        public async Task<KnowledgeBaseIndex?> GetByIdAsync(string chunkId)
        {
            try
            {
                var response = await _searchClient.GetDocumentAsync<KnowledgeBaseIndex>(chunkId);
                return response.Value;
            }
            catch (RequestFailedException rf) when (rf.Status == 404)
            {
                return null;
            }
        }
    }
}
