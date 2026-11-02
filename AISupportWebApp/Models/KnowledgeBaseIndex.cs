using System;
using Azure.Search.Documents.Indexes;
using Azure.Search.Documents.Indexes.Models;

namespace AISupportWebApp.Models
{
    public class KnowledgeBaseIndex
    {
        [SimpleField(IsKey = true)]
        public string ChunkId { get; set; } = null!;

        [SearchableField(IsSortable = true)]
        public string Title { get; set; } = string.Empty;

        [SearchableField]
        public string? Summary { get; set; }

        [SearchableField]
        public string? Resolution { get; set; }

        [SimpleField(IsFilterable = true, IsFacetable = true)]
        public string? Tags { get; set; }

        [SimpleField(IsFilterable = true, IsSortable = true)]
        public DateTimeOffset CreatedDate { get; set; }

        [SimpleField(IsFilterable = true)]
        public bool IsPublished { get; set; }
    }
}
