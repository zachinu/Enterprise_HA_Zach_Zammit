namespace EventFlow.Services.DocumentStorage
{
    public class HostedDocumentStorage : IDocumentStorage
    {
        private IWebHostEnvironment _host;

        public HostedDocumentStorage(IWebHostEnvironment host)
        {
            _host = host;
        }

        public string Save(byte[] pdfBytes, string fileName)
        {
            string folder = Path.Combine(_host.WebRootPath, "documents");
            if (Directory.Exists(folder) == false)
            {
                Directory.CreateDirectory(folder);
            }

            string absolutePath = Path.Combine(folder, fileName);
            System.IO.File.WriteAllBytes(absolutePath, pdfBytes);

            return "/documents/" + fileName;
        }
    }
}