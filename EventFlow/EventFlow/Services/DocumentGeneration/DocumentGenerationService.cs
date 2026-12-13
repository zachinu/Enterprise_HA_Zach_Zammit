using Common.Models;
using EventFlow.Services.DocumentStorage;
using EventFlow.Services.PosterLayouts;

namespace EventFlow.Services.DocumentGeneration
{
    public class DocumentGenerationService
    {
        private IDocumentStorage _documentStorage;
        private EventDocumentFactory _documentFactory;
        private IPosterLayoutStrategy _professionalLayout;
        private IPosterLayoutStrategy _minimalLayout;
        private IPosterLayoutStrategy _conferenceLayout;

        public DocumentGenerationService(IDocumentStorage documentStorage,
            EventDocumentFactory documentFactory,
            [FromKeyedServices("professional")] IPosterLayoutStrategy professionalLayout,
            [FromKeyedServices("minimal")] IPosterLayoutStrategy minimalLayout,
            [FromKeyedServices("conference")] IPosterLayoutStrategy conferenceLayout)
        {
            _documentStorage = documentStorage;
            _documentFactory = documentFactory;
            _professionalLayout = professionalLayout;
            _minimalLayout = minimalLayout;
            _conferenceLayout = conferenceLayout;
        }

        public string SaveDocument(byte[] pdfBytes, string fileName)
        {
            return _documentStorage.Save(pdfBytes, fileName);
        }

        public byte[] GenerateDocument(Event eventItem, string documentType, string? layout = null)
        {
            IDocumentGenerator generator = _documentFactory.CreateGenerator(documentType);

            IPosterLayoutStrategy? layoutStrategy = null;
            if (documentType.ToLower() == "poster")
            {
                layoutStrategy = SelectLayout(layout);
            }

            return generator.Generate(eventItem, layoutStrategy);
        }

        private IPosterLayoutStrategy SelectLayout(string? layout)
        {
            switch (layout?.ToLower())
            {
                case "minimal":
                    return _minimalLayout;
                case "conference":
                    return _conferenceLayout;
                default:
                    return _professionalLayout;
            }
        }
    }
}