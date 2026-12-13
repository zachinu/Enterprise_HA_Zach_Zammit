namespace EventFlow.Services.DocumentStorage
{
    public interface IDocumentStorage
    {
        string Save(byte[] pdfBytes, string fileName);
    }
}