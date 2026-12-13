namespace EventFlow.Services.DocumentGeneration
{
    public class EventDocumentFactory
    {
        public IDocumentGenerator CreateGenerator(string documentType)
        {
            switch (documentType.ToLower())
            {
                case "poster":
                    return new PosterGenerator();
                case "programme":
                    return new ProgrammeGenerator();
                default:
                    throw new ArgumentException("Unknown document type: " + documentType);
            }
        }
    }
}