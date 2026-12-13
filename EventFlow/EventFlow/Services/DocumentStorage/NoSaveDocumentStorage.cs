namespace EventFlow.Services.DocumentStorage
{
    public class NoSaveDocumentStorage : IDocumentStorage
    {
        public string Save(byte[] pdfBytes, string fileName)
        {
            return Convert.ToBase64String(pdfBytes);
        }
    }
}